using System;
using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class CircleTargetAction : GoapActionBase<CircleTargetAction.Data, CircleTargetAction.Props>
{
    public override void Start(IMonoAgent agent, Data data)
    {
        // Cache PackMember once when the action starts
        data.PackMember = agent.Transform.GetComponent<PackMember>();
        if (data.PackMember != null)
        {
            data.PackMember.IsInTacticalPosition = false;
        }
    }

    public override IActionRunState Perform(IMonoAgent agent, Data data, IActionContext context)
    {
        // 1. Abort immediately if the pack disbanded, target died, or Alpha gave a new order
        if (data.PackMember == null || 
            data.PackMember.Group?.CurrentTarget == null ||
            data.PackMember.CurrentOrder != PackOrder.CircleTarget)
        {
            return ActionRunState.Stop;
        }

        // 2. Mark ready once the wolf reaches the perimeter ring
        data.PackMember.IsInTacticalPosition = true;

        // 3. Smoothly rotate the wolf to face the prey while strafing/prowling along the ring
        Transform combatTarget = data.PackMember.Group.CurrentTarget;
        Vector3 directionToTarget = (combatTarget.position - agent.Transform.position);
        directionToTarget.y = 0f;

        if (directionToTarget.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
            agent.Transform.rotation = Quaternion.Slerp(
                agent.Transform.rotation, 
                targetRotation, 
                Properties.faceTargetSpeed * context.DeltaTime
            );
        }

        // 4. Return Continue so the action never prematurely completes while orbiting
        return ActionRunState.ContinueOrResolve; 
    }

    public override void Stop(IMonoAgent agent, Data data)
    {
        if (data.PackMember != null)
        {
            data.PackMember.IsInTacticalPosition = false;
        }
    }

    public override void Complete(IMonoAgent agent, Data data) { }

    [Serializable]
    public class Props : IActionProperties
    {
        public float faceTargetSpeed = 8f;
    }

    public class Data : IActionData
    {
        public ITarget Target { get; set; }
        public PackMember PackMember { get; set; }
    }
}
