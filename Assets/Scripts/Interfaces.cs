namespace SlimeyGarden.Utilities
{
    using UnityEngine;

    public interface IDamagable
    {
        public abstract void OnDamage(float count, GameObject agressor);
    }

    public interface ITool
    {
        public int Durability { get; set; }
        public int Efficiency { get; set; }
    }
}