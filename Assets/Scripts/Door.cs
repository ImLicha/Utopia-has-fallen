using UnityEngine;

public class Door : Interactable
{
    Animator animator;
    bool isOpen = false;
    bool canInteract = false; // Flaga, czy gracz mo¿e wchodziæ w interakcjê

    public override void CloseInteraction()
    {
        throw new System.NotImplementedException();
    }

    public override void Interact()
    {
        // Jeœli gracz mo¿e wchodziæ w interakcjê
        if (canInteract)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Drzwi zosta³y otwarte!");

                // Otwieranie lub zamykanie drzwi
                isOpen = !isOpen;
                animator.SetBool("doorOpen", isOpen);
            }
        }
        else
        {
            Debug.Log("PodejdŸ bli¿ej, aby otworzyæ drzwi.");
        }
    }

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Wywo³uj Interact tylko, gdy gracz naciska "E"
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // SprawdŸ, czy obiekt, który wszed³ w trigger, to gracz
        if (other.CompareTag("Player"))
        {
            Debug.Log("Gracz jest w zasiêgu drzwi.");
            canInteract = true; // Ustaw flagê, ¿e gracz mo¿e wchodziæ w interakcjê
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // SprawdŸ, czy obiekt, który opuœci³ trigger, to gracz
        if (other.CompareTag("Player"))
        {
            Debug.Log("Gracz opuœci³ zasiêg drzwi.");
            canInteract = false; // Ustaw flagê, ¿e gracz nie mo¿e wchodziæ w interakcjê
        }
    }
}
