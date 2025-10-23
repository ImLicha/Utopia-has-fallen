using System.Collections.Generic;
using UnityEngine;
using Items;

public class Lootable : Interactable
{
    private bool playerInRange = false;
    private bool isOpen = false;

    public List<Item> lootItems = new List<Item>(); // Przedmioty w łupie

    public LootUI lootableUI; // UI obsługujące łup

    private Inventory playerInventory; // Referencja do ekwipunku gracza

    public List<ItemData> availableLootItems = new List<ItemData>(); // Lista dostępnych przedmiotów do wylosowania

    public int minLootItems = 1; // Minimalna liczba przedmiotów w loot'cie
    public int maxLootItems = 5; // Maksymalna liczba przedmiotów w loot'cie

    private void Start()
    {
        playerInventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
        lootableUI = UIManager.instance.GetUIElement<LootUI>("Loot");
        LoadAllItemData();

        // Generowanie loot'u przy starcie
        GenerateLoot();
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!isOpen)
            {
                OpenLoot();
            }
            else
            {
                CloseLoot();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Gracz w pobliżu przedmiotu do złupienia! Naciśnij 'E', aby otworzyć.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInRange = false;
            CloseLoot();
            Debug.Log("Gracz opuścił strefę łupu.");
        }
    }

    public override void Interact()
    {
        OpenLoot();
    }

    private void OpenLoot()
    {
        lootableUI.gameObject.SetActive(true);
        isOpen = true;
        lootableUI.SetLoot(lootItems, playerInventory);
        lootableUI.OpenLootUI();
    }

    private void CloseLoot()
    {
        isOpen = false;
        lootableUI.CloseLootUI();
        //lootableUI.gameObject.SetActive(false);
    }

    public override void CloseInteraction()
    {
        throw new System.NotImplementedException();
    }

    private void LoadAllItemData()
    {
        // Pobieramy wszystkie dostępne ItemData z folderu Resources
        ItemData[] allItemData = ItemDataLoader.GetAllItemData();

        // Dodajemy je do listy availableLootItems
        availableLootItems.Clear();  // Czyszczenie listy przed dodaniem nowych danych
        availableLootItems.AddRange(allItemData); // Dodajemy wszystkie dostępne ItemData
    }

    // Metoda do losowania loot'u
    private void GenerateLoot()
    {
        lootItems.Clear();

        // Losujemy liczbę przedmiotów w loot'cie
        int numberOfItems = Random.Range(minLootItems, maxLootItems + 1);

        for (int i = 0; i < numberOfItems; i++)
        {
            // Losujemy przedmiot z listy dostępnych przedmiotów
            ItemData randomItemData = availableLootItems[Random.Range(0, availableLootItems.Count)];

            // Tworzymy nowy przedmiot
            Item newItem = new Item(randomItemData);

            // Jeśli przedmiot jest stackowalny, losujemy ilość przedmiotów
            if (newItem.itemDataContainer.isStackable)
            {
                newItem.quantity = Random.Range(1, 11);  // Przykład: Ilość od 1 do 10
            }

            // Dodajemy przedmiot do listy lootItems
            lootItems.Add(newItem);
        }
        
        Debug.Log($"Wygenerowano {lootItems.Count} przedmiotów.");
    }

}
