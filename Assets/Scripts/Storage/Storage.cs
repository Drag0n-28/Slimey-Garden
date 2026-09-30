namespace SlimeyGarden.Player.Inventory
{
    using System.Collections.Generic;
    using UnityEngine;

    [System.Serializable]
    public class Storage
    {
        [SerializeField] public Dictionary<ItemScriptableObject, int> items = new();

        public void AddItem(ItemScriptableObject item, int count)
        {
            if (items.ContainsKey(item))
            {
                items[item] += count;
            }
            else
            {
                items.Add(item, count);
            }
        }

        public void AddItem(KeyValuePair<ItemScriptableObject, int> item)
        {
            if (items.ContainsKey(item.Key))
            {
                items[item.Key] += item.Value;
            }
            else
            {
                items.Add(item.Key, item.Value);
            }
        }

        public void RemoveItem(ItemScriptableObject item)
        {
            if (items.ContainsKey(item))
            {
                items.Remove(item);
            }
        }

        public void RemoveItem(ItemScriptableObject item, int count)
        {
            if (items.ContainsKey(item))
            {
                if (count < items[item])
                {
                    items[item] -= count;
                }
                else
                {
                    items.Remove(item);
                }
            }
        }
    }
}