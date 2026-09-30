namespace SlimeyGarden.Utilities
{
    using UnityEngine;

    public interface IDamagable
    {
        public void OnDamage(float count, GameObject agressor) { }
    }
}