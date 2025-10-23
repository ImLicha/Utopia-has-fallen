using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Items;

public class EquipmentUI : MonoBehaviour
{
    public GameObject eqPanel; // Panel ekwipunku
    public TMP_Text title;

    public List<ItemSlot> equipmentSlots; // Sloty w interfejsie u¿ytkownika

    public Button unequipButton; // Przycisk do od³¹czania przedmiotów

    public Equipment playerEq;


    private string selectedSlotType; // Wybrany typ slotu

    void Start()
    {
        // Rejestracja panelu w UIManager
        UIManager.instance.RegisterUIElement("Equipment", eqPanel, title);

        // Ustaw obs³ugê przycisku od³¹czania
        unequipButton.onClick.AddListener(OnUnequipClicked);
        unequipButton.interactable = false;
        // Ukryj panel na start
        eqPanel.SetActive(false);
    }

    private void Update()
    {
        
    }

    // Aktualizuje interfejs u¿ytkownika
    public void UpdateUI(Dictionary<string, Item> equipment)
    {
        for (int i = 0; i < equipmentSlots.Count; i++)
        {
            ItemSlot slot = equipmentSlots[i];

            // Dopasuj slot do w³aœciwego typu broni
            string slotType = GetSlotTypeByIndex(i);

            if (equipment.ContainsKey(slotType))
            {
                Item item = equipment[slotType];

                if (item != null)
                {
                    slot.SetItem(item);
                }
                else
                {
                    slot.ClearSlot();
                }

                slot.OnSlotClicked = OnSlotClicked;
            }
        }

        // Zaktualizuj nag³ówek z obecnie u¿ywan¹ broni¹
        //string current = currentWeapon != null ? currentWeapon.name : "None";
        //title.text = $"Current Weapon: {current}";
    }



    // Wywo³ane, gdy slot zostanie klikniêty
    private void OnSlotClicked(ItemSlot slot)
    {
        if (selectedSlotType != null)
        {
            // Usuñ poprzednie wyró¿nienie
            foreach (var itemSlot in equipmentSlots)
            {
                itemSlot.Deselect();
            }
        }

        slot.Select();
        selectedSlotType = GetSlotTypeBySlot(slot);
        Debug.Log($"Selected slot: {selectedSlotType}");

        // Aktywuj przycisk zdejmowania, jeœli w slocie jest przedmiot
        unequipButton.interactable = slot.CurrentItem != null;
    }

    // Wywo³ane, gdy przycisk od³¹czania zostanie klikniêty
    private void OnUnequipClicked()
    {
        if (!string.IsNullOrEmpty(selectedSlotType))
        {
            playerEq.Unequip(selectedSlotType);
            selectedSlotType = null;

            // Wy³¹cz przycisk od³¹czania
            unequipButton.interactable = false;

            // Odœwie¿ interfejs u¿ytkownika
            UpdateUI(playerEq.GetEquipment());
        }
    }

    // Mapuje indeks slotu na jego typ
    private string GetSlotTypeByIndex(int index)
    {
        switch (index)
        {
            case 0: return "Rifle";
            case 1: return "Pistol";
            case 2: return "Melee";
            case 3: return "Throwable";
            default: return null;
        }
    }

    // Mapuje slot na jego typ na podstawie indeksu
    private string GetSlotTypeBySlot(ItemSlot slot)
    {
        int index = equipmentSlots.IndexOf(slot);
        return GetSlotTypeByIndex(index);
    }
}
