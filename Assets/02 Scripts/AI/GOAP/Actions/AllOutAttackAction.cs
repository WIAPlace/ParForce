using System;
using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class AllOutAttackAction : GoapActionBase<AllOutAttackAction.Data, AllOutAttackAction.Props>
{
    public override void Start(IMonoAgent agent, Data data)
    {
        data.PackMember = agent.Transform.GetComponent<PackMember>();
        data.Combatant = agent.Transform.GetComponent<ICombatant>();
        
        // Start ready to swing immediately upon reaching the target
        data.AttackCooldownTimer = 0f;
        data.SwingTimer = 0f;
        data.IsSwinging = false;
        data.HasDealtDamageThisSwing = false;
    }

    public override IActionRunState Perform(IMonoAgent agent, Data data, IActionContext context)
    {
        // 1. Validate pack state and order
        if (data.PackMember == null || 
            data.PackMember.Group?.CurrentTarget == null ||
            data.PackMember.CurrentOrder != PackOrder.AllOutAttack)
        {
            return ActionRunState.Stop;
        }

        Transform target = data.PackMember.Group.CurrentTarget;

        // 2. Check if target is already dead
        EntityData entityData = EntityRegistry.Instance.GetEntityData(target.gameObject);
        if (entityData!=null && entityData.Health <= 0f)
        {
            data.PackMember.Group.CurrentTarget = null;
            return ActionRunState.Completed;
        }

        // 3. Always face the target during the frenzy
        Vector3 toTarget = target.position - agent.Transform.position;
        float distanceSqr = toTarget.sqrMagnitude;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > 0.01f)
        {
            agent.Transform.rotation = Quaternion.Slerp(
                agent.Transform.rotation,
                Quaternion.LookRotation(toTarget),
                15f * context.DeltaTime
            );
        }

        // 4. If currently mid-bite/swing, finish the animation and deal damage
        if (data.IsSwinging)
        {
            data.SwingTimer += context.DeltaTime;

            if (!data.HasDealtDamageThisSwing && data.SwingTimer >= Properties.hitImpactDelay)
            {
                data.HasDealtDamageThisSwing = true;
                data.Combatant?.PerformAttackHit(target, Properties.damageMultiplier);
            }

            if (data.SwingTimer >= Properties.swingDuration)
            {
                data.IsSwinging = false;
                data.AttackCooldownTimer = Properties.timeBetweenAttacks;
            }

            return ActionRunState.Continue;
        }

        // 5. If target dodged out of reach while between swings, return Stop so GOAP re-engages movement
        if (distanceSqr > Properties.maxAttackReach * Properties.maxAttackReach)
        {
            return ActionRunState.Stop;
        }

        // 6. Tick cooldown between frenzy bites and launch the next attack
        data.AttackCooldownTimer -= context.DeltaTime;
        if (data.AttackCooldownTimer <= 0f)
        {
            data.IsSwinging = true;
            data.SwingTimer = 0f;
            data.HasDealtDamageThisSwing = false;
            //data.Combatant?.TriggerFrenzyAttackAnimation();
        }

        return ActionRunState.Continue;
    }

    public override void Stop(IMonoAgent agent, Data data) { }
    public override void Complete(IMonoAgent agent, Data data) { }

    [Serializable]
    public class Props : IActionProperties
    {
        [Tooltip("Slightly larger than StoppingDistance so minor movement doesn't cancel swings.")]
        public float maxAttackReach = 2.4f;

        [Tooltip("Seconds into the animation when damage applies.")]
        public float hitImpactDelay = 0.25f;

        [Tooltip("Total length of one bite animation.")]
        public float swingDuration = 0.6f;

        [Tooltip("Pause between consecutive frenzy bites.")]
        public float timeBetweenAttacks = 0.45f;

        [Tooltip("Full damage multiplier during the low-health execute phase.")]
        public float damageMultiplier = 1.0f;
    }

    public class Data : IActionData
    {
        public ITarget Target { get; set; }
        public PackMember PackMember { get; set; }
        public ICombatant Combatant { get; set; }
        public float AttackCooldownTimer { get; set; }
        public float SwingTimer { get; set; }
        public bool IsSwinging { get; set; }
        public bool HasDealtDamageThisSwing { get; set; }
    }
}
