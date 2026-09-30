using SlimeyGarden.Player.Inventory;
using SlimeyGarden.Player.UI.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HotbarSlot : MonoBehaviour
{
    public StorageSlot currentSlot;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text text;
    public ItemObject grabbedItem;

    public void SelectSlot(StorageSlot slot)
    {
        currentSlot = slot;
        if(currentSlot != null)
        {
            icon.sprite = slot.currentItem.Key.itemIcon;
            if (icon.sprite != null)
            {
                icon.color = new Color(1, 1, 1, 1);
            }
            else
            {
                icon.color = new Color(1, 1, 1, 0);
            }
            if (currentSlot.currentItem.Value > 0)
            {
                text.text = $"{currentSlot.currentItem.Key.itemID} x{currentSlot.currentItem.Value}";
            }
            else
            {
                text.text = currentSlot.currentItem.Key.itemID;
            }
        }
        else
        {
            icon.sprite = null;
            icon.color = new Color(1, 1, 1, 0);
            text.text = "";
        }
    }
}