using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Scene-level event dispatcher for transient stimuli. Add one to the authoritative world.
    /// Receivers are spatially filtered before delivery.
    /// </summary>
    [DefaultExecutionOrder(-90)]
    public sealed class AIStimulusManager : MonoBehaviour
    {
        public static AIStimulusManager Instance { get; private set; }

        [SerializeField, Min(1f)] private float spatialCellSize = 12f;
        [SerializeField] private bool logEmissions;

        private readonly List<IAIPerceptionStimulusReceiver> receivers =
            new List<IAIPerceptionStimulusReceiver>();
        private readonly List<IAIPerceptionStimulusReceiver> nearby =
            new List<IAIPerceptionStimulusReceiver>();

        private StimulusSpatialGrid grid;

        public int RegisteredReceiverCount => receivers.Count;
        public int LastDispatchReceiverCount { get; private set; }
        public int TotalStimuliEmitted { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError($"Multiple {nameof(AIStimulusManager)} instances found.", this);
                enabled = false;
                return;
            }

            Instance = this;
            grid = new StimulusSpatialGrid(spatialCellSize);
        }

        public void RegisterReceiver(IAIPerceptionStimulusReceiver receiver)
        {
            if (receiver == null || receivers.Contains(receiver)) return;
            receivers.Add(receiver);
        }

        public void UnregisterReceiver(IAIPerceptionStimulusReceiver receiver)
        {
            if (receiver != null) receivers.Remove(receiver);
        }

        public int Emit(AIStimulusRequest request)
        {
            if (!isActiveAndEnabled || grid == null || request.Radius <= 0f || request.Intensity <= 0f)
                return 0;

            var stimulus = new AIStimulus(
                request.Type,
                request.Source != null ? request.Source.GetInstanceID() : request.SourceId,
                request.Source,
                request.Position,
                request.Intensity,
                request.Radius,
                Time.time);

            grid.Rebuild(receivers);
            grid.Query(stimulus.Position, stimulus.Radius, nearby);

            LastDispatchReceiverCount = 0;
            TotalStimuliEmitted++;

            float radiusSquared = stimulus.Radius * stimulus.Radius;
            for (int i = 0; i < nearby.Count; i++)
            {
                IAIPerceptionStimulusReceiver receiver = nearby[i];
                if (receiver == null || !receiver.IsReceiverActive || receiver.ReceiverTransform == null)
                    continue;

                if ((receiver.ReceiverTransform.position - stimulus.Position).sqrMagnitude > radiusSquared)
                    continue;

                receiver.ReceiveStimulus(stimulus);
                LastDispatchReceiverCount++;
            }

            if (logEmissions)
                Debug.Log($"[AI Stimulus] {stimulus.Type} emitted at {stimulus.Position}; receivers notified: {LastDispatchReceiverCount}.", this);

            return LastDispatchReceiverCount;
        }

        public int EmitSound(Transform source, Vector3 position, float intensity, float radius)
        {
            return Emit(new AIStimulusRequest(
                AIStimulusType.Sound, source, position, intensity, radius));
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            receivers.Clear();
            nearby.Clear();
        }
    }
}
