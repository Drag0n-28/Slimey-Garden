using SlimeyGarden.Player;
using SlimeyGarden.Player.Inventory;
using SlimeyGarden.Player.Inventory.Item;
using SlimeyGarden.Player.UI.Inventory;
using SlimeyGarden.Utilities;
using UnityEngine;

public class PlayerHotbar : MonoBehaviour
{
    public HotbarSlot[] hotbarSlots = new HotbarSlot[9];
    [SerializeField] HotbarSelector selecotor;
    public int currentSelectedSlotIndex;
    [SerializeField] Transform hand;
    public ItemObject currentItem;
    public bool isInUI;
    private PlayerController controller;
    private void Awake()
    {
        VitalComponents.Register(this);
    }

    private void Start()
    {
        controller = VitalComponents.Get<PlayerController>();
    }

    private void Update()
    {

        if (InputManager.inputs["AnyAlphaKey"].WasPressedThisFrame() && !isInUI)
        {
            if (InputManager.GetAlphaKey(out int _int))
            {
                selecotor.SelectSlot((hotbarSlots[_int - 1].transform as RectTransform).anchoredPosition);
                SelectSlot(hotbarSlots[_int - 1].currentSlot);
                currentSelectedSlotIndex = _int - 1;
            }
        }


        if (!isInUI)
        {
            if (InputManager.inputs["Primary"].WasPressedThisFrame())
            {
                bool isCollides = Physics.Raycast(Camera.main.ScreenPointToRay(InputManager.inputs["Point"].ReadValue<Vector2>()), out RaycastHit hitInfo, 1, 1, QueryTriggerInteraction.Ignore);
                if (currentItem != null)
                {
                    foreach (var item in currentItem.GetComponents<ItemScript>())
                    {
                        if (isCollides)
                        {
                            item.OnPrimaryUse(new(hitInfo.collider.gameObject, hitInfo, controller));
                        }
                        else
                        {
                            item.OnPrimaryUse(new(null, hitInfo, controller));
                        }
                    }
                }
            }

            if (InputManager.inputs["Secondary"].WasPressedThisFrame())
            {
                Physics.Raycast(Camera.main.ScreenPointToRay(InputManager.inputs["Point"].ReadValue<Vector2>()), out RaycastHit hitInfo, 1, 1, QueryTriggerInteraction.Ignore);
                if (currentItem != null)
                {
                    foreach (var item in currentItem.GetComponents<ItemScript>())
                    {
                        item.OnSecondaryUse(new(hitInfo.collider.gameObject, hitInfo, controller));
                    }
                }
            }
        }
    }

    public void SelectSlot(StorageSlot slot)
    {
        if(currentItem != null)
        {
            hotbarSlots[currentSelectedSlotIndex].currentSlot.UpdateScriptVariables(currentItem.GetComponents<ItemScript>());
            Destroy(currentItem.gameObject);
            currentItem = null;
        }
        if (slot == null) return;
        ItemObject item = Instantiate(slot.currentItem.Key.itemPrefab, hand).GetComponent<ItemObject>();
        item.transform.position = hand.position;
        item.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        if(item.TryGetComponent<Rigidbody>(out var itemRb)) { itemRb.constraints = RigidbodyConstraints.FreezeAll; }
        currentItem = item;
        hotbarSlots[currentSelectedSlotIndex].grabbedItem = item;
        foreach (Collider coll in item.GetComponentsInChildren<Collider>())
        {
            coll.enabled = false;
        }

        foreach(var scriptVariables in slot.itemScriptsVariables)
        {
            Component comp;
            bool isComponentExists = item.TryGetComponent(scriptVariables.Key, out comp);
            if (!isComponentExists)
            {
                comp = item.gameObject.AddComponent(scriptVariables.Key);
                
            }

            JsonUtility.FromJsonOverwrite(scriptVariables.Value, comp);
        }
    }

    public void AssignSlot(int index, StorageSlot slot)
    {
        
        foreach (HotbarSlot hotbarSlot in hotbarSlots)
        {
            if (hotbarSlot.currentSlot == slot)
            {
                hotbarSlot.SelectSlot(null);
            }
        }

        hotbarSlots[index].SelectSlot(slot);
    }
}
