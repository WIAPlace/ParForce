using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "AI/Pack Orders/Wolf")]
public class WolfPackOrderInterperater : PackOrderInterpreter
{
    
    private float flankDistance = 5f;
    private float flankForwardOffset = -1.5f; // Slightly behind the target's peripheral vision

    [Header("Circle Settings")]
    [SerializeField,Tooltip("Degrees per Second")]private float orbitSpeed = 20;
    [SerializeField] private float circleRadius =7.5f;

    [Header("Variance Settings")]
    public float forwardVarianceAmount = 0.5f; // How strong the speed/angle shift is
    public float radiusVarianceAmount = 2f;
    public float varianceFrequency = 0.5f; // How fast the variance changes




    public override Vector3? InterpretOrderedPosition(PackMember packMember)
    {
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
                float noise = Mathf.PerlinNoise(Time.time * varianceFrequency, packMember.personalNoise);

                int memberIndex = packMember.Group.Members.IndexOf(packMember);
                int totalMembers = Mathf.Max(1, packMember.Group.Members.Count);

                // Evenly space wolves around 360 degrees, plus a slow orbit speed (20 deg/sec)
                float baseAngle = (360f / totalMembers) * memberIndex;
                float orbitAngle = baseAngle + (Time.time * orbitSpeed) + noise*forwardVarianceAmount;
                float rad = orbitAngle * Mathf.Deg2Rad;

                Vector3 offset = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * (circleRadius + noise*radiusVarianceAmount);
                destination = target.position + offset;
                break;

            default:
                //packMember.CurrentTacticalDestination = null;
                // dont move
                return packMember.gameObject.transform.position;
        }
        return destination;
    }
}
