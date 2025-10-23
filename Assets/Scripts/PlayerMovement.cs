using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    float stamina = 30f;
    float currStamina = 30f;
    string currentWeaponType;
    private string previousWeaponType = "";
    private bool isShooting = false;
    private bool isThrowingGrenade = false;
    private bool isMeleeAttacking = false;
    private string currentAnimation = "";

    [SerializeField] Slider staminaSlider;

    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public Animator animator;
    public Camera mainCamera;
    public LayerMask groundLayer;

    private CharacterController characterController;
    private Vector3 movementDirection;

    private Dictionary<string, string[]> weaponAnimations = new Dictionary<string, string[]>()
    {
        { "Rifle", new[] { "RunForward", "WalkLeft", "WalkRight", "RunBackward" } },
        { "Pistol", new[] { "pistolRun", "pistolStrafeLeft", "pistolStrafeRight", "pistolRunBW" } },
        { "Melee", new[] { "meleRun", "meleRun", "meleRun", "meleRunBW" } },
    };

    void Start()
    {
        staminaSlider.maxValue = stamina;

        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        characterController = GetComponent<CharacterController>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        currentWeaponType = GetComponent<PlayerCombat>().GetCurrentWeaponType();
        isShooting = Input.GetMouseButton(0);


        if (Input.GetKeyDown(KeyCode.G) && !isThrowingGrenade)
        {
            StartCoroutine(ThrowGrenade());
        }



        if (!isThrowingGrenade && !isMeleeAttacking)
        {
            HandleMovement();
        }

        if (Input.GetMouseButtonDown(0) && currentWeaponType == "Melee" && !isMeleeAttacking)
        {
            StartCoroutine(PerformMeleeAttack());
        }

        HandleRotationTowardsCursor();
        UpdateAnimations(currentWeaponType);
    }

    void HandleMovement()
    {

        if (isThrowingGrenade) return;
        if (isMeleeAttacking) return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 forward = mainCamera.transform.forward;
        Vector3 right = mainCamera.transform.right;

        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        movementDirection = (forward * vertical + right * horizontal).normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        UpdateStaminaSlider(isRunning);

        float speed = isRunning ? runSpeed : walkSpeed;

        if (movementDirection.magnitude >= 0.1f)
        {
            characterController.Move(movementDirection * speed * Time.deltaTime);
        }

        // Add gravity
        if (!characterController.isGrounded)
        {
            movementDirection.y -= 9.81f * Time.deltaTime; // Standard gravity
        }

        characterController.Move(movementDirection * speed * Time.deltaTime);
    }

    void UpdateStaminaSlider(bool isRunning)
    {
        if (isRunning)
        {
            currStamina -= Time.deltaTime;
            if (currStamina < 0) isRunning = false;
        }
        else
        {
            if (currStamina < stamina) currStamina += Time.deltaTime * 2;
        }

        staminaSlider.value = currStamina;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.moveDirection.y > 0.1f)
        {
            // Ignorujemy si³y w górê
            Vector3 correctedPosition = transform.position;
            correctedPosition.y = Mathf.Clamp(correctedPosition.y, hit.point.y, float.MaxValue);
            transform.position = correctedPosition;
        }
    }


    void HandleRotationTowardsCursor()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundLayer))
        {
            Vector3 lookDirection = hit.point - transform.position;
            lookDirection.y = 0;

            if (lookDirection.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }
        }
    }

    private bool isRotationCorrected = false;

    void UpdateAnimations(string weaponType)
    {
        if (animator == null) return;

        float speed = movementDirection.magnitude * (Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed);

        if (isThrowingGrenade)
        {
            if (currentAnimation != "TossGrenade")
            {
                ApplyRotationCorrection(false);  // Cofnij korektê przy rzucaniu granatu
                animator.CrossFade("TossGrenade", 0.1f);
                currentAnimation = "TossGrenade";
            }
            return;
        }

        if (isMeleeAttacking)
        {
            if (currentAnimation != "meleAttack")
            {
                ApplyRotationCorrection(false);  // Cofnij korektê przy ataku wrêcz
                animator.CrossFade("meleAttack", 0.1f);
                animator.SetBool("isMeleeAttacking", isMeleeAttacking);
            }
            return;
        }

        if (movementDirection.magnitude < 0.1f)
        {
            switch (weaponType)
            {
                case "Rifle":
                case "Pistol":
                    animator.CrossFade($"Idle{weaponType}", 0.1f);
                    ApplyRotationCorrection(true);
                    break;
                case "Melee":
                    animator.CrossFade("IdleMelee", 0.1f);
                    ApplyRotationCorrection(false);
                    break;
                default:
                    animator.CrossFade("Idle", 0.1f);
                    ApplyRotationCorrection(false);
                    break;
            }
        }
        else
        {
            ApplyRotationCorrection(false);  // Cofnij korektê podczas ruchu

            if (weaponType != previousWeaponType)
            {
                ResetAllAnimations();
                previousWeaponType = weaponType;
            }

            if (weaponAnimations.ContainsKey(weaponType))
            {
                string[] animations = weaponAnimations[weaponType];
                HandleMovementAnimation(animations[0], animations[1], animations[2], animations[3]);
            }
        }

        animator.SetFloat("Speed", speed);
    }

    private void ApplyRotationCorrection(bool shouldBeRotated)
    {
        if (shouldBeRotated && !isRotationCorrected)
        {
            transform.rotation *= Quaternion.Euler(0f, 60f, 0f);
            isRotationCorrected = true;
        }
        else if (!shouldBeRotated && isRotationCorrected)
        {
            transform.rotation *= Quaternion.Euler(0f, -60f, 0f);
            isRotationCorrected = false;
        }
    }
    System.Collections.IEnumerator PerformMeleeAttack()
    {
        if (currentWeaponType != "Melee") yield break;
        isMeleeAttacking = true;
        animator.SetBool("isMeleeAttacking", true);
        ChangeAnimation("meleAttack");

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(stateInfo.length);

        isMeleeAttacking = false;
        animator.SetBool("isMeleeAttacking", false);
        currentAnimation = "";
    }



    void ChangeAnimation(string newAnimation)
    {
        if (currentAnimation == newAnimation) return;

        animator.CrossFade(newAnimation, 0.1f);
        currentAnimation = newAnimation;
    }

    void HandleMovementAnimation(string forward, string left, string right, string backward)
    {
        string targetAnimation = "";

        if (Vector3.Dot(transform.forward, movementDirection) > 0.7f)
            targetAnimation = forward;
        else if (Vector3.Dot(transform.right, movementDirection) > 0.7f)
            targetAnimation = right;
        else if (Vector3.Dot(-transform.right, movementDirection) > 0.7f)
            targetAnimation = left;
        else
            targetAnimation = backward;

        ChangeAnimation(targetAnimation);
    }

    void ResetAllAnimations()
    {
        foreach (var animations in weaponAnimations.Values)
        {
            foreach (string animation in animations)
            {
                animator.ResetTrigger(animation);
            }
        }

        animator.ResetTrigger("rifleShoot");
        animator.ResetTrigger("pistolShoot");
        animator.ResetTrigger("TossGrenade");
    }

    System.Collections.IEnumerator ThrowGrenade()
    {
        isThrowingGrenade = true;
        ChangeAnimation("TossGrenade");

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(stateInfo.length);

        isThrowingGrenade = false;
        currentAnimation = "";
    }

}
