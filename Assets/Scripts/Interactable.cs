using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    // Czy obiekt jest aktualnie interaktywny
    [SerializeField]
    private bool isInteractive = true;

    // Podœwietlenie obiektu (opcjonalne)
    [SerializeField]
    private Renderer objectRenderer;

    [SerializeField]
    private Color highlightColor = Color.yellow;

    private Color originalColor;

    private void Start()
    {
        // Zapamiêtanie oryginalnego koloru obiektu
        if (objectRenderer != null)
        {
            originalColor = objectRenderer.material.color;
        }
    }

    // Funkcja do wywo³ywania interakcji (do zaimplementowania przez klasy dziedzicz¹ce)
    public abstract void Interact();

    // Funkcja do koñczenia interakcji (do zaimplementowania przez klasy dziedzicz¹ce)
    public abstract void CloseInteraction();

    // Funkcja wywo³ywana, gdy gracz "celuje" w obiekt
    public virtual void OnFocus()
    {
        if (isInteractive && objectRenderer != null)
        {
            objectRenderer.material.color = highlightColor;
        }
    }

    // Funkcja wywo³ywana, gdy gracz przestaje "celowaæ" w obiekt
    public virtual void OnLoseFocus()
    {
        if (objectRenderer != null)
        {
            objectRenderer.material.color = originalColor;
        }
    }

    // Funkcja do w³¹czania/wy³¹czania interaktywnoœci
    public void SetInteractive(bool value)
    {
        isInteractive = value;
    }

    // Funkcja sprawdzaj¹ca, czy obiekt jest interaktywny
    public bool IsInteractive()
    {
        return isInteractive;
    }
}
