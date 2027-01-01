using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;

public class WaitInAmbushAction : GoapActionBase<WaitInAmbushAction.Data>
{
    public class Data : IActionData
    {
        public ITarget Target { get; set; }
    }

    public override void Start(IMonoAgent agent, Data data)
    {
        // Trigger crouch/stealth animation here
    }

    public override IActionRunState Perform(IMonoAgent agent, Data data, IActionContext context)
    {
        // Stay in stealth indefinitely; the planner will interrupt this action
        // automatically once PlayerAmbushRangeSensor flips to 1.
        return ActionRunState.Continue;
    }

    public override void End(IMonoAgent agent, Data data) { }
}
