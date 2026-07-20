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
    [SerializeField] float crouchedSpeed;
    [SerializeField] float runTreshold;
    [SerializeField] float staminaRecoverySpeed;
    [SerializeField] float staminaCoolDown;
    [SerializeField] float flyingCorrectionSpeed;
    [SerializeField] Collider croucedCollider;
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
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
        camTransform = GetComponentInChildren<Camera>().transform;
        _collider = GetComponent<CapsuleCollider>();
        staticFriction = _collider.material.staticFriction;
        dynamicFriction = _collider.material.dynamicFriction;
        croucedCollider.enabled = false;
    }

    private void Update()
    {
        //Напрваление движения / Movement Direction
        move = InputManager.inputs["Move"].ReadValue<Vector2>();
        walkDirection = Vector3.Lerp(walkDirection, transform.TransformDirection(new Vector3(move.x, 0, move.y)), walkInterpolationSpeed * Time.deltaTime);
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

        if (!controller.isInUI)
        {
            if (isGrounded)
            {

                _collider.material.staticFriction = staticFriction;
                _collider.material.dynamicFriction = dynamicFriction;
                //Ходьба / Walking
                if (InputManager.inputs["Crouch"].IsPressed())
                {
                    rb.linearVelocity = new Vector3(walkDirection.x * crouchedSpeed, rb.linearVelocity.y, walkDirection.z * crouchedSpeed);
                }
                else
                {
                    rb.linearVelocity = new Vector3(walkDirection.x * currentSpeed, rb.linearVelocity.y, walkDirection.z * currentSpeed);
                }
            }
            else
            {
                rb.AddForce(walkDirection * flyingCorrectionSpeed, ForceMode.Acceleration);
                _collider.material.staticFriction = 0;
                _collider.material.dynamicFriction = 0;
            }
            // Бег / Sprint
            if (InputManager.inputs["Sprint"].IsPressed() && stamina > 0 && move.magnitude > 0.1f && !InputManager.inputs["Crouch"].IsPressed())
            {
                currentSpeed = runSpeed;
                stamina -= Time.deltaTime * runTreshold;
                currentStaminaCoolDown = staminaCoolDown;
            }
            else
            {
                currentSpeed = walkSpeed;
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

        if(Mathf.Abs(targetHeight - currentHeight) > 0.01f)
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
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitinfo, 1.3f) && Vector3.Angle(Vector3.up, hitinfo.normal) < slopeAngle)
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
