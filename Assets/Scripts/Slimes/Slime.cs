namespace SlimeyGarden.Slimes
{
    using SlimeyGarden.Player;
    using SlimeyGarden.Player.Inventory;
    using SlimeyGarden.Slimes.Utilities;
    using SlimeyGarden.Utilities;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.AI;
    using UnityEngine.Rendering.HighDefinition;
    using UnityEngine.UIElements;

    public enum SlimeEmotions
    {
        Generic, // Это для перехода из необычных настроений (Любопытство, грусть и т.д.)
        Happy,
        Satisfied,
        Hungry,
        Scared,
        Curious,
    }

    public enum ExploredObjectState
    {
        Good,
        Dangerous
    }

    public enum DebugScenes
    {
        Looking,
        Sliding,
        OrdinaryBehavior
    }
    public class Slime : MonoBehaviour, IDamagable
    {
        public static int thinkingDistance = 300;
        [SerializeField] float slideSpeed;
        [SerializeField] float slopeAngle;
        [SerializeField] float collisionImpulseForReact;
        [SerializeField] float deformMult = 1;
        [SerializeField] float rotationSpeed;
        public float jumpForce;
        [SerializeField] float jumpAcrossForce;
        public float jumpMinDelay;
        public float jumpMaxDelay;
        [SerializeField] float hungerSpeed;
        [SerializeField] float steerSpeed;
        [SerializeField] Transform faceTransform;
        [SerializeField] DecalProjector mouth;
        [SerializeField] float baseDamage;
        [SerializeField] float damageMult;
        public ItemType diet;
        public float health;
        public SlimeEmotions currentEmotion;
        public float saturation;
        public float distanceToPlayer;
        public PlayerController player;
        [HideInInspector] public NavMeshAgent agent;
        [HideInInspector] public Rigidbody rb;
        public Animator animator;
        private SkinnedMeshRenderer skinnedRenderer;
        public bool isGrounded;
        public bool canRotate;
        private Vector3 targetTorque;
        public float jumpDelay;
        public float randomSlideCD;
        private float lastTimeEnabled;
        public IngameTime ingameTime;
        private float eatCD;
        public GameObject scareObject;
        public int scareLevel;
        public float attackCD;
        public bool isAttacking;
        public GameObject curiosityObject;
        [SerializeField] public Dictionary<GameObject, ExploredObjectState> exploredObjects = new();
        public bool isExploring;
        private Vector3 scareObjectDirection;
        public Transform debugDestination;
        [SerializeField] float jumpFlightTime;
        public Rigidbody playerRb;
        public bool isTamed;
        public bool isSlidingAway;
        public float lookingDuration;
        private Vector3 lookingDestination;
        private Transform lookingDestinationT;
        private Dictionary<SlimeEmotions, ISlimeState> states = new();
        public bool debug;
        public DebugScenes debugScenes;
        public float lookingFaceShift;
        public Transform debugLookDestination;
        [NonSerialized] public Coroutine lookingAtCoroutine;
        [NonSerialized] public Coroutine slidingCoroutine;

        public float timePerMeter;
        public float maxJumpAcrossSpeed;
        private Vector3 startSize;

        void Awake()
        {
            startSize = transform.localScale;
            animator = GetComponent<Animator>();
            playerRb = player.GetComponent<Rigidbody>();
            rb = GetComponent<Rigidbody>();
            skinnedRenderer = GetComponent<SkinnedMeshRenderer>();

        }

        void Start()
        {
            player = VitalComponents.Get<PlayerController>();
            ingameTime = VitalComponents.Get<IngameTime>();

            states.Add(SlimeEmotions.Scared, new SlimeScared());
            states.Add(SlimeEmotions.Happy, new SlimeHappy());
            states.Add(SlimeEmotions.Hungry, new SlimeHungry());
            states.Add(SlimeEmotions.Curious, new SlimeCurious());
            states.Add(SlimeEmotions.Satisfied, new SlimeSatisfied());
            states.Add(SlimeEmotions.Generic, new SlimeGeneric());
        }
        private void LateUpdate()
        {
            agent.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        }

        void Update()
        {
            if (Time.frameCount % 30 == 0)
            {
                distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            }

            if (distanceToPlayer < thinkingDistance && Time.frameCount % 30 == 0)
            {
                Think();
            }
            else if (distanceToPlayer < thinkingDistance / 2)
            {
                Think();
            }
        }
        void FixedUpdate()
        {
            saturation -= Time.deltaTime * hungerSpeed;
        }

        public void SetMouthMat(Material mat)
        {
            mouth.material = mat;
        }

        private void OnDisable()
        {
            lastTimeEnabled = ingameTime.time;
        }

        private void OnEnable()
        {
            saturation = Mathf.Clamp(saturation - ((ingameTime.time - lastTimeEnabled) * (hungerSpeed * Time.deltaTime)), 0, 100);
        }

        void Think()
        {
            if (!debug)
            {
                states[currentEmotion].Stay(new SlimeContext(this, player));
                CheckStatesCondition();

                saturation -= hungerSpeed * Time.deltaTime;
            }
            else
            {
                switch (debugScenes)
                {
                    case DebugScenes.OrdinaryBehavior:
                        states[currentEmotion].Stay(new SlimeContext(this, player));
                        CheckStatesCondition();

                        saturation -= hungerSpeed * Time.deltaTime;
                        break;
                    case DebugScenes.Sliding:
                        Goto(debugDestination, 1);
                        break;
                    case DebugScenes.Looking:
                        if (lookingAtCoroutine == null)
                        {
                            LookAt(debugDestination, 10);
                        }
                        break;
                }
            }

            CheckOffMeshLink();
            Deform();
            RotationSabilizing();
        }

        void CheckStatesCondition()
        {
            if (currentEmotion == SlimeEmotions.Scared)
            {
                return;
            }
            else if (currentEmotion == SlimeEmotions.Curious && saturation > 40)
            {
                return;
            }

            if (saturation > 70)
            {
                SetEmotion(SlimeEmotions.Happy);
            }
            else if (saturation > 40)
            {
                SetEmotion(SlimeEmotions.Satisfied);
            }
            else
            {
                SetEmotion(SlimeEmotions.Hungry);
            }
        }

        void SetEmotion(SlimeEmotions emotion)
        {
            if (emotion == currentEmotion)
            {
                return;
            }

            states[currentEmotion].Exit(new SlimeContext(this, player));
            currentEmotion = emotion;
            states[currentEmotion].Enter(new SlimeContext(this, player));
        }

        public void SetCalm()
        {
            animator.SetBool("IsScared", false);
            SetEmotion(SlimeEmotions.Generic);
        }

        public void LookAt(Vector3 destination, float duration)
        {
            lookingDestination = destination;
            lookingDuration = duration;
            lookingAtCoroutine = StartCoroutine(LookingAt());
        }
        public void LookAt(Transform destination, float duration)
        {
            lookingDestinationT = destination;
            lookingDuration = duration;
            lookingAtCoroutine = StartCoroutine(LookingAt());
        }

        IEnumerator LookingAt()
        {
            while (lookingDuration > 0)
            {
                if (agent.velocity.magnitude <= 0.01f && slidingCoroutine == null)
                {
                    Vector3 angularVelocity = Vector3.Lerp(rb.angularVelocity, targetTorque, 50 * Time.deltaTime);
                    if (lookingDestinationT != null)
                    {
                        Vector3 targetDir = lookingDestinationT.position - transform.position;
                        Vector3 targetDirNormalized = targetDir.normalized;
                        Quaternion look = Quaternion.LookRotation(new(targetDirNormalized.x, targetDirNormalized.y + Mathf.Clamp(targetDir.magnitude * 0.1f, 0, 0.5f) + lookingFaceShift, targetDirNormalized.z));
                        Vector3 currentForward = rb.rotation * Vector3.forward;
                        Vector3 forwardAxis = Vector3.Cross(currentForward, targetDirNormalized).normalized;
                        Quaternion lookX = Quaternion.Euler(Mathf.Clamp(Mathf.DeltaAngle(0, look.eulerAngles.x), -30, 13), 0, 0);
                        float angle = Vector3.Angle(currentForward, targetDirNormalized);

                        if (angle > 3)
                        {
                            float angularSpeed = angle * steerSpeed * Time.deltaTime;
                            rb.angularVelocity = new Vector3(angularVelocity.x * rotationSpeed, Mathf.Lerp(rb.angularVelocity.y, forwardAxis.y * angularSpeed, 50 * Time.deltaTime), angularVelocity.z * rotationSpeed);
                        }
                        lookingDuration -= Time.deltaTime;
                        faceTransform.localRotation = Quaternion.Lerp(faceTransform.localRotation, lookX, 10 * Time.deltaTime);
                    }
                    else
                    {
                        Vector3 targetDir = lookingDestination - transform.position;
                        Vector3 targetDirNormalized = targetDir.normalized;
                        Quaternion look = Quaternion.LookRotation(new(targetDirNormalized.x, targetDirNormalized.y + Mathf.Clamp(targetDir.magnitude * 0.1f, 0, 0.5f) + lookingFaceShift, targetDirNormalized.z));
                        Vector3 currentForward = rb.rotation * Vector3.forward;
                        Vector3 forwardAxis = Vector3.Cross(currentForward, targetDirNormalized).normalized;
                        Quaternion lookX = Quaternion.Euler(Mathf.Clamp(Mathf.DeltaAngle(0, look.eulerAngles.x), -30, 13), 0, 0);
                        float angle = Vector3.Angle(currentForward, targetDirNormalized);

                        if (angle > 3)
                        {
                            float angularSpeed = angle * steerSpeed * Time.deltaTime;
                            rb.angularVelocity = new Vector3(angularVelocity.x * rotationSpeed, Mathf.Lerp(rb.angularVelocity.y, forwardAxis.y * angularSpeed, 50 * Time.deltaTime), angularVelocity.z * rotationSpeed);
                        }
                        lookingDuration -= Time.deltaTime;
                        faceTransform.localRotation = Quaternion.Lerp(faceTransform.localRotation, lookX, 10 * Time.deltaTime);
                    }
                }
                else
                {
                    faceTransform.localRotation = Quaternion.Lerp(faceTransform.localRotation, Quaternion.identity, 10 * Time.deltaTime);
                }
                yield return new WaitForFixedUpdate();
            }
            while (Vector3.Angle(transform.forward, faceTransform.forward) > 2)
            {
                faceTransform.localRotation = Quaternion.Lerp(faceTransform.localRotation, Quaternion.identity, 10 * Time.deltaTime);
            }
            lookingDestinationT = null;
            lookingAtCoroutine = null;
            yield break;
        }

        public void Tame()
        {
            isTamed = true;
        }

        public void AddGoodObject() { AddExploredObject(curiosityObject, ExploredObjectState.Good); curiosityObject = null; CancelInvoke(nameof(AddGoodObject)); SetCalm(); }
        public void AddBadObject() { AddExploredObject(curiosityObject, ExploredObjectState.Dangerous); curiosityObject = null; CancelInvoke(nameof(AddBadObject)); SetCalm(); }

        private void AddExploredObject(GameObject obj, ExploredObjectState level)
        {
            exploredObjects.Add(obj, level);
        }
        private void CheckOffMeshLink()
        {
            if (agent.isOnOffMeshLink && isGrounded)
            {
                Vector3 endPos;
                Vector3 startPos;
                if ((agent.currentOffMeshLinkData.endPos - transform.position).magnitude > (agent.currentOffMeshLinkData.startPos - transform.position).magnitude)
                {
                    endPos = agent.currentOffMeshLinkData.endPos;
                    startPos = agent.currentOffMeshLinkData.startPos;
                }
                else
                {
                    endPos = agent.currentOffMeshLinkData.startPos;
                    startPos = agent.currentOffMeshLinkData.endPos;
                }

                Vector3 d = endPos - startPos;
                float d_xy = new Vector3(d.x, 0, d.z).magnitude;
                float h = d.y;

                if (d_xy < 0.1f) return;

                float g = Physics.gravity.magnitude;
                float desiredTime = 0.4f + (timePerMeter * d_xy);
                float maxJumpTime = 2.5f;
                if (desiredTime > maxJumpTime) desiredTime = maxJumpTime;
                float verticalVelocity = (h + 0.5f * g * desiredTime * desiredTime) / desiredTime;
                float horizontalSpeed = d_xy / desiredTime;
                Vector3 directionXZ = new Vector3(d.x, 0, d.z).normalized;
                Vector3 finalVelocity = directionXZ * horizontalSpeed;
                finalVelocity.y = verticalVelocity;

                rb.linearVelocity = finalVelocity * jumpAcrossForce;
                skinnedRenderer.SetBlendShapeWeight(5, 150);
            }
        }

        public void SetScare(GameObject _object, int level)
        {
            scareObject = _object;
            curiosityObject = null;
            isExploring = false;
            scareLevel = level;
            SetEmotion(SlimeEmotions.Scared);
        }

        public void SetCuriosity(GameObject _object)
        {
            curiosityObject = _object;
            SetEmotion(SlimeEmotions.Curious);
        }

        void Deform()
        {
            transform.localScale = new(transform.localScale.x, startSize.y + Mathf.Clamp(rb.linearVelocity.y / 10, 0, 2), transform.localScale.z);
            if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit))
            {
                skinnedRenderer.SetBlendShapeWeight(0, Mathf.Clamp(1 - hit.distance, 0, 1) * 100);
            }
            Vector3 globalDirection = transform.InverseTransformDirection(-rb.linearVelocity);
            if (isGrounded)
            {
                skinnedRenderer.SetBlendShapeWeight(1, Mathf.Clamp(globalDirection.z * deformMult, -100, 5 * Time.deltaTime));
                skinnedRenderer.SetBlendShapeWeight(3, Mathf.Clamp(globalDirection.x * deformMult, -100, 5 * Time.deltaTime));
            }
            else
            {
                skinnedRenderer.SetBlendShapeWeight(1, Mathf.Lerp(skinnedRenderer.GetBlendShapeWeight(1), 0, 5 * Time.deltaTime));
                skinnedRenderer.SetBlendShapeWeight(3, Mathf.Lerp(skinnedRenderer.GetBlendShapeWeight(3), 0, 5 * Time.deltaTime));
            }
            skinnedRenderer.SetBlendShapeWeight(5, Mathf.Lerp(skinnedRenderer.GetBlendShapeWeight(5), 0, 3 * Time.deltaTime));
        }

        public Coroutine Goto(Vector3 destination, float stoppingDistance)
        {
            slidingCoroutine ??= StartCoroutine(Slide(destination, stoppingDistance));
            return slidingCoroutine;
        }

        public Coroutine Goto(Transform destination, float stoppingDistance)
        {

            slidingCoroutine ??= StartCoroutine(Slide(destination, stoppingDistance));
            return slidingCoroutine;
        }

        IEnumerator Slide(Vector3 destination, float stoppingDistance)
        {
            agent.SetDestination(destination);
            if (agent.pathPending)
            {
                yield return null;
            }
            while (agent.remainingDistance >= stoppingDistance)
            {
                if (isGrounded && !agent.isOnOffMeshLink)
                {
                    rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, new Vector3(agent.desiredVelocity.x, rb.linearVelocity.y, agent.desiredVelocity.z), 6 * Time.deltaTime);
                }
                yield return null;
            }

            agent.ResetPath();
            slidingCoroutine = null;
            yield break;
        }

        IEnumerator Slide(Transform destination, float stoppingDistance)
        {
            agent.SetDestination(destination.position);
            while (agent.pathPending)
            {
                yield return null;
            }
            while (agent.remainingDistance >= stoppingDistance)
            {
                if (isGrounded && !agent.isOnOffMeshLink)
                {
                    rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, new Vector3(agent.desiredVelocity.x, rb.linearVelocity.y, agent.desiredVelocity.z), 6 * Time.deltaTime);
                }
                if (Time.frameCount % 10 == 0)
                {
                    agent.SetDestination(destination.position);
                    while (agent.pathPending)
                    {
                        yield return null;
                    }
                }
                yield return null;
            }

            agent.ResetPath();
            slidingCoroutine = null;
            yield break;
        }

        void RotationSabilizing()
        {
            if (canRotate)
            {
                float remainingAngle = Vector3.Angle(Vector3.up, transform.up) / 10;
                Vector3 axis = Vector3.Cross(Vector3.down, transform.up);
                targetTorque = remainingAngle * rotationSpeed * axis;
                if (canRotate)
                {
                    Vector3 angularVelocity = Vector3.Lerp(rb.angularVelocity, targetTorque, 50 * Time.deltaTime);


                    if (agent.desiredVelocity.magnitude != 0)
                    {
                        Vector3 targetDir = agent.velocity.normalized;

                        Vector3 currentForward = rb.rotation * Vector3.forward;
                        Vector3 forwardAxis = Vector3.Cross(currentForward, targetDir).normalized;

                        if (axis.magnitude > 0.001f)
                        {
                            float angle = Vector3.Angle(currentForward, targetDir);
                            float angularSpeed = angle * steerSpeed * Time.deltaTime;
                            rb.angularVelocity = new Vector3(angularVelocity.x * rotationSpeed, Mathf.Lerp(rb.angularVelocity.y, forwardAxis.y * angularSpeed, 50 * Time.deltaTime), angularVelocity.z * rotationSpeed);
                        }

                    }
                    else if (remainingAngle >= 0.1f)
                    {
                        rb.angularVelocity = Vector3.Slerp(rb.angularVelocity, new Vector3(angularVelocity.x * rotationSpeed, 0, angularVelocity.z * rotationSpeed), 30 * Time.deltaTime);
                    }
                }
            }
        }

        public void Blink()
        {
            animator.SetTrigger("Blink");
        }

        private void OnCollisionEnter(Collision collision)
        {

            if (collision.relativeVelocity.magnitude > collisionImpulseForReact)
            {
                animator.SetTrigger("FastBlink");
            }
            animator.SetFloat("Impulse", collision.relativeVelocity.y / 3);

            bool isPlaying = false;
            foreach (AnimatorClipInfo clipinfo in animator.GetCurrentAnimatorClipInfo(0))
            {
                if (clipinfo.clip.name == "ImpulseLanding")
                {
                    isPlaying = true;
                    break;
                }
            }

            if (!isPlaying)
            {
                animator.SetTrigger("ImpulseLanding");
            }

            if (isAttacking && collision.collider.TryGetComponent(out IDamagable attackable))
            {
                attackable.OnDamage(10, gameObject);
            }
            Vector3 agentDestination = agent.destination;
            bool isSliding = agent.remainingDistance > 0;
            agent.Warp(transform.position);
            if (isSliding)
            {
                agent.SetDestination(agentDestination);
            }

            if (isAttacking && collision.collider.TryGetComponent(out IDamagable damagable))
            {
                damagable.OnDamage(baseDamage * damageMult, gameObject);
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            Ray ray = new(transform.position, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, 1) && Vector3.Angle(hit.normal, Vector3.up) < slopeAngle)
            {
                isGrounded = true;
            }

            canRotate = true;

            if (collision.collider.TryGetComponent(out ItemObject item) && item.item.Key.itemType == diet && saturation < 100 && eatCD <= 0)
            {
                saturation = Mathf.Clamp(item.item.Key.foodSaturation + saturation, 0, 100);
                if (item.item.Value <= 1)
                {
                    Destroy(item.gameObject);
                }
                else
                {
                    item.AddItem(-1);
                }
                eatCD = 3;
            }
            isAttacking = false;
        }

        private void OnCollisionExit(Collision collision)
        {
            isGrounded = false;
            canRotate = false;
        }

        public void OnDamage(float count, GameObject agressor)
        {
            health = Mathf.Clamp(health - count, 0, 100);
            if (agressor != null && !agressor.TryGetComponent(out PlayerController _))
            {
                exploredObjects.Add(agressor, ExploredObjectState.Dangerous);
                SetScare(agressor, 2);
            }
            else if (agressor != null)
            {
                player.slimeTrust = Mathf.Clamp(player.slimeTrust - 10, 0, 100);
                SetScare(agressor, 2);
            }
            curiosityObject = null;
        }
    }
}