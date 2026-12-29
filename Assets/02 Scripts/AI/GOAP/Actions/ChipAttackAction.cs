using System;
using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class ChipAttackAction : GoapActionBase<ChipAttackAction.Data, ChipAttackAction.Props>
{
    public override void Start(IMonoAgent agent, Data data)
    {
        data.PackMember = agent.Transform.GetComponent<PackMember>();
        data.Combatant = agent.Transform.GetComponent<ICombatant>();
        data.Timer = 0f;
        data.HasDealtDamage = false;

        // Trigger the lunge/bite animation immediately upon entering attack range
        data.Combatant?.TriggerChipAttackAnimation();
    }

    public override IActionRunState Perform(IMonoAgent agent, Data data, IActionContext context)
    {
        // 1. Abort if target vanished or Alpha overrode the order (e.g., pack got spooked)
        if (data.PackMember == null || 
            data.PackMember.Group?.CurrentTarget == null ||
            data.PackMember.CurrentOrder != PackOrder.ChipAttack)
        {
            return ActionRunState.Stop;
        }

        Transform target = data.PackMember.Group.CurrentTarget;

        // 2. Keep the wolf facing the target during the lunge
        Vector3 lookDir = target.position - agent.Transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
        {
            agent.Transform.rotation = Quaternion.Slerp(
                agent.Transform.rotation,
                Quaternion.LookRotation(lookDir),
                15f * context.DeltaTime
            );
        }

        data.Timer += context.DeltaTime;

        // 3. Apply the single chip-damage hit at the animation's impact moment
        if (!data.HasDealtDamage && data.Timer >= Properties.hitImpactDelay)
        {
            data.HasDealtDamage = true;
            data.Combatant?.PerformAttackHit(target, Properties.damageMultiplier);
        }

        // 4. Finish recovery frames, switch back to CircleTarget to retreat, and complete!
        if (data.Timer >= Properties.totalAttackDuration)
        {
            data.PackMember.CurrentOrder = PackOrder.CircleTarget;
            return ActionRunState.Completed;
        }

        return ActionRunState.Continue;
    }

    public override void Stop(IMonoAgent agent, Data data) { }
    public override void Complete(IMonoAgent agent, Data data) { }

    [Serializable]
    public class Props : IActionProperties
    {
        [Tooltip("Seconds into the animation when the bite actually connects.")]
        public float hitImpactDelay = 0.25f;

        [Tooltip("Total duration of the lunge + brief recovery before retreating.")]
        public float totalAttackDuration = 0.65f;

        [Tooltip("Multiplier applied to base damage (e.g., 0.75 for a quick nip).")]
        public float damageMultiplier = 0.75f;
    }

    public class Data : IActionData
    {
        public ITarget Target { get; set; }
        public PackMember PackMember { get; set; }
        public ICombatant Combatant { get; set; }
        public float Timer { get; set; }
        public bool HasDealtDamage { get; set; }
    }
}
