using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Items;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class ItemSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI Elements")]
    [SerializeField] private Image icon; // Ikona przedmiotu
    [SerializeField] private TMP_Text quantityText; // Tekst iloœci przedmiotów
    [SerializeField] private Image highlight; // Obraz do wyró¿nienia wybranego slotu

    private Item currentItem; // Aktualny przedmiot w slocie

    public System.Action<ItemSlot> OnSlotClicked; // Delegat obs³uguj¹cy klikniêcie slotu

    public Item CurrentItem => currentItem;

    private bool isTooltipActive = false; // Flaga kontroluj¹ca aktywnoœæ tooltipa

    protected void Start()
    {
        //base.Start();

        // Ukryj wyró¿nienie na pocz¹tku
        if (highlight != null)
        {
            highlight.enabled = false;
        }

        // Ustaw funkcjê na klikniêcie
        GetComponent<Button>().onClick.AddListener(() => HandleClick());
    }

    // Ustaw dane przedmiotu w slocie
    public void SetItem(Item item)
    {
        currentItem = item;
        icon.sprite = item.itemDataContainer.icon;
        icon.enabled = true;

        if (item.itemDataContainer.isStackable && item.quantity > 1)
        {
            quantityText.text = item.quantity.ToString();
        }
        else
        {
            quantityText.text = "";
        }
    }

    // Wyczyœæ slot
    public void ClearSlot()
    {
        currentItem = null;
        icon.sprite = null;
        icon.enabled = false;
        quantityText.text = "";

        // Ukryj wyró¿nienie
        if (highlight != null)
        {
            highlight.enabled = false;
        }
    }

    // Wyró¿nij slot
    public void Select()
    {
        if (highlight != null)
        {
            highlight.enabled = true;
        }
    }

    // Cofnij wyró¿nienie slotu
    public void Deselect()
    {
        if (highlight != null)
        {
            highlight.enabled = false;
        }
    }

    // Obs³uga klikniêcia slotu
    private void HandleClick()
    {
        OnSlotClicked?.Invoke(this);
    }

    public bool IsHighlightActive() { 
        if (highlight.IsActive()) return true;
        else return false;}

    private string GetTooltipText(Item item)
    {
        return $"{item.itemDataContainer.itemName}\n{item.itemDataContainer.description}\n" +
               $"Damage: {item.itemDataContainer.damage}\n" +
               $"Heal: {item.itemDataContainer.healAmount}\n" +
               $"Value: {item.itemDataContainer.value}";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentItem != null && !isTooltipActive)
        {
            string tooltipText = GetTooltipText(currentItem);
            Vector3 tooltipPosition = Input.mousePosition;
            isTooltipActive = true;
            // Wywo³aj TooltipManager, aby wyœwietliæ tooltip
            TooltipManager.instance.ShowTooltip(tooltipPosition, tooltipText);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isTooltipActive)
        {
            isTooltipActive = false;
            // Ukryj tooltip, gdy kursor opuœci slot
            TooltipManager.instance.HideTooltip();
        }
    }
}
