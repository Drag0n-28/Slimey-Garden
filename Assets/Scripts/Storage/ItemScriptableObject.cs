namespace SlimeyGarden.Player.Inventory
{
    using System;
    using System.Collections.Generic;
    using Unity.Collections;
    using UnityEngine;


    public enum ItemType
    {
        None,
        Material,
        Tool,
        Weapon,
        Usables,
        SlimeHealing,
        Berry,
        Fruit,
        Vegetable,
        Grain,
        Helmet,
        Chestplate,
        Leggins,
        Boots,
        Bracelet,
        BraceletUpgrade
    }
    [CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item", order = 3), Serializable]

    public class ItemScriptableObject : ScriptableObject
    {
        [Tooltip("В целях дальнейшего перевода, записывать в формате item_name")] public string itemID;
        public ItemType itemType;
        public float weight;
        public float volume;
        public float foodSaturation;
        public Sprite itemIcon;
        public GameObject itemPrefab;
        [Tooltip("Если у предмета есть свойства по типу прочности, заряда и т.д. Переменная должна быть false")] public bool canStack;
        [NonSerialized] public Dictionary<string, object> data = new();
    }
}