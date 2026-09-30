namespace SlimeyGarden.Slimes.Utilities
{
    using SlimeyGarden.Player;
    using SlimeyGarden.Utilities;
    using UnityEngine;

    public class SlimeDisabler : MonoBehaviour
    {
        Transform player;
        private void Start()
        {
            GetComponent<SphereCollider>().radius = Slime.thinkingDistance;
            player = VitalComponents.Get<PlayerController>().transform;
        }
        private void Update()
        {
            transform.position = player.position;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out DisabledSlime slime1) && slime1.canEnable)
            {
                slime1.slime.SetActive(true);
                Destroy(slime1.gameObject);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out Slime slime))
            {

                GameObject disabledSlime = Instantiate(new GameObject("DisabledSlime"));
                SphereCollider coll = disabledSlime.AddComponent<SphereCollider>();
                disabledSlime.transform.position = slime.transform.position;
                coll.radius = 1;
                coll.isTrigger = true;
                disabledSlime.AddComponent<DisabledSlime>().slime = other.gameObject;
                slime.gameObject.SetActive(false);
                return;
            }
            if (other.TryGetComponent(out DisabledSlime disabledSlime1))
            {
                disabledSlime1.canEnable = true;
            }
        }
    }

}