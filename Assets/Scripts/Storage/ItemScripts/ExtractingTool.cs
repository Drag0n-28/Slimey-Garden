using NUnit.Framework;
using SlimeyGarden.Player;
using SlimeyGarden.Player.Inventory.Item;
using SlimeyGarden.Utilities;
using System;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.Diagnostics;

public class ExtractingTool : ItemScript, ITool
{

    public int Efficiency { get; set; }
    public int Durability { get; set; }

    public int startEfficiency;
    public int startDurability;
    public float useSpeed;
    public float useDelay;
    public bool isAttacking;

    private void Start()
    {
        Efficiency = startEfficiency;
        Durability = startDurability;
    }
    public override void OnPrimaryUse(UseContext context)
    {
        
        if (!isAttacking)
        {
                Invoke("ActualUse", useSpeed);
                isAttacking = true;
        }
        
    }
    public override void OnSecondaryUse(UseContext context){}

    void ActualUse()
    {
        var currentContext = PlayerController.GetCurrentContext();
        if(currentContext.useObject != null)
        {
            if (currentContext.useObject.TryGetComponent(out IDamagable damagable))
            {
                damagable.OnDamage(Efficiency, currentContext.player.gameObject);
                Durability--;
                
            }
        }
        isAttacking = false;

    }
}
