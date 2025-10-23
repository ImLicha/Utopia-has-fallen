using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "Game/ItemData")]
public class ItemData : ScriptableObject
{
    // G³ówna kategoria przedmiotu
    public enum ItemType
    {
        Rifle,
        Pistol,
        Melee,
        Throwable,
        Ammo,
        Consumable
    }

    // Podkategorie dla broni
    public enum RifleType
    {
        None,
        Rifle,
        Shotgun,
        SniperRifle
    }

    public enum PistolType
    {
        None,
        Pistol
    }

    public enum MeleeType
    {
        None,
        Mace,
        Knife,
        Sword,
        Spear,
        Axe
    }

    // Dane przedmiotu
    public string itemName;
    public Sprite icon;
    [TextArea]
    public string description;
    public bool isStackable;

    public GameObject model;

    public float damage = 0f;
    public int capacity = 0;
    public float firerate = 0f;

    public float healAmount = 0f;
    public float foodAmount = 0f;
    public float waterAmount = 0f;
    public float healSpeed = 0f;

    public int value; // Wartoœæ przedmiotu (np. w walucie)
    public ItemType type; // Typ przedmiotu

    // Dodajemy pola, które bêd¹ przechowywaæ wybrany typ podkategorii
    public RifleType rifleType;
    public PistolType pistolType;
    public MeleeType meleeType;
}


public class ItemDataLoader : MonoBehaviour
{
    public static ItemData[] GetAllItemData()
    {
        // £aduje wszystkie obiekty ItemData w folderze Resources
        ItemData[] itemDataArray = Resources.LoadAll<ItemData>("");

        if (itemDataArray == null || itemDataArray.Length == 0)
        {
            Debug.LogWarning("No ItemData assets found in Resources!");
        }

        return itemDataArray;
    }
}