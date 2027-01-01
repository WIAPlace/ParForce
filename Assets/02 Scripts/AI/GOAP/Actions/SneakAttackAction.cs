using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class SneakAttackAction : GoapActionBase<SneakAttackAction.Data>
{
    public class Data : IActionData
    {
        public ITarget Target { get; set; }
    }

    public override void Start(IMonoAgent agent, Data data)
    {
        // Play ambush lunge/attack animation
    }

    public override IActionRunState Perform(IMonoAgent agent, Data data, IActionContext context)
    {
        if (data.Target == null)
            return ActionRunState.Stop;

        // Example: Deal sneak attack damage once within strike distance
        float dist = Vector3.Distance(agent.Transform.position, data.Target.Position);
        if (dist <= 2f)
        {
            // Apply damage to player here
            return ActionRunState.Completed;
        }

        return ActionRunState.Continue;
    }

    public override void End(IMonoAgent agent, Data data) { }
}
