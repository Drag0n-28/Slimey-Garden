namespace SlimeyGarden.Player
{
    using SlimeyGarden.Player.Inventory.Item;
    using SlimeyGarden.Utilities;
    using UnityEngine;

    public class PlayerController : MonoBehaviour
    {
        [SerializeField] float interactionDistance;
        public float regenerationSpeed;
        public float health = 100;
        public float maxHealth = 100;
        public float maxOxygen = 100;
        public float oxygen = 100;
        public float slimeTrust = 40;
        [SerializeField] Rigidbody[] body;
        [SerializeField] Collider[] bodyColliders;
        public bool isInUI;
        public Rigidbody rb;

        private void Awake()
        {
            VitalComponents.Register(this);
            rb = GetComponent<Rigidbody>();
        }
        void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            foreach (Rigidbody b in body)
            {
                b.constraints = RigidbodyConstraints.FreezeAll;
            }
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            foreach (Collider collider in bodyColliders)
            {
                collider.enabled = false;
            }

        }

        void Update()
        {
            if (health < maxHealth * 0.3)
            {
                health += Time.deltaTime * regenerationSpeed;
            }

            if (InputManager.inputs["Interact"].WasPressedThisFrame() && !isInUI)
            {
                Interact();
            }
        }


        private void Interact()
        {
            if (Physics.Raycast(Camera.main.ScreenPointToRay(InputManager.inputs["Point"].ReadValue<Vector2>()), out RaycastHit hit, interactionDistance, 1, QueryTriggerInteraction.Ignore))
            {
                if(hit.collider.TryGetComponent(out Interactable interact)) interact.Interact();
            }
        }
        public void Damage(float count)
        {
            health -= count;
        }

        public static UseContext GetCurrentContext()
        {
            var player = VitalComponents.Get<PlayerController>();
            Ray ray = Camera.main.ScreenPointToRay(new(Screen.width / 2, Screen.height / 2));
            bool isCollided = Physics.Raycast(ray, out RaycastHit hitInfo, 2f);
            Debug.DrawRay(ray.origin, ray.direction, Color.blue);
            if (isCollided)
            {
                return new(hitInfo.collider.gameObject, hitInfo, player);

            }
            else
            {
                return new(null, hitInfo, player);
            }
        }
    }

}