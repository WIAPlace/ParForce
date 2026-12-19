using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Event dispatcher with an incrementally maintained receiver spatial index.</summary>
    [DefaultExecutionOrder(-90)]
    public sealed class AIStimulusManager : MonoBehaviour
    {
        public static AIStimulusManager Instance { get; private set; }
        [SerializeField, Min(1f)] private float spatialCellSize = 12f;
        [SerializeField] private bool logEmissions;
        private readonly List<IAIPerceptionStimulusReceiver> receivers = new List<IAIPerceptionStimulusReceiver>();
        private readonly List<IAIPerceptionStimulusReceiver> nearby = new List<IAIPerceptionStimulusReceiver>(32);
        private readonly List<IAIPerceptionStimulusReceiver> stale = new List<IAIPerceptionStimulusReceiver>(8);
        private StimulusSpatialGrid grid;
        private int lastIndexRefreshFrame = -1;
        public int RegisteredReceiverCount => receivers.Count;
        public int LastDispatchReceiverCount { get; private set; }
        public int LastCandidateCount { get; private set; }
        public int TotalStimuliEmitted { get; private set; }
        public int TotalReceiverCandidates { get; private set; }
        public int GridCellCount => grid != null ? grid.CellCount : 0;
        public float LastDispatchMilliseconds { get; private set; }
        public float LastIndexRefreshMilliseconds { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Debug.LogError($"Multiple {nameof(AIStimulusManager)} instances found.", this); enabled = false; return; }
            Instance = this; grid = new StimulusSpatialGrid(spatialCellSize);
        }

        public void RegisterReceiver(IAIPerceptionStimulusReceiver receiver)
        {
            if (!IsAlive(receiver) || receivers.Contains(receiver)) return;
            receivers.Add(receiver); grid?.Register(receiver);
        }
        public void UnregisterReceiver(IAIPerceptionStimulusReceiver receiver)
        {
            if (receiver == null) return;
            grid?.Unregister(receiver); receivers.Remove(receiver);
        }

        private void RefreshReceiverIndexForCurrentFrame()
        {
            if (lastIndexRefreshFrame == Time.frameCount) return;
            lastIndexRefreshFrame = Time.frameCount;
            float refreshStart = Time.realtimeSinceStartup;
            stale.Clear();
            for (int i = 0; i < receivers.Count; i++)
            {
                var receiver = receivers[i];
                if (!IsAlive(receiver) || receiver.ReceiverTransform == null) { stale.Add(receiver); continue; }
                grid.UpdateReceiver(receiver);
            }
            for (int i = 0; i < stale.Count; i++)
            {
                if (stale[i] != null) grid.Unregister(stale[i]);
                receivers.Remove(stale[i]);
            }
            LastIndexRefreshMilliseconds = (Time.realtimeSinceStartup - refreshStart) * 1000f;
        }

        public int Emit(AIStimulusRequest request)
        {
            if (!isActiveAndEnabled || grid == null || request.Radius <= 0f || request.Intensity <= 0f) return 0;
            float dispatchStart = Time.realtimeSinceStartup;
            RefreshReceiverIndexForCurrentFrame();
            var stimulus = new AIStimulus(request.Type, request.Source != null ? request.Source.GetInstanceID() : request.SourceId, request.Source, request.Position, request.Intensity, request.Radius, Time.time, request.Faction);
            grid.Query(stimulus.Position, stimulus.Radius, nearby);
            LastCandidateCount = nearby.Count; TotalReceiverCandidates += nearby.Count; LastDispatchReceiverCount = 0; TotalStimuliEmitted++;
            float radiusSquared = stimulus.Radius * stimulus.Radius;
            for (int i = 0; i < nearby.Count; i++)
            {
                var receiver = nearby[i];
                if (!IsAlive(receiver) || !receiver.IsReceiverActive || receiver.ReceiverTransform == null) continue;
                if ((receiver.ReceiverTransform.position - stimulus.Position).sqrMagnitude > radiusSquared) continue;
                receiver.ReceiveStimulus(stimulus); LastDispatchReceiverCount++;
            }
            LastDispatchMilliseconds = (Time.realtimeSinceStartup - dispatchStart) * 1000f;
            if (logEmissions) Debug.Log($"[AI Stimulus] {stimulus.Type} at {stimulus.Position}; candidates {LastCandidateCount}; notified {LastDispatchReceiverCount}; {LastDispatchMilliseconds:F3}ms.", this);
            return LastDispatchReceiverCount;
        }
        public int EmitSound(Transform source, Vector3 position, float intensity, float radius, int faction) => Emit(new AIStimulusRequest(AIStimulusType.Sound, source, position, intensity, radius, faction));
        private static bool IsAlive(IAIPerceptionStimulusReceiver receiver)
        {
            if (ReferenceEquals(receiver, null)) return false;
            return !(receiver is UnityEngine.Object unityObject) || unityObject != null;
        }
        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            for (int i = 0; i < receivers.Count; i++) grid?.Unregister(receivers[i]);
            receivers.Clear(); nearby.Clear(); stale.Clear();
        }
    }
}
