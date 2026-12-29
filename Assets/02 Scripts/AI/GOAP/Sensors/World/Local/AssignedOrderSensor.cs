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
            // Change this so that a lone pack member can choose their own orders.
            // or not, maybe it would be better not to... idk. 
            // the other option is to have the relavant actions in there twice with diffrent conditions 
            // which would work better with the planning stage stuff. so maybe
            return (int)PackOrder.None;
        }

        return (int)packMember.CurrentOrder;
    }
}