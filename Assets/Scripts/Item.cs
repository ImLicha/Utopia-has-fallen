using UnityEngine;

namespace Items
{

    [System.Serializable]
    public class Item
    {
        public ItemData itemDataContainer;
        public int quantity;

        public Item(ItemData itemdata)
        {
            itemDataContainer = itemdata;
            quantity = 1; // Za³ó¿my, ¿e nowo dodany przedmiot zaczyna siê od iloœci 1
        }
    }
}