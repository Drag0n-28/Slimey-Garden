using UnityEngine;

public class Dash : ItemScript
{
    public override void OnPrimaryUse(UseContext context)
    {
        base.OnPrimaryUse(context);
        context.player.GetComponent<Rigidbody>().AddForce(context.player.transform.forward * 10, ForceMode.VelocityChange);

    }
}