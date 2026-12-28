using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class TacticalPositionSensor : LocalTargetSensorBase
{
    private float flankDistance = 5f;
    private float flankForwardOffset = -1.5f; // Slightly behind the target's peripheral vision

    public override void Created() { }
    public override void Update() { }

    public override ITarget Sense(IActionReceiver agent, IComponentReference references, ITarget existingTarget)
    {
        var packMember = references.GetCachedComponent<PackMember>();
        if (packMember == null || packMember.Group?.CurrentTarget == null)
        {
            if (packMember != null) packMember.CurrentTacticalDestination = null;
            return null;
        }

        Transform target = packMember.Group.CurrentTarget;
        Vector3 destination;

        switch (packMember.CurrentOrder)
        {
            case PackOrder.FlankLeft:
                destination = target.position 
                            - (target.right * flankDistance) 
                            + (target.forward * flankForwardOffset);
                break;

            case PackOrder.FlankRight:
                destination = target.position 
                            + (target.right * flankDistance) 
                            + (target.forward * flankForwardOffset);
                break;

            case PackOrder.Distract:
                // Stand directly in front of the target to draw attention
                destination = target.position + (target.forward * (flankDistance * 0.8f));
                break;

            case PackOrder.CircleTarget:
                int memberIndex = packMember.Group.Members.IndexOf(packMember);
                int totalMembers = Mathf.Max(1, packMember.Group.Members.Count);

                // Evenly space wolves around 360 degrees, plus a slow orbit speed (20 deg/sec)
                float baseAngle = (360f / totalMembers) * memberIndex;
                float orbitAngle = baseAngle + (Time.time * 20f);
                float rad = orbitAngle * Mathf.Deg2Rad;

                float circleRadius = 7.5f;
                Vector3 offset = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * circleRadius;
                destination = target.position + offset;
                break;

            default:
                packMember.CurrentTacticalDestination = null;
                return null;
        }

        // Cache the exact spot so Gizmos (and NavMesh checks) can read it
        packMember.CurrentTacticalDestination = destination;
        return new PositionTarget(destination);
    }
}

