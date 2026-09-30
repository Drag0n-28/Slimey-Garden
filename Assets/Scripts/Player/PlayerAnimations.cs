namespace SlimeyGarden.Player
{

    using UnityEngine;
    using UnityEngine.InputSystem;

    public class PlayerAnimations : MonoBehaviour
    {
        [SerializeField] float interpolationSpeed;
        private float interpolatedX = 0;
        private float interpolatedY = 0;
        private Animator anim;
        private PlayerMovement movement;
        private PlayerController controller;
        private Transform cameraTransform;

        private void Awake()
        {
            anim = GetComponent<Animator>();
            movement = GetComponent<PlayerMovement>();
            cameraTransform = Camera.main.transform;
            controller = GetComponent<PlayerController>();
        }

        void Update()
        {
            //Анимация ходьбы / Walk animation
            Vector3 move = InputManager.inputs["Move"].ReadValue<Vector2>();

            if (!controller.isInUI)
            {
                if (InputManager.inputs["Sprint"].phase != InputActionPhase.Performed)
                {
                    interpolatedX = Mathf.Lerp(interpolatedX, move.x / 2, interpolationSpeed * Time.deltaTime);
                    interpolatedY = Mathf.Lerp(interpolatedY, move.y / 2, interpolationSpeed * Time.deltaTime);
                }
                else if (InputManager.inputs["Crouch"].phase != InputActionPhase.Performed)
                {
                    interpolatedX = Mathf.Lerp(interpolatedX, move.x, interpolationSpeed * Time.deltaTime);
                    interpolatedY = Mathf.Lerp(interpolatedY, move.y, interpolationSpeed * Time.deltaTime);
                }
            }
            else
            {
                interpolatedX = Mathf.Lerp(interpolatedX, 0, interpolationSpeed * Time.deltaTime);
                interpolatedY = Mathf.Lerp(interpolatedY, 0, interpolationSpeed * Time.deltaTime);
            }


            anim.SetFloat("X", interpolatedX);
            anim.SetFloat("Y", interpolatedY);

            //Присед / Crouching
            if (InputManager.inputs["Crouch"].phase == InputActionPhase.Performed)
            {
                anim.SetBool("Crouched", true);
            }
            else
            {
                anim.SetBool("Crouched", false);
            }
            anim.SetBool("Falling", !movement.isGrounded);
        }
    }

}