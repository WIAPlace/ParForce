using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class MoveToHideAction : GoapActionBase<MoveToHideAction.Data>
{
    public class Data : IActionData
    {
        public ITarget Target { get; set; }
        
        // [GetComponent] automatically injects the component from the agent in v3
        [GetComponent]
        public PerceptionBehaviourBase Stealth { get; set; }
    }

    public override void Start(IMonoAgent agent, Data data)
    {
        // Optional: Set movement speed to a sprint/jog toward cover
        //Debug.Log("Started Moving");
    }

    public override IActionRunState Perform(IMonoAgent agent, Data data, IActionContext context)
    {
        // Abort if no valid cover target was found
        if (data.Target == null)
            return ActionRunState.Stop;

        
        // Check if the agent has arrived at the CoverTarget
        // Match this slightly above the SetStoppingDistance(0.5f)
        float distance = Vector3.Distance(agent.Transform.position, data.Target.Position);
        if (distance <= 0.8f)
        {
            //Debug.Log("Completed Moving");
            if (data.Stealth != null)
                data.Stealth.IsHidden = true;

            return ActionRunState.Completed;
        }
        //Debug.Log("Moving");
        // Keep moving toward CoverTarget
        return ActionRunState.ContinueOrResolve;
    }

    public override void End(IMonoAgent agent, Data data) { }
}
