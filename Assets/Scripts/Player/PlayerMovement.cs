namespace SlimeyGarden.Player
{
    using System.Collections;
    using System.Net.Sockets;
    using System.Runtime.CompilerServices;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.Rendering;

    public class PlayerMovement : MonoBehaviour
    {
        public float stamina;
        public float maxStamina;

        [SerializeField] float walkSpeed;
        [SerializeField] float runSpeed;
        [SerializeField] float jumpForce;
        [SerializeField] float slopeAngle;
        [SerializeField] float crouchInterpolationSpeed;
        [SerializeField] float currentSpeed = 5;
        [SerializeField] float crouchedColliderScale;
        [SerializeField] float runTreshold;
        [SerializeField] float staminaRecoverySpeed;
        [SerializeField] float staminaCoolDown;
        [SerializeField] float flyingCorrectionSpeed;
        [SerializeField] Collider croucedCollider;
        [SerializeField] float maxWalkSpeed;
        [SerializeField] float acceleration;
        [SerializeField] float byouacy;
        [SerializeField] float stopingForce;
        [SerializeField] float groundingForce;

        public float walkInterpolationSpeed;
        private float currentStaminaCoolDown;
        private float staticFriction;
        private float dynamicFriction;
        private float currentHeight;
        private float targetHeight;
        public bool isGrounded;
        private Vector3 walkDirection;
        private Vector3 move;
        private Rigidbody rb;
        private Transform camTransform;
        private CapsuleCollider _collider;
        private PlayerController controller;
        private bool swimming;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            controller = GetComponent<PlayerController>();
            camTransform = Camera.main.transform;
            _collider = GetComponent<CapsuleCollider>();
        }

        void Start()
        {
            staticFriction = _collider.material.staticFriction;
            dynamicFriction = _collider.material.dynamicFriction;
            croucedCollider.enabled = false;
        }

        private void Update()
        {
            //Напрваление движения / Movement Direction
            move = InputManager.inputs["Move"].ReadValue<Vector2>();
            walkDirection = transform.TransformDirection(new(move.x, 0, move.y));
            if (isGrounded && !controller.isInUI)
            {
                //Прыжок / Jump
                if (InputManager.inputs["Jump"].WasPressedThisFrame())
                {
                    rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
                }
            }
        }

        private void FixedUpdate()
        {
            //==================Поворот тела с камерой / Rotating body with camera=================
            Vector3 currentRotation = transform.eulerAngles;
            transform.eulerAngles = new Vector3(currentRotation.x, camTransform.eulerAngles.y, currentRotation.z);



            //========================Движение / Movement=========================
            //Контроль скорости / Speed control
            if (move.magnitude != 0)
            {
                if (InputManager.inputs["Sprint"].IsPressed() && stamina > 0 && move.magnitude > 0.1f && !InputManager.inputs["Crouch"].IsPressed())
                {
                    currentSpeed = Mathf.Lerp(currentSpeed, runSpeed, walkInterpolationSpeed);
                    stamina -= Time.deltaTime * runTreshold;
                    currentStaminaCoolDown = staminaCoolDown;
                }
                else if (InputManager.inputs["Crouch"].IsPressed())
                {
                    currentSpeed = Mathf.Lerp(currentSpeed, walkSpeed / 2, walkInterpolationSpeed * Time.deltaTime);
                }
                else
                {
                    currentSpeed = Mathf.Lerp(currentSpeed, walkSpeed, walkInterpolationSpeed * Time.deltaTime);
                }
            }
            else
            {
                currentSpeed = 0;
            }

            if (!controller.isInUI)
            {
                if (swimming)
                {
                    Vector3 swimDirection = Camera.main.transform.TransformDirection(new Vector3(move.x, 0f, move.y) * currentSpeed);
                    Vector3 force = (swimDirection - rb.linearVelocity) * acceleration;
                    //Плаванье /Swimming
                    if (move.magnitude != 0)
                    {
                        rb.AddForce(force, ForceMode.Acceleration);
                        print(swimDirection);
                    }
                    else
                    {
                        rb.AddForce(-rb.linearVelocity, ForceMode.Acceleration);
                    }

                    //Компенсация гравитации
                    rb.AddForce(0, -Physics.gravity.y * byouacy, 0, ForceMode.Acceleration);
                }
                else
                {
                    Vector3 currentGorizontalSpeed = new(rb.linearVelocity.x, 0, rb.linearVelocity.z);
                    Vector3 force = (walkDirection * currentSpeed - currentGorizontalSpeed) * acceleration;
                    if (isGrounded)
                    {
                        //Ходьба / Walking
                        if (move.magnitude != 0)
                        {
                            rb.AddForce(force, ForceMode.VelocityChange);
                            rb.AddForce(Vector3.down * groundingForce, ForceMode.Acceleration);
                        }
                        else if (rb.linearVelocity.magnitude > 0)
                        {
                            rb.AddForce(-rb.linearVelocity * stopingForce, ForceMode.Acceleration);

                        }
                    }
                    else
                    {
                        Vector3 direction = new Vector3(walkDirection.x / Mathf.Max(0, 001f, rb.linearVelocity.x), walkDirection.y / Mathf.Max(0, 001f, rb.linearVelocity.y), walkDirection.z / Mathf.Max(0, 001f, rb.linearVelocity.z));
                        //Корректировка в воздухе / Correction in air
                        rb.AddForce(direction * flyingCorrectionSpeed, ForceMode.Acceleration);
                    }

                    //Привсед / Crouching
                    if (InputManager.inputs["Crouch"].IsPressed())
                    {
                        croucedCollider.enabled = true;
                        targetHeight = crouchedColliderScale;

                    }
                    else
                    {
                        targetHeight = 2f;
                        croucedCollider.enabled = false;
                    }
                }
            }

            if (Mathf.Abs(targetHeight - currentHeight) > 0.01f)
            {
                currentHeight = Mathf.Lerp(currentHeight, targetHeight, crouchInterpolationSpeed * Time.deltaTime);
                _collider.height = currentHeight;
            }

            if (currentStaminaCoolDown <= 0 && stamina < maxStamina)
            {
                stamina += Time.deltaTime * staminaRecoverySpeed;
            }

            if (currentStaminaCoolDown > 0)
            {
                currentStaminaCoolDown -= Time.deltaTime;
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            //Приземление / Landing
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitinfo, 1.1f) && Vector3.Angle(Vector3.up, hitinfo.normal) < slopeAngle && !InputManager.inputs["Jump"].IsPressed())
            {
                isGrounded = true;
                _collider.material.staticFriction = staticFriction;
                _collider.material.dynamicFriction = dynamicFriction;
            }
            else
            {
                isGrounded = false;
                _collider.material.staticFriction = 0;
                _collider.material.dynamicFriction = 0;
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            StartCoroutine(CheckGroundness());
        }
        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Water"))
            {
                swimming = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Water"))
            {
                swimming = false;
            }
        }

        private IEnumerator CheckGroundness()
        {
            yield return null;
            if (!Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitinfo, 1.001f) && Vector3.Angle(Vector3.up, hitinfo.normal) < slopeAngle)
            {
                _collider.material.staticFriction = 0;
                _collider.material.dynamicFriction = 0;
                isGrounded = false;
            }
            yield break;
        }
    }

}