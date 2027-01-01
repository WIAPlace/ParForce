using EQS;
using EQS.Tests;
using UnityEngine;

// Basicly Distance from querier test but relative to the target.
[CreateAssetMenu(menuName = "EQS/Tests/Exact Distance From Target", fileName = "Test_ExactDistanceFromTarget")]
public class ExactDistanceFromTargetTest : EQSTestBase
{
    #region Fields

        [SerializeField] [Tooltip("Ideal distance from Target; score falls off with difference.")]
        float idealDistance = 5f;

        [SerializeField] [Tooltip("Tolerance; within this of ideal = 1.")]
        float tolerance = 2f;

        #endregion

    public override float Evaluate(in QueryPoint point, in EQSContext context) {
            float dist = Vector3.Distance(context.TargetPosition, point.Position); 
            float diff = Mathf.Abs(dist - idealDistance);
            if (diff <= tolerance) return 1f;
            return Mathf.Clamp01(1f - (diff - tolerance) / (tolerance * 2f));
        }
}
