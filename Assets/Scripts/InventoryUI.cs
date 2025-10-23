using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Items;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel; // Panel ekwipunku
    public List<ItemSlot> itemSlots; // Lista istniej¹cych slotów na przedmioty w UI

    public TMP_Text title; // Nag³ówek panelu ekwipunku

    public GameObject Player;
    Inventory inventory; // Referencja do klasy Inventory
    Equipment playerEq;
    Stats playerStats;
    PlayerCondition playerCondition;

    private ItemSlot selectedSlot = null; // Ostatnio klikniêty slot

    public Button equipUseButton; // Przycisk Equip/Use
    public Button removeButton; // Przycisk Remove


    void Start()
    {
        inventory = Player.GetComponent<Inventory>();
        playerEq = Player.GetComponent<Equipment>();
        playerStats = Player.GetComponent<Stats>();
        playerCondition = Player.GetComponent<PlayerCondition>();
        //inventory = GetComponent<Inventory>();

        UIManager.instance.RegisterUIElement("Inventory", inventoryPanel, title);

        // Dodajemy listenery do przycisków
        equipUseButton.onClick.AddListener(OnEquipUseClicked);
        removeButton.onClick.AddListener(OnRemoveClicked);
        // Ukrywamy panel ekwipunku na pocz¹tku
        // inventoryPanel.SetActive(false);
        // Wy³¹czamy przyciski na start
        equipUseButton.interactable = false;
        removeButton.interactable = false;
    }

    private void Update()
    {
        DisplayInventory();
    }

    // Wyœwietl zawartoœæ ekwipunku w UI
    public void DisplayInventory()
    {
        // Iterujemy przez dostêpne sloty i ustawiamy dane przedmiotów
        for (int i = 0; i < itemSlots.Count; i++)
        {
            if (i < inventory.items.Count)
            {
                itemSlots[i].SetItem(inventory.items[i]);
                itemSlots[i].OnSlotClicked = OnSlotClicked;
            }
            else
            {
                itemSlots[i].ClearSlot();
                itemSlots[i].OnSlotClicked = null;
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

        // W³¹czamy przyciski po wyborze slotu
        equipUseButton.interactable = true;
        removeButton.interactable = true;
    }

    // Funkcja wywo³ywana po klikniêciu przycisku Equip/Use
    private void OnEquipUseClicked()
    {
        if (selectedSlot == null || selectedSlot.CurrentItem == null) return;

        Item item = selectedSlot.CurrentItem;

        if (item.itemDataContainer.type == ItemData.ItemType.Rifle || item.itemDataContainer.type == ItemData.ItemType.Pistol || item.itemDataContainer.type == ItemData.ItemType.Melee || item.itemDataContainer.type == ItemData.ItemType.Throwable)
        {
            // Przyk³ad wyposa¿enia przedmiotu
            Debug.Log($"Wyposa¿y³eœ przedmiot: {item.itemDataContainer.itemName}");
            // Mo¿esz dodaæ logikê wyposa¿ania tutaj
            playerEq.Equip(item);

        }
        else if (item.itemDataContainer.type == ItemData.ItemType.Consumable)
        {
            Debug.Log($"U¿ywasz przedmiotu: {item.itemDataContainer.itemName}");
            GetComponent<Stats>().IncreaseHealth(item.itemDataContainer.healAmount);
            GetComponent<PlayerCondition>().IncreaseThirst(item.itemDataContainer.waterAmount);
            GetComponent<PlayerCondition>().IncreaseThirst(item.itemDataContainer.foodAmount);
            inventory.RemoveItem(item);
        }

        DisplayInventory();
    }

    // Funkcja wywo³ywana po klikniêciu przycisku Remove
    private void OnRemoveClicked()
    {
        if (selectedSlot == null || selectedSlot.CurrentItem == null) return;

        Item item = selectedSlot.CurrentItem;
        inventory.RemoveItem(item);

        Debug.Log($"Usuniêto przedmiot: {item.itemDataContainer.itemName}");

        selectedSlot.Deselect();
        selectedSlot = null;

        equipUseButton.interactable = false;
        removeButton.interactable = false;

        DisplayInventory();
    }

    // Zamknij UI ekwipunku
    public void CloseInventoryUI()
    {
        inventoryPanel.SetActive(false);

        // Jeœli u¿ywany jest UIManager, zamknij panel
        if (UIManager.instance != null)
        {
            UIManager.instance.CloseUIElement("Inventory");
        }
    }
}
