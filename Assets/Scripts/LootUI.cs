using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Items;
public class LootUI : MonoBehaviour
{
    public GameObject lootPanel;
    public TMP_Text title;

    public List<ItemSlot> lootSlots; // Sloty dla przedmiotów w ³upie

    private List<Item> lootItems = new List<Item>(); // Przedmioty do z³upienia
    private ItemSlot selectedSlot = null; // Ostatnio klikniêty slot

    public Button lootButton; // Przycisk Loot

    public Inventory playerInventory; // Referencja do ekwipunku gracza

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIManager.instance.RegisterUIElement("Loot", lootPanel, title);

        this.gameObject.SetActive(false);
        // Dodajemy listener do przycisku Loot
        lootButton.onClick.AddListener(OnLootClicked);

        // Wy³¹czamy przycisk na start
        lootButton.interactable = false;
    }

    // Ustaw zawartoœæ ³upu
    public void SetLoot(List<Item> items, Inventory playerInventory)
    {
        this.lootItems = items;
        this.playerInventory = playerInventory;

        DisplayLoot();
    }

    // Wyœwietl zawartoœæ ³upu
    private void DisplayLoot()
    {
        for (int i = 0; i < lootSlots.Count; i++)
        {
            if (i < lootItems.Count)
            {
                lootSlots[i].SetItem(lootItems[i]);
                lootSlots[i].OnSlotClicked = OnSlotClicked;
            }
            else
            {
                lootSlots[i].ClearSlot();
                lootSlots[i].OnSlotClicked = null;
            }
        }
    }

    // Obs³uga klikniêcia slotu
    private void OnSlotClicked(ItemSlot slot)
    {
        if (selectedSlot != null)
        {
            selectedSlot.Deselect();
        }

        selectedSlot = slot;
        selectedSlot.Select();

        // W³¹czamy przycisk Loot po wyborze slotu
        lootButton.interactable = true;
    }

    // Funkcja wywo³ywana po klikniêciu przycisku Loot
    private void OnLootClicked()
    {
        if (selectedSlot == null || selectedSlot.CurrentItem == null) return;

        Item item = selectedSlot.CurrentItem;

        // Dodanie przedmiotu do ekwipunku gracza
        //if (playerInventory != null)
        //{
            playerInventory.AddItem(item);
            lootItems.Remove(item);
        //}

        Debug.Log($"Podniesiono przedmiot: {item.itemDataContainer.itemName}");

        selectedSlot.Deselect();
        selectedSlot = null;

        lootButton.interactable = false;

        DisplayLoot();
    }

    // Otwórz panel ³upu
    public void OpenLootUI()
    {
        UIManager.instance.OpenUIElement("Loot", "Loot:");
        DisplayLoot();

    }

    // Zamknij panel ³upu
    public void CloseLootUI()
    {
        UIManager.instance.CloseUIElement("Loot");
    }

    private void OnEnable()
    {
        DisplayLoot();
    }
}
