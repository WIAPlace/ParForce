using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Base MonoBehaviour for scheduled, polling-based sensors.
    /// Event-driven receivers should implement IAIPerceptionStimulusReceiver instead.
    /// </summary>
    public abstract class AIPerceptionSensorBase : MonoBehaviour, IAIPerceptionSensor
    {
        [SerializeField] private AIPerceptionConfig configuration;
        [SerializeField] private bool startEnabled = true;

        public AIPerceptionController Owner { get; private set; }
        public bool IsInitialized { get; private set; }
        public bool IsEnabled { get; private set; }
        public AIPerceptionConfig Configuration => configuration;
        public float LastDetectionMilliseconds { get; private set; }
        public float TotalDetectionMilliseconds { get; private set; }
        public long DetectionCount { get; private set; }

        public float UpdateInterval =>
            configuration != null ? configuration.UpdateInterval : 0.25f;

        public PerceptionPriority Priority =>
            configuration != null ? configuration.Priority : PerceptionPriority.Normal;

        public void Initialize(AIPerceptionController owner)
        {
            if (IsInitialized) return;

            Owner = owner;
            IsEnabled = startEnabled;
            IsInitialized = true;
            OnSensorInitialize();
        }

        public void PerformDetection()
        {
            if (!IsInitialized || !IsEnabled || !isActiveAndEnabled) return;
            float start = Time.realtimeSinceStartup;
            try { OnPerformDetection(); }
            finally
            {
                LastDetectionMilliseconds = (Time.realtimeSinceStartup - start) * 1000f;
                TotalDetectionMilliseconds += LastDetectionMilliseconds;
                DetectionCount++;
            }
        }

        public void SetSensorEnabled(bool enabled)
        {
            if (!IsInitialized || IsEnabled == enabled) return;
            IsEnabled = enabled;
            OnSensorEnabledChanged(enabled);
        }

        public void Shutdown()
        {
            if (!IsInitialized) return;
            OnSensorShutdown();
            IsEnabled = false;
            IsInitialized = false;
            Owner = null;
        }

        protected virtual void OnSensorInitialize() { }
        protected abstract void OnPerformDetection();
        protected virtual void OnSensorEnabledChanged(bool enabled) { }
        protected virtual void OnSensorShutdown() { }

#if UNITY_EDITOR
        protected virtual void OnValidate() { }
#endif
    }
}
