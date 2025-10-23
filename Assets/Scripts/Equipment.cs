using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Items;

public class Equipment : MonoBehaviour
{
    private Dictionary<string, Item> equipment = new Dictionary<string, Item>();
    private Item currentWeapon;

    public EquipmentUI equipmentUI;
    public Hotbar hotbarUI;
    public Inventory playerInventory; // Odniesienie do klasy Inventory

    void Start()
    {
        InitializeEQ();
        UpdateEquipmentUI();
    }

    void InitializeEQ()
    {
        equipment.EnsureCapacity(4);
        equipment.Add("Rifle", null);
        equipment.Add("Pistol", null);
        equipment.Add("Melee", null);
        equipment.Add("Throwable", null);
    }

    public void Equip(Item item)
    {
        if (item == null || playerInventory == null) return;

        string slot = GetSlotForItem(item);

        if (slot != null)
        {
            // Dodanie przedmiotu do odpowiedniego slotu w ekwipunku
            equipment[slot] = item;

            // Usuniêcie przedmiotu z ekwipunku gracza
            playerInventory.RemoveItem(item);

            Debug.Log($"Equipped {item.itemDataContainer.name} in {slot} slot.");
            UpdateEquipmentUI();
        }
        else
        {
            Debug.LogWarning("No valid slot for this item!");
        }
    }

    public void Unequip(string weaponType)
    {
        if (equipment.ContainsKey(weaponType) && equipment[weaponType] != null)
        {
            Item unequippedItem = equipment[weaponType];

            // Jeœli broñ jest u¿ywana, zmieñ aktualnie u¿ywan¹ broñ
            if (unequippedItem == currentWeapon)
            {
                currentWeapon = null;
            }

            // Dodaj broñ z powrotem do ekwipunku
            if (playerInventory != null)
            {
                playerInventory.AddItem(unequippedItem);
            }

            equipment[weaponType] = null;

            Debug.Log($"Unequipped {weaponType} and moved it back to inventory.");
            UpdateEquipmentUI();
        }
        else
        {
            Debug.LogWarning($"No weapon equipped in {weaponType} slot.");
        }
    }

    public Item GetWeaponInSlot(string slot)
    {
        if (equipment.ContainsKey(slot))
        {
            return equipment[slot];
        }
        return null;
    }

    public void UseWeapon(string weaponType)
    {
        if (equipment.ContainsKey(weaponType) && equipment[weaponType] != null)
        {
            currentWeapon = equipment[weaponType];
            Debug.Log($"Now using {weaponType}: {currentWeapon.itemDataContainer.name}");
            UpdateEquipmentUI();
        }
        else
        {
            Debug.LogWarning($"No weapon equipped in {weaponType} slot!");
        }
    }

    private string GetSlotForItem(Item item)
    {
        
        return item.itemDataContainer.type switch
        {
            
            ItemData.ItemType.Rifle => "Rifle",
            ItemData.ItemType.Pistol => "Pistol",
            ItemData.ItemType.Melee => "Melee",
            ItemData.ItemType.Throwable => "Throwable",
            _ => null,
        };
    }

    private void UpdateEquipmentUI()
    {
        if (equipmentUI != null)
        {
            equipmentUI.UpdateUI(equipment);
        }
    }

    public Dictionary<string, Item> GetEquipment() { return equipment; }
}


