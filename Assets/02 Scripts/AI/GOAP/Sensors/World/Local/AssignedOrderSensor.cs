using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;

public class AssignedOrderSensor : LocalWorldSensorBase
{
    public override void Created() { }
    public override void Update() { }

    public override SenseValue Sense(IActionReceiver agent, IComponentReference references)
    {
        // GetCachedComponent avoids repeated GetComponent<T>() allocations
        var packMember = references.GetCachedComponent<PackMember>();

        if (packMember == null)
        {
            return (int)PackOrder.None;
        }

        return (int)packMember.CurrentOrder;
    }
}