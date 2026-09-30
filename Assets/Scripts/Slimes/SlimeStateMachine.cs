namespace SlimeyGarden.Slimes.Utilities
{
    using SlimeyGarden.Player;
    using SlimeyGarden.Player.Inventory;
    using System.Collections;
    using UnityEngine;

    public interface ISlimeState
    {
        void Enter(SlimeContext context) { }
        void Stay(SlimeContext context) { }
        void Exit(SlimeContext context) { }
    }

    public class SlimeGeneric : ISlimeState
    {
        public void Enter(SlimeContext context) { }
        public void Stay(SlimeContext context) { }
        public void Exit(SlimeContext context) { }
    }
    public class SlimeHungry : ISlimeState
    {
        public void Enter(SlimeContext context)
        {
        }
        public void Stay(SlimeContext context)
        {
            Slime slime = context.slime;
            if (Time.frameCount % 30 == 0)
            {

                if (slime.slidingCoroutine == null && Physics.Raycast(slime.transform.position + new Vector3(Random.Range(-10, 10), Random.Range(-3, 3), Random.Range(-10, 10)), Vector3.down, out RaycastHit hitInfo))
                {
                    slime.Goto(hitInfo.point, 0.1f);
                }
                else
                {
                    Collider[] colliders = new Collider[30];
                    int count = Physics.OverlapSphereNonAlloc(slime.transform.position, 30, colliders);
                    for (int i = 0; i < count; i++)
                    {
                        Collider collider = colliders[i];
                        if (collider.TryGetComponent(out ItemObject item))
                        {
                            if (item.item.Key.itemType == slime.diet)
                            {
                                slime.Goto(collider.transform.position, 0.2f);
                                return;
                            }
                        }
                    }
                }
            }
        }
        public void Exit(SlimeContext context) { }
    }

    public class SlimeHappy : ISlimeState
    {
        public void Enter(SlimeContext context)
        {

        }

        public void Stay(SlimeContext context)
        {
            Slime slime = context.slime;
            if (slime.jumpDelay <= 0 && slime.isGrounded)
            {
                slime.rb.AddForce(new Vector3(Random.Range(-slime.jumpForce, slime.jumpForce), Random.Range(slime.jumpForce * 0.5f, slime.jumpForce), Random.Range(-slime.jumpForce, slime.jumpForce)), ForceMode.VelocityChange);
                slime.rb.AddTorque(Random.Range(-0.2f, 0.2f), Random.Range(-2, 2), Random.Range(-0.2f, 0.2f), ForceMode.VelocityChange);
                slime.jumpDelay = Random.Range(slime.jumpMinDelay, slime.jumpMaxDelay);
            }
            else
            {
                slime.jumpDelay -= Time.deltaTime;
            }
        }

        public void Exit(SlimeContext context)
        {

        }
    }

    public class SlimeCurious : ISlimeState
    {
        Coroutine slideCoroutine;
        public void Enter(SlimeContext context) { }
        public void Stay(SlimeContext context)
        {
            Slime slime = context.slime;
            PlayerController player = context.player;
            Vector3 playerPos = new(player.transform.position.x, player.transform.position.y + 1, player.transform.position.z);
            if (slime.curiosityObject.GetComponent<PlayerController>().GetType() == player.GetType())
            {
                if (player.slimeTrust > 60)
                {
                    if (Vector3.Distance(slime.transform.position, player.transform.position) > 3)
                    {
                        slime.Goto(playerPos, 2);
                    }
                    else if (!slime.isExploring)
                    {
                        slime.LookAt(Camera.main.transform, 10);
                        slime.Invoke(nameof(slime.AddGoodObject), 10);
                        slime.isExploring = true;
                    }
                }
                else if (player.slimeTrust > 30)
                {
                    if (player.rb.linearVelocity.magnitude > 4)
                    {
                        slime.CancelInvoke(nameof(slime.AddGoodObject));
                        slime.SetScare(player.gameObject, 1);
                    }
                    if (Vector3.Distance(slime.transform.position, player.transform.position) > 5)
                    {
                        slime.Goto(playerPos, 4);
                    }
                    else if (!slime.isExploring)
                    {
                        slime.LookAt(Camera.main.transform, 10);
                        slime.Invoke(nameof(slime.AddGoodObject), 10);
                        slime.isExploring = true;
                    }

                }
                else
                {
                    slime.SetScare(player.gameObject, 2);
                }
            }
            else
            {
                if (Vector3.Distance(slime.transform.position, slime.curiosityObject.transform.position) < 2)
                {
                    slime.Goto(slime.curiosityObject.transform.position, 1);
                }
                else if (!slime.isExploring)
                {
                    slime.Invoke(nameof(slime.AddGoodObject), 10);
                    slime.isExploring = true;
                    slime.LookAt(slime.curiosityObject.transform, 10);
                }
            }
        }

        public void Exit(SlimeContext context) { }
    }

    public class SlimeSatisfied : ISlimeState
    {
        public void Enter(SlimeContext context) { }
        public void Stay(SlimeContext context)
        {
            Slime slime = context.slime;
            if (slime.randomSlideCD <= 0)
            {
                Ray ray = new(slime.transform.position + new Vector3(Random.Range(-10, 10f), Random.Range(4f, 6f), Random.Range(-10f, 10f)), Vector3.down);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    slime.Goto(hit.point, 0f);
                    slime.randomSlideCD = Random.Range(1, 5);
                }
            }
            else
            {
                slime.randomSlideCD -= Time.deltaTime;
            }
        }

        public void Exit(SlimeContext context)
        {
            context.slime.agent.ResetPath();
        }
    }

    public class SlimeScared : ISlimeState
    {
        Coroutine wait;
        public void Enter(SlimeContext context) { }
        public void Stay(SlimeContext context)
        {
            Slime slime = context.slime;
            if (!slime.animator.GetBool("IsScared"))
            {
                slime.animator.SetBool("IsScared", true);
            }
            Vector3 scareObjectDirection = (slime.transform.position - slime.scareObject.transform.position).normalized;
            switch (slime.scareLevel)
            {
                case 1:
                    if (Vector3.Distance(slime.transform.position, slime.scareObject.transform.position) < 2 && slime.attackCD <= 0)
                    {
                        slime.rb.AddForce(scareObjectDirection.x * 3, scareObjectDirection.y * 3, scareObjectDirection.z * 3, ForceMode.VelocityChange);
                        slime.attackCD = 5;
                        slime.isAttacking = true;
                    }
                    else
                    {
                        slime.attackCD -= Time.deltaTime;
                        slime.Goto(slime.transform.position + scareObjectDirection * 2, 0.1f);
                    }
                    break;
                case 2:
                    if (Vector3.Distance(slime.scareObject.transform.position, slime.transform.position) < 30)
                    {
                        if (slime.distanceToPlayer > 20 && Random.Range(0, 101) < 40)
                        {
                            slime.Goto(slime.transform.position + scareObjectDirection * 2, 0.1f);
                            if (wait == null)
                            {
                                slime.StartCoroutine(WaitUntilGoToPlayer(context));
                            }
                        }
                        else
                        {
                            slime.Goto(context.player.transform.position + scareObjectDirection, 1);
                            slime.Invoke(nameof(slime.SetCalm), 30);
                        }
                    }
                    break;
            }


        }
        public void Exit(SlimeContext context)
        {
            context.slime.agent.ResetPath();
        }

        IEnumerator WaitUntilGoToPlayer(SlimeContext context)
        {
            Slime slime = context.slime;
            while (slime.distanceToPlayer <= 2)
            {
                MonoBehaviour.print("ждём");
                yield return null;
            }
            wait = null;
            slime.animator.SetTrigger("OpenEyes");
            slime.LookAt(Camera.main.transform.position, 30);
            slime.Invoke(nameof(slime.SetCalm), 30);
        }
    }

    public class SlimeContext
    {
        public SlimeContext(Slime slime, PlayerController player)
        {
            this.slime = slime;
            this.player = player;
        }
        public Slime slime;
        public PlayerController player;
    }
}