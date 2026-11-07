using SlimeyGarden.Player;
using SlimeyGarden.Player.Inventory;
using SlimeyGarden.Utilities;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Extractable : MonoBehaviour, IDamagable
{
    public int chopCount;
    public int contentCount;
    [SerializeField] public Dictionary<ItemScriptableObject, int> tools = new();
    [SerializeField] int logSpawnSpacing;
    public ItemScriptableObject scriptableObject;
    private static PlayerHotbar hotbar;
    private bool canSpawnLoot;
    [NonSerialized] public KeyValuePair<ItemScriptableObject, int> content;

    private void Awake()
    {
        content = new KeyValuePair<ItemScriptableObject, int>(scriptableObject, contentCount);
        SceneManager.sceneUnloaded += (scene) =>{ canSpawnLoot = false; };
    }

    private bool IsSceneUnloading()
    {
        var prop = typeof(Scene).GetProperty("loadingState", BindingFlags.Instance | BindingFlags.NonPublic);
        if (prop == null) return false;
        var state = prop.GetValue(gameObject.scene, null);
        return state != null && state.ToString() == "Unloading";
    }


    private void Start()
    {
        hotbar = VitalComponents.Get<PlayerHotbar>();
    }

    public void OnDamage(float damage, GameObject agressor)
    {
        if (tools.ContainsKey(hotbar.currentItem.item.Key))
        {
            chopCount -= (int)damage * tools[hotbar.currentItem.item.Key];
            if (chopCount <= 0)
            {
                GiveLoot();
                canSpawnLoot = true;
                Destroy(gameObject);
            }
        }

    }

    void GiveLoot()
    {
        for (int i = 0; i < content.Value; i++)
        {
            GameObject obj = Instantiate(content.Key.itemPrefab);
            obj.transform.position = transform.position + new Vector3(UnityEngine.Random.Range(0, 0.2f), logSpawnSpacing * i, UnityEngine.Random.Range(0, 0.2f));
        }
    }

    private void OnDestroy()
    {
        if (!canSpawnLoot && !IsSceneUnloading())
        {
            GiveLoot();
        }
    }
}
