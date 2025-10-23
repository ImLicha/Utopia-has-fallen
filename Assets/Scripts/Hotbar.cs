using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Items;
using UnityEngine.ProBuilder.MeshOperations;

public class Hotbar : MonoBehaviour
{

    [SerializeField]
    Transform weaponsSpawnPoint;

    public Equipment equipment; // Referencja do klasy Equipment
    public List<ItemSlot> equipmentSlots; // Sloty w interfejsie u¿ytkownika
    public TextMeshProUGUI selectedWeaponText; // Wyœwietla nazwê wybranej broni (opcjonalnie)

    Item currentWeapon = null;

    GameObject weaponModel;

    private string selectedSlot; // Aktualnie wybrany slot (np. "Rifle")

    void Start()
    {
        //// Rejestracja panelu w UIManager
        //UIManager.instance.RegisterUIElement("Hotbar", this.gameObject, null);

        //this.gameObject.SetActive(true);

        UpdateHotbarUI();
        
        SetSelectedSlot(null);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            HandleSlotSelection(0, "Rifle");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            HandleSlotSelection(1, "Pistol");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            HandleSlotSelection(2, "Melee");
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            HandleSlotSelection(3, "Throwable");
        }

        UpdateHotbarUI();
    }


    void HandleSlotSelection(int slotIndex, string slotName)
    {
        // Jeœli ju¿ wybrany slot jest ponownie klikniêty, odznacz go
        if (selectedSlot == slotName)
        {
            DeselectAllItems();
            currentWeapon = null; // Usuñ obecnie wybran¹ broñ
            UpdateEquippedWeaponModel();
            SetSelectedSlot(null); // Resetuj zaznaczenie
        }
        else
        {
            // Wybierz nowy slot
            DeselectAllItems();
            equipmentSlots[slotIndex].Select();
            currentWeapon = equipmentSlots[slotIndex].CurrentItem;
            UpdateEquippedWeaponModel();
            OnHotbarButtonClicked(slotName);
        }
    }


    void DeselectAllItems()
    {
        foreach (var equipmentSlot in equipmentSlots)
        {
            equipmentSlot.Deselect();
        }
    }

    public void OnHotbarButtonClicked(string slotName)
    {
        if (equipment == null) return;
        SetSelectedSlot(slotName);
        
    }

    private void SetSelectedSlot(string slotName)
    {
        selectedSlot = slotName;

        if (selectedWeaponText != null)
        {
            selectedWeaponText.text = selectedSlot != null && equipment.GetEquipment()[selectedSlot] != null
                ? $"Selected: {equipment.GetEquipment()[selectedSlot].itemDataContainer.name}"
                : "No weapon selected";
        }
    }

    public void UpdateHotbarUI()
    {
        if (equipment == null) return;

        Dictionary<string, Item> currentEquipment = equipment.GetEquipment();

        for (int i = 0; i < equipmentSlots.Count; i++)
        {
            ItemSlot slot = equipmentSlots[i];

            // Dopasuj slot do w³aœciwego typu broni
            string slotType = GetSlotTypeByIndex(i);

            if (currentEquipment.ContainsKey(slotType))
            {
                Item item = currentEquipment[slotType];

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
    }

    void UpdateEquippedWeaponModel()
    {
        // Usuñ istniej¹cy model, jeœli jest
        if (weaponModel != null)
        {
            Destroy(weaponModel);
            weaponModel = null;
        }

        // Jeœli jest nowy przedmiot, instancjuj model
        if (currentWeapon != null && currentWeapon.itemDataContainer.model != null)
        {
            weaponModel = Instantiate(currentWeapon.itemDataContainer.model, weaponsSpawnPoint);

            // Zachowaj pozycjê i rotacjê domyœln¹ z prefaba
            weaponModel.transform.localPosition = weaponModel.transform.localPosition;
            weaponModel.transform.localRotation = weaponModel.transform.localRotation;
        }
    }




    // Wywo³ane, gdy slot zostanie klikniêty
    private void OnSlotClicked(ItemSlot slot)
    {
        if (selectedSlot != null)
        {
            // Usuñ poprzednie wyró¿nienie
            foreach (var itemSlot in equipmentSlots)
            {
                itemSlot.Deselect();
            }
        }

        slot.Select();
        selectedSlot = GetSlotTypeBySlot(slot);
        //Debug.Log($"Selected slot: {selectedSlot}");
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
