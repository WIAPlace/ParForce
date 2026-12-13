using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Small example sensor for validating registration and scheduling.
    /// Assign any AIPerceptionConfig asset, then watch the Console.
    /// Remove this component from production AI prefabs.
    /// </summary>
    public sealed class AIPerceptionDebugSensor : AIPerceptionSensorBase
    {
        [SerializeField]
        private bool logExecutions;

        protected override void OnPerformDetection()
        {
            if (logExecutions)
                Debug.Log($"Perception tick: {name} ({GetType().Name})", this);
        }
    }
}
