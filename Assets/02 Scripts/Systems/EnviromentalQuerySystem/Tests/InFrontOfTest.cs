using EQS;
using EQS.Tests;
using UnityEngine;

[CreateAssetMenu(menuName = "EQS/Tests/In Front Of Test", fileName = "Test_InFrontOfTest")]
public class InFrontOfTest : EQSTestBase
{
    [Header("Cone Settings")]
    [Range(5f, 180f)]
    [Tooltip("Half-angle of the vision/front cone in degrees (e.g., 45 = 90-degree total cone in front).")]
    [SerializeField] private float halfConeAngle = 60f;

    [Tooltip("If true, points directly in front score higher (1.0) than points near the edges of the cone.")]
    [SerializeField] private bool preferDeadCenter = true;

    [Tooltip("Ignore vertical (Y) height differences on forest hills so steep slopes don't skew the angle.")]
    [SerializeField] private bool flattenY = true;

    [SerializeField] private bool UseQuerier = true;

    public override float Evaluate(in QueryPoint point, in EQSContext context) 
    {
        Transform evaluateTransform;
        if(UseQuerier){
            if (context.Querier == null)
                return 1f;
            else evaluateTransform = context.Querier;
        }
        else{
            if(context.Target == null)
                return 1f;
            else evaluateTransform = context.Target;
        }

        Vector3 targetPos = evaluateTransform.position;
        Vector3 targetForward = evaluateTransform.forward;
        Vector3 toPoint = point.Position - targetPos;

        if (flattenY)
        {
            targetForward.y = 0f;
            toPoint.y = 0f;
        }

        if (toPoint.sqrMagnitude < 0.001f || targetForward.sqrMagnitude < 0.001f)
            return 0f;

        targetForward.Normalize();
        toPoint.Normalize();

        // Dot product: 1.0 = directly in front, 0.0 = 90° to the side, -1.0 = directly behind
        float dot = Vector3.Dot(targetForward, toPoint);
        float minDotThreshold = Mathf.Cos(halfConeAngle * Mathf.Deg2Rad);

        // Reject anything outside the front cone
        if (dot < minDotThreshold)
            return 0f;

        if (!preferDeadCenter)
            return 1f;

        // Normalize score smoothly from 0.001f at the cone edge to 1.0f dead-center in front
        float normalized = Mathf.InverseLerp(minDotThreshold, 1f, dot);
        return Mathf.Max(0.001f, normalized);
    }
}