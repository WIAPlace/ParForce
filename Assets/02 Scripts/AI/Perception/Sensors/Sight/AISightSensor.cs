using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Physics-based sight sensor. Attach to the same GameObject as AIPerceptionController.
    /// Detection output is exposed through ObservationProduced; live diagnostic snapshots are
    /// available through DebugResults and do not form part of gameplay memory.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AISightSensor : AIPerceptionSensorBase, IPerceptionObservationSource
    {
                [SerializeField] private Transform eyePoint;
        [SerializeField] private bool debugEnabled = true;

        private Collider[] _overlapResults;
        private RaycastHit[] _losHits;
        private readonly HashSet<int> _reportedThisPass = new HashSet<int>();
        private readonly List<SightDetectionDebugInfo> _debugResults = new List<SightDetectionDebugInfo>();
        private readonly List<SightDetectionDebugInfo> _detectedResults = new List<SightDetectionDebugInfo>();

        public event Action<PerceptionObservation> ObservationProduced;

        public SightSensorConfig Config => Configuration as SightSensorConfig;
        public bool DebugEnabled => debugEnabled;
        public IReadOnlyList<SightDetectionDebugInfo> DebugResults => _debugResults;
        public IReadOnlyList<SightDetectionDebugInfo> DetectedResults => _detectedResults;
        public int DetectionPassCount { get; private set; }
        public int CandidateCountLastPass { get; private set; }
        public int DetectedCount => _detectedResults.Count;
        public float LastDetectionTime { get; private set; }
        public Vector3 EyePosition => GetEyePosition();

        protected override void OnSensorInitialize()
        {
            if (Config == null)
            {
                Debug.LogError($"[{nameof(AISightSensor)}] Missing SightSensorConfig on {name}.", this);
                _overlapResults = null;
                _losHits = null;
                return;
            }

            _overlapResults = new Collider[Mathf.Max(1, Config.maximumCandidates)];
            _losHits = new RaycastHit[32];
            _debugResults.Clear();
            _detectedResults.Clear();
        }

        protected override void OnSensorShutdown()
        {
            _debugResults.Clear();
            _detectedResults.Clear();
            _reportedThisPass.Clear();
        }

        protected override void OnPerformDetection()
        {
            if (Config == null || Owner == null || _overlapResults == null || _losHits == null)
                return;

            DetectionPassCount++;
            LastDetectionTime = Time.time;
            _debugResults.Clear();
            _detectedResults.Clear();
            _reportedThisPass.Clear();

            Vector3 origin = GetEyePosition();
            float scanRange = Mathf.Max(
                Config.primaryRange,
                Config.usePeripheralVision ? Config.peripheralRange : 0f);

            int count = Physics.OverlapSphereNonAlloc(
                origin,
                scanRange,
                _overlapResults,
                Config.targetLayers,
                Config.triggerInteraction);

            CandidateCountLastPass = count;

            for (int i = 0; i < count; i++)
            {
                Collider candidateCollider = _overlapResults[i];
                if (candidateCollider == null)
                    continue;

                AIPerceptionTarget target = AIPerceptionManager.Instance.GetTarget(candidateCollider.gameObject);
                if (target == null ||
                    target.transform == Owner.transform ||
                    !_reportedThisPass.Add(target.GetInstanceID()))
                    continue;

                EvaluateTarget(target, origin);
            }

            Array.Clear(_overlapResults, 0, count);
        }

        private Vector3 GetEyePosition()
        {
            if (eyePoint != null)
                return eyePoint.position;

            float height = Config != null ? Config.eyeHeight : 1.6f;
            return transform.position + Vector3.up * height;
        }

        private void EvaluateTarget(AIPerceptionTarget target, Vector3 origin)
        {
            Vector3 aimPosition = target.AimPoint.position;
            Vector3 toTarget = aimPosition - origin;
            float distance = toTarget.magnitude;
            if (distance <= 0.001f)
                return;

            float angle = Vector3.Angle(transform.forward, toTarget);
            bool primary = distance <= Config.primaryRange &&
                           angle <= Config.primaryFieldOfView * 0.5f;
            bool peripheral = !primary &&
                              Config.usePeripheralVision &&
                              distance <= Config.peripheralRange &&
                              angle <= Config.peripheralFieldOfView * 0.5f;

            SightDetectionZone zone = primary
                ? SightDetectionZone.Primary
                : peripheral ? SightDetectionZone.Peripheral : SightDetectionZone.OutsideFieldOfView;

            if (!primary && !peripheral)
            {
                AddDebugResult(target, aimPosition, distance, 0f, zone, false, false);
                DrawRejected(origin, aimPosition);
                return;
            }

            bool hasLineOfSight = HasLineOfSight(target, origin, aimPosition, distance);
            if (!hasLineOfSight)
            {
                AddDebugResult(target, aimPosition, distance, 0f, zone, false, false);
                DrawRejected(origin, aimPosition);
                return;
            }

            float normalizedDistance = Mathf.InverseLerp(
                Config.distanceFalloffStart,
                Mathf.Max(Config.distanceFalloffStart + 0.01f, Config.distanceFalloffEnd),
                distance);

            float falloff = Config.distanceFalloff != null
                ? Mathf.Clamp01(Config.distanceFalloff.Evaluate(normalizedDistance))
                : 1f - normalizedDistance;

            float confidence = Mathf.Clamp01(
                falloff * (primary ? 1f : Config.peripheralSensitivity));

            bool detected = confidence >= Config.minimumConfidence;
            AddDebugResult(target, aimPosition, distance, confidence, zone, true, detected);

            if (!detected)
            {
                DrawRejected(origin, aimPosition);
                return;
            }

            var observation = new PerceptionObservation
            {
                Type = PerceptionType.Sight,
                SourceId = target.GetInstanceID(),
                Source = target.transform,
                Position = aimPosition,
                Confidence = confidence,
                Timestamp = Time.time,
                IsCurrentlyDetected = true
            };

            ObservationProduced?.Invoke(observation);
            DrawAccepted(origin, aimPosition, confidence);
        }

        private bool HasLineOfSight(
            AIPerceptionTarget target,
            Vector3 origin,
            Vector3 aimPosition,
            float distance)
        {
            Vector3 direction = (aimPosition - origin) / distance;
            int hitCount = Physics.RaycastNonAlloc(
                origin,
                direction,
                _losHits,
                distance,
                Config.obstructionLayers,
                Config.triggerInteraction);

            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = _losHits[i].collider;
                if (hitCollider == null)
                    continue;

                // Ignore the target's own colliders and colliders belonging to this AI.
                AIPerceptionTarget hitTarget = hitCollider.GetComponentInParent<AIPerceptionTarget>();
                if (hitTarget == target)
                    continue;

                if (hitCollider.transform == Owner.transform ||
                    hitCollider.transform.IsChildOf(Owner.transform))
                    continue;

                Array.Clear(_losHits, 0, hitCount);
                return false;
            }

            Array.Clear(_losHits, 0, hitCount);
            return true;
        }

        private void AddDebugResult(
            AIPerceptionTarget target,
            Vector3 position,
            float distance,
            float confidence,
            SightDetectionZone zone,
            bool hasLineOfSight,
            bool detected)
        {
            var result = new SightDetectionDebugInfo(
                target, position, distance, confidence, zone, hasLineOfSight, detected);

            _debugResults.Add(result);
            if (detected)
                _detectedResults.Add(result);
        }

        private bool IsDebugVisualizationEnabled()
        {
            return debugEnabled &&
                   (AIPerceptionDebugSettings.Instance == null ||
                    AIPerceptionDebugSettings.Instance.DebugEnabled);
        }

        private void DrawAccepted(Vector3 origin, Vector3 target, float confidence)
        {
#if UNITY_EDITOR
            if (!IsDebugVisualizationEnabled() || Config == null ||
                !Config.drawDebug || !Config.drawLineOfSight)
                return;

            Debug.DrawLine(origin, target, Color.Lerp(Color.yellow, Color.green, confidence),
                Mathf.Max(0.05f, UpdateInterval));
#endif
        }

        private void DrawRejected(Vector3 origin, Vector3 target)
        {
#if UNITY_EDITOR
            if (!IsDebugVisualizationEnabled() || Config == null ||
                !Config.drawDebug || !Config.drawRejectedCandidates ||
                !Config.drawLineOfSight)
                return;

            Debug.DrawLine(origin, target, Color.red, Mathf.Max(0.05f, UpdateInterval));
#endif
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!IsDebugVisualizationEnabled() || Config == null || !Config.drawDebug)
                return;

            Vector3 origin = GetEyePosition();
            DrawFov(origin, Config.primaryRange, Config.primaryFieldOfView, Color.green);

            if (Config.usePeripheralVision && Config.drawPeripheral)
            {
                DrawFov(origin, Config.peripheralRange, Config.peripheralFieldOfView,
                    new Color(1f, 0.65f, 0.05f, 1f));
            }

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(origin, 0.08f);

            if (!Application.isPlaying)
                return;

            for (int i = 0; i < _debugResults.Count; i++)
            {
                SightDetectionDebugInfo result = _debugResults[i];
                Gizmos.color = result.IsDetected
                    ? (result.Zone == SightDetectionZone.Primary ? Color.green : Color.yellow)
                    : result.HasLineOfSight ? new Color(1f, 0.35f, 0.1f) : Color.red;

                Gizmos.DrawSphere(result.Position, result.IsDetected ? 0.18f : 0.11f);
                Gizmos.DrawLine(origin, result.Position);
            }
        }

        private void DrawFov(Vector3 origin, float range, float fov, Color color)
        {
            Gizmos.color = color;
            const int segments = 32;
            float half = fov * 0.5f;

            Vector3 previous = origin + Quaternion.Euler(0f, -half, 0f) * transform.forward * range;
            Gizmos.DrawLine(origin, previous);

            for (int i = 1; i <= segments; i++)
            {
                float angle = Mathf.Lerp(-half, half, i / (float)segments);
                Vector3 current = origin + Quaternion.Euler(0f, angle, 0f) * transform.forward * range;
                Gizmos.DrawLine(previous, current);
                previous = current;
            }

            Gizmos.DrawLine(origin, previous);
        }
#endif
    }
}
