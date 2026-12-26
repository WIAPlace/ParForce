using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Event-driven hearing receiver. It is registered by AIPerceptionController and is not polled.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AIHearingSensor : MonoBehaviour, IAIPerceptionStimulusReceiver, IPerceptionObservationSource
    {
        [SerializeField] private HearingSensorConfig configuration;
        [SerializeField] private Transform earPoint;
        [SerializeField] private bool startEnabled = true;
        [SerializeField] private bool debugEnabled = true;

        private readonly List<HearingDetectionDebugInfo> debugResults =
            new List<HearingDetectionDebugInfo>();
        private readonly RaycastHit[] obstructionHits = new RaycastHit[16];
        private AIPerceptionController owner;
        private bool initialized;
        private bool sensorEnabled;

        public event Action<PerceptionObservation> ObservationProduced;
        public HearingSensorConfig Config => configuration;
        public Transform ReceiverTransform => transform;
        public bool IsReceiverActive => initialized && sensorEnabled && isActiveAndEnabled;
        public bool IsInitialized => initialized;
        public bool IsEnabled => sensorEnabled;
        public bool DebugEnabled => debugEnabled;
        public IReadOnlyList<HearingDetectionDebugInfo> DebugResults => debugResults;
        public int StimuliReceived { get; private set; }
        public int AcceptedStimuli { get; private set; }
        public float LastStimulusTime { get; private set; }

        public void Initialize(AIPerceptionController perceptionOwner)
        {
            if (initialized) return;
            owner = perceptionOwner;
            initialized = true;
            sensorEnabled = startEnabled;

            if (configuration == null)
                Debug.LogError($"[{nameof(AIHearingSensor)}] Missing HearingSensorConfig on {name}.", this);
        }

        public void SetSensorEnabled(bool value)
        {
            sensorEnabled = value;
        }

        public void ReceiveStimulus(AIStimulus stimulus)
        {
            if (!IsReceiverActive || configuration == null || stimulus.Type != AIStimulusType.Sound)
                return;

            // Prevent a source from hearing its own sound through an attached receiver.
            if (stimulus.Source != null &&
                (stimulus.Source == transform || stimulus.Source.IsChildOf(transform)))
                return;
            
            // if hearing is supressed dont continue.
            if (owner != null && owner.SuppressionManager != null &&
                owner.SuppressionManager.IsTargetSuppressed(PerceptionType.Hearing, stimulus.Source, stimulus.SourceId))
                return;

            Vector3 origin = earPoint != null ? earPoint.position : transform.position;
            Vector3 offset = stimulus.Position - origin;
            float distance = offset.magnitude;
            if (distance > configuration.hearingRange || distance > stimulus.Radius || distance <= 0.001f)
                return;

            StimuliReceived++;
            LastStimulusTime = Time.time;

            float normalizedDistance = Mathf.Clamp01(distance / Mathf.Max(0.01f, stimulus.Radius));
            float falloff = configuration.distanceFalloff != null
                ? Mathf.Clamp01(configuration.distanceFalloff.Evaluate(normalizedDistance))
                : 1f - normalizedDistance;

            bool obstructed = IsSoundObstructed(origin, stimulus.Position, distance, stimulus.Source);
            float occlusion = obstructed ? configuration.obstructedSoundMultiplier : 1f;
            float confidence = Mathf.Clamp01(stimulus.Intensity * falloff * configuration.sensitivity * occlusion);
            bool accepted = confidence >= configuration.minimumConfidence;

            var debugInfo = new HearingDetectionDebugInfo(stimulus, distance, confidence, obstructed, accepted);
            debugResults.Add(debugInfo);
            if (debugResults.Count > 32) debugResults.RemoveAt(0);

            if (!accepted) return;

            AcceptedStimuli++;
            var observation = new PerceptionObservation(
                PerceptionType.Hearing,
                stimulus.SourceId,
                stimulus.Source,
                stimulus.Position,
                confidence,
                Time.time,
                true,
                stimulus.Faction);

            ObservationProduced?.Invoke(observation);
            DrawReceivedStimulus(origin, stimulus.Position, confidence, obstructed);
        }

        private bool IsSoundObstructed(Vector3 origin, Vector3 target, float distance, Transform source)
        {
            if (configuration.obstructionLayers.value == 0) return false;

            Vector3 direction = (target - origin) / distance;
            int count = Physics.RaycastNonAlloc(
                origin, direction, obstructionHits, distance,
                configuration.obstructionLayers, configuration.triggerInteraction);

            bool blocked = false;
            float nearest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider hit = obstructionHits[i].collider;
                if (hit == null) continue;

                Transform hitTransform = hit.transform;
                if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
                if (source != null && (hitTransform == source || hitTransform.IsChildOf(source))) continue;

                if (obstructionHits[i].distance < nearest)
                {
                    nearest = obstructionHits[i].distance;
                    blocked = true;
                }
            }

            Array.Clear(obstructionHits, 0, count);
            return blocked;
        }

        private bool IsDebugVisualizationEnabled()
        {
            return debugEnabled &&
                   (AIPerceptionDebugSettings.Instance == null ||
                    AIPerceptionDebugSettings.Instance.DebugEnabled);
        }

        private void DrawReceivedStimulus(Vector3 origin, Vector3 position, float confidence, bool obstructed)
        {
#if UNITY_EDITOR
            if (!IsDebugVisualizationEnabled() || configuration == null ||
                !configuration.drawDebug || !configuration.drawReceivedStimuli)
                return;

            Color color = obstructed ? Color.red : Color.Lerp(Color.yellow, Color.green, confidence);
            Debug.DrawLine(origin, position, color, 1.5f);
#endif
        }

        public void Shutdown()
        {
            initialized = false;
            sensorEnabled = false;
            owner = null;
            debugResults.Clear();
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!IsDebugVisualizationEnabled() || configuration == null ||
                !configuration.drawDebug || !configuration.drawHearingRange)
                return;

            Vector3 origin = earPoint != null ? earPoint.position : transform.position;
            Gizmos.color = new Color(0.2f, 0.65f, 1f, 1f);
            Gizmos.DrawWireSphere(origin, configuration.hearingRange);

            if (!Application.isPlaying) return;
            for (int i = 0; i < debugResults.Count; i++)
            {
                HearingDetectionDebugInfo info = debugResults[i];
                Gizmos.color = info.WasAccepted ? Color.cyan : info.WasObstructed ? Color.red : Color.gray;
                Gizmos.DrawLine(origin, info.Position);
                Gizmos.DrawWireSphere(info.Position, 0.16f);
            }
        }
#endif
    }
}
