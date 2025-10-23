using System.Collections.Generic;
using UnityEngine;
using Items;

public class Inventory : MonoBehaviour
{
    public List<Item> items = new List<Item>(); // Lista przechowuj¹ca przedmioty
    public int maxInventorySize = 20; // Maksymalna liczba przedmiotów w ekwipunku

    public bool HasItem(Item item)
    {
        // Sprawdzamy, czy ekwipunek zawiera przedmiot o tej samej nazwie
        foreach (Item existingItem in items)
        {
            if (existingItem.itemDataContainer.itemName == item.itemDataContainer.itemName)
            {
                return true;
            }
        }
        return false;
    }

    public bool AddItem(Item item)
    {
        // Sprawdzamy, czy przedmiot ju¿ istnieje w ekwipunku
        bool hasItem = HasItem(item);

        // Jeœli ekwipunek jest pe³ny, nie mo¿na dodaæ nowego przedmiotu
        if (items.Count >= maxInventorySize)
        {
            Debug.Log("Ekwipunek jest pe³ny!");
            return false;
        }

        if (hasItem && item.itemDataContainer.isStackable)
        {
            // Zwiêksz iloœæ istniej¹cego przedmiotu
            foreach (Item existingItem in items)
            {
                if (existingItem.itemDataContainer.itemName == item.itemDataContainer.itemName) // Porównanie na podstawie nazwy przedmiotu
                {
                    existingItem.quantity += item.quantity;
                    Debug.Log($"Zwiêkszono iloœæ {item.itemDataContainer.itemName} do {existingItem.quantity}.");
                    return true;
                }
            }
        }
        else
        {
            // Dodaj nowy przedmiot do ekwipunku
            items.Add(item);
            Debug.Log($"Dodano {item.itemDataContainer.itemName} do ekwipunku.");
            return true;
        }

        // Jeœli nie uda³o siê dodaæ ani zwiêkszyæ iloœci, zwróæ false
        Debug.Log($"Nie mo¿na dodaæ {item.itemDataContainer.itemName} do ekwipunku.");
        return false;
    }

    public bool RemoveItem(Item item)
    {
        // SprawdŸ, czy przedmiot istnieje w ekwipunku
        if (!HasItem(item))
        {
            Debug.Log($"Przedmiot {item.itemDataContainer.itemName} nie znajduje siê w ekwipunku!");
            return false;
        }

        if (item.itemDataContainer.isStackable)
        {
            // Szukamy przedmiotu i zmniejszamy jego iloœæ, jeœli to mo¿liwe
            foreach (Item currentItem in items)
            {
                if (currentItem.itemDataContainer.itemName == item.itemDataContainer.itemName) // Porównanie na podstawie nazwy przedmiotu
                {
                    if (currentItem.quantity > 1)
                    {
                        currentItem.quantity--;
                        Debug.Log($"Zmniejszono iloœæ {item.itemDataContainer.itemName} do {currentItem.quantity}.");
                        return true;
                    }
                    else
                    {
                        items.Remove(currentItem);
                        Debug.Log($"Usuniêto ostatni¹ sztukê {item.itemDataContainer.itemName}.");
                        return true;
                    }
                }
            }
        }
        else
        {
            // Usuwamy przedmiot, jeœli nie jest stackowalny
            items.Remove(item);
            Debug.Log($"Usuniêto przedmiot: {item.itemDataContainer.itemName}.");
            return true;
        }

        // Jeœli nic siê nie sta³o, zwracamy false
        Debug.Log($"Nie uda³o siê usun¹æ przedmiotu: {item.itemDataContainer.itemName}.");
        return false;
    }


    public void Loot(List<Item> lootableInventory)
    {
        foreach (Item item in lootableInventory)
        {
            AddItem(item);
        }
        lootableInventory.Clear();
    }
}
