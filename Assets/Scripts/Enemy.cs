using System.Collections;
using UnityEngine;
using UnityEngine.AI; // Importujemy bibliotekê do NavMesh

public class Enemy : MonoBehaviour
{
    public Transform player; // Gracz, którego œledzi zombie
    public float detectionRange = 15f; // Odleg³oœæ, w której zombie zaczyna œledziæ gracza
    public float attackRange = 2f; // Odleg³oœæ, w której zombie atakuje
    public float attackCooldown = 2f; // Czas miêdzy atakami
    public Animator animator;
    private NavMeshAgent navAgent; // Agent NavMesh
    private bool isAttacking = false;
    private float attackTimer = 0f;

    float damage = 20f;

    void Start()
    {
        player = GameObject.Find("Player").transform;
        // Pobieramy NavMeshAgent z zombie
        navAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange && distanceToPlayer > attackRange)
        {
            FollowPlayer();
        }
        else if (distanceToPlayer <= attackRange)
        {
            if (!isAttacking && attackTimer <= 0f)
            {
                StartCoroutine(AttackPlayer());
            }
        }
        else
        {
            // Jeœli gracz jest poza zasiêgiem, zombie przestaje siê ruszaæ
            navAgent.isStopped = true;
            animator.SetBool("isRunning", false);
        }

        // Aktualizacja timera ataku w ka¿dej klatce
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime; // Decrease attack cooldown timer
        }

        if (GetComponent<Stats>().health <= 0)
        {
            GameLogic.instance.RemoveGameObjectFromList(gameObject);
            Die();
        }
    }

    private void FixedUpdate()
    {
        //if (isAttacking && attackTimer <= 0f)
        //{
        //    Collider[] colliders = Physics.OverlapBox(transform.position, transform.localScale, Quaternion.identity, LayerMask.GetMask("Entity"));
        //    Debug.Log($"Found {colliders.Length} colliders in enemy radius");
        //    foreach (Collider collider in colliders)
        //    {
        //        Debug.Log("Applying damage to: " + collider.name);
        //        if (collider.CompareTag("Player")) collider.gameObject.GetComponent<Stats>().TakeDamage(damage);
        //    }
        //}  
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        // U¿ycie transform.localScale jako rozmiaru boxa
        Vector3 boxCenter = new Vector3(transform.position.x, transform.position.y*2, transform.position.z);
        Vector3 boxSize = transform.localScale;
        
        // Rysowanie boxa wokó³ obiektu
        Gizmos.DrawWireCube(boxCenter, boxSize);
    }

    void FollowPlayer()
    {
        // Ensure NavMeshAgent moves only along the ground
        navAgent.isStopped = false;
        navAgent.SetDestination(player.position);
        Vector3 targetPosition = navAgent.destination;
        targetPosition.y = transform.position.y; // Keep the height consistent with the zombie's Y position
        navAgent.SetDestination(targetPosition);
        animator.SetBool("isRunning", true);
    }


    IEnumerator AttackPlayer()
    {
        isAttacking = true;
        navAgent.isStopped = true; // Zombie zatrzymuje siê podczas ataku
        animator.SetBool("isRunning", false); // Zatrzymujemy animacjê biegu
        animator.SetTrigger("attack"); // Ustawiamy animacjê ataku

        Debug.Log("Zombie is attacking the player!");

        // Czekamy, a¿ animacja ataku siê zakoñczy
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0); // Pobieramy informacje o aktualnym stanie animacji
        float attackDuration = stateInfo.length; // D³ugoœæ trwania animacji

        // Czekamy na zakoñczenie animacji
        yield return new WaitForSeconds(attackDuration-0.1f);

        // Sprawdzamy, czy gracz znajduje siê w zasiêgu i zadajemy obra¿enia
        Collider[] colliders = Physics.OverlapBox(transform.position, transform.localScale, Quaternion.identity, LayerMask.GetMask("Entity"));
        Debug.Log($"Found {colliders.Length} colliders in enemy radius");
        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Player"))
            {
                Debug.Log("Applying damage to: " + collider.name);
                collider.gameObject.GetComponent<Stats>().AddEvasionExperience(10);
                collider.gameObject.GetComponent<Stats>().TakeDamage(damage); // Zadajemy obra¿enia
            }
        }

        // Resetujemy timer ataku, aby zapobiec kolejnym atakom przed up³ywem cooldownu
        attackTimer = attackCooldown;

        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        // Wizualizacja zasiêgów w edytorze
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    public void Die()
    {
        navAgent.isStopped = true;
        animator.SetBool("isRunning", false);
        animator.ResetTrigger("attack");
        animator.SetTrigger("die");
        Destroy(gameObject,4f);
    }
}




