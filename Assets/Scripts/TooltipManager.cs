using TMPro;
using UnityEngine;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager instance;

    [SerializeField] private GameObject tooltipPanel; // Panel tooltipa
    [SerializeField] private TMP_Text tooltipText;    // Tekst w tooltipie
    [SerializeField] private Vector2 offset = new Vector2(10f, 10f); // Przesuniêcie tooltipa od kursora

    private RectTransform canvasRect;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        HideTooltip();
        canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
    }

    public void ShowTooltip(Vector3 position, string text)
    {
        if (tooltipPanel != null && tooltipText != null)
        {
            tooltipText.text = text;

            // Przesuñ tooltip do pozycji z offsetem
            Vector3 newPos = position + (Vector3)offset;

            // SprawdŸ, czy tooltip mieœci siê w granicach ekranu
            newPos = ClampToScreen(newPos);

            tooltipPanel.transform.position = newPos;
            tooltipPanel.SetActive(true);
        }
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }

    private Vector3 ClampToScreen(Vector3 position)
    {
        Vector3 clampedPosition = position;

        if (canvasRect != null)
        {
            Vector2 canvasSize = canvasRect.sizeDelta;
            Vector2 tooltipSize = tooltipPanel.GetComponent<RectTransform>().sizeDelta;

            // Wyznacz granice ekranu w przestrzeni kanwy
            Vector2 minBounds = tooltipSize * 0.5f;
            Vector2 maxBounds = canvasSize - minBounds;

            clampedPosition.x = Mathf.Clamp(position.x, minBounds.x, maxBounds.x);
            clampedPosition.y = Mathf.Clamp(position.y, minBounds.y, maxBounds.y);
        }

        return clampedPosition;
    }
}
