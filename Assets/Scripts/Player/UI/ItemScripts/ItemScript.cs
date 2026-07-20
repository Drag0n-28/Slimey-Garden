using TMPro.EditorUtilities;
using UnityEngine;
public class UseContext
{
    public GameObject useObject;
    public RaycastHit hit;
    public PlayerController player;
    public UseContext(GameObject _useObject, RaycastHit _hit, PlayerController controller)
    {
        useObject = _useObject;
        hit = _hit;
        player = controller;
    }
}
public class ItemScript : MonoBehaviour
{
    public bool isDroped;
    public int var1;
    public int var2;
    public int var3;
    public int var4;
    public int var5;
    public virtual void OnPrimaryUse(UseContext context)
    {

    }

    public virtual void OnSecondaryUse(UseContext context)
    {

    }
    
    public virtual void OnDrop()
    {
        isDroped = true;
    }

    public virtual void OnPickup()
    {
        isDroped = false;
    }
}
