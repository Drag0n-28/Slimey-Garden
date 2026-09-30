namespace SlimeyGarden.Player.Inventory
{
    using System.Collections.Generic;
    using UnityEngine;

    public class StorageManager : MonoBehaviour
    {
        public static Dictionary<string, Storage> storageDictionary = new Dictionary<string, Storage>();
    }

}