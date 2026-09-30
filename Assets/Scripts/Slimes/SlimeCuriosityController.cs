namespace SlimeyGarden.Slimes.Utilities
{
    using SlimeyGarden.Player;
    using SlimeyGarden.Utilities;
    using System.Collections.Generic;
    using UnityEngine;

    public class SlimeCuriosityController : MonoBehaviour
    {
        [SerializeField] Slime slime;
        [SerializeField] PlayerController player;
        [SerializeField] Dictionary<GameObject, ExploredObjectState> exploredObjects;
        private void Start()
        {
            slime = GetComponentInParent<Slime>();
            player = slime.player;
            exploredObjects = slime.exploredObjects;
        }
        private void OnTriggerEnter(Collider other)
        {
            if (exploredObjects.ContainsKey(other.gameObject))
            {
                if (exploredObjects[other.gameObject] == ExploredObjectState.Dangerous)
                {
                    slime.SetScare(other.gameObject, 2);
                }
                return;
            }
            if (other.gameObject == player.gameObject && slime.currentEmotion != SlimeEmotions.Scared)
            {
                slime.SetCuriosity(other.gameObject);
                return;
            }
            if (other.TryGetComponent(out ObjectFlags flag))
            {
                foreach (ObjectFlagEnum _flag in flag.flags)
                {
                    if (_flag == ObjectFlagEnum.SlimeDangerous)
                    {
                        slime.SetScare(flag.gameObject, 2);
                        return;
                    }
                    else if (_flag == ObjectFlagEnum.SlimeExplorable && slime.currentEmotion != SlimeEmotions.Scared)
                    {
                        slime.SetCuriosity(other.gameObject);
                    }
                }
            }
        }
    }
}