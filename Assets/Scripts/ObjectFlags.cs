namespace SlimeyGarden.Utilities
{
    using UnityEngine;

    public enum ObjectFlagEnum
    {
        SlimeDangerous,
        SlimeExplorable
    }

    public class ObjectFlags : MonoBehaviour
    {
        public ObjectFlagEnum[] flags;
    }
}