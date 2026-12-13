using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Shared scheduling defaults for a sensor configuration.
    /// Sensor-specific ScriptableObjects can derive from this class.
    /// </summary>
    public abstract class AIPerceptionConfig : ScriptableObject
    {
        [Header("Scheduling")]
        [SerializeField, Min(0.01f)]
        private float updateInterval = 0.25f;

        [SerializeField]
        private PerceptionPriority priority = PerceptionPriority.Normal;

        public float UpdateInterval => Mathf.Max(0.01f, updateInterval);
        public PerceptionPriority Priority => priority;
    }
}
