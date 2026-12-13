using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Optional scene-level runtime snapshot for perception workload. Disable logging for normal play.</summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionPerformanceMonitor : MonoBehaviour
    {
        [SerializeField] private bool monitoringEnabled;
        [SerializeField] private bool logSnapshots;
        [SerializeField, Min(0.25f)] private float sampleInterval = 2f;
        public int AIControllers { get; private set; }
        public int SightSensors { get; private set; }
        public int SmellSensors { get; private set; }
        public int HearingReceivers { get; private set; }
        public int ScentPoints { get; private set; }
        public int MemoryRecords { get; private set; }
        public float SchedulerMilliseconds { get; private set; }
        public float TotalLastSensorMilliseconds { get; private set; }
        public float SlowestSensorMilliseconds { get; private set; }
        public float ScentQueryMilliseconds { get; private set; }
        public int ScentCandidatesLastQuery { get; private set; }
        public int ScentSpatialCells { get; private set; }
        public int StimulusSpatialCells { get; private set; }
        public int LastStimulusCandidates { get; private set; }
        public float StimulusDispatchMilliseconds { get; private set; }
        public float StimulusIndexRefreshMilliseconds { get; private set; }
        private float nextSampleTime;

        private void Update()
        {
            if (!monitoringEnabled || Time.unscaledTime < nextSampleTime) return;
            nextSampleTime = Time.unscaledTime + Mathf.Max(0.25f, sampleInterval);
            Capture();
            if (logSnapshots) Debug.Log(FormatSnapshot(), this);
        }

        [ContextMenu("Capture Performance Snapshot")]
        public void Capture()
        {
            var controllers = FindObjectsByType<AIPerceptionController>(FindObjectsSortMode.None);
            var sights = FindObjectsByType<AISightSensor>(FindObjectsSortMode.None);
            var smells = FindObjectsByType<AISmellSensor>(FindObjectsSortMode.None);
            var memories = FindObjectsByType<AIPerceptionMemory>(FindObjectsSortMode.None);
            var pollingSensors = FindObjectsByType<AIPerceptionSensorBase>(FindObjectsSortMode.None);
            AIControllers = controllers.Length; SightSensors = sights.Length; SmellSensors = smells.Length;
            HearingReceivers = AIStimulusManager.Instance != null ? AIStimulusManager.Instance.RegisteredReceiverCount : 0;
            ScentPoints = AIPersistentScentManager.Instance != null ? AIPersistentScentManager.Instance.ActivePointCount : 0;
            MemoryRecords = 0;
            for (int i = 0; i < memories.Length; i++) MemoryRecords += memories[i].TrackedTargetCount;
            TotalLastSensorMilliseconds = 0f; SlowestSensorMilliseconds = 0f;
            for (int i = 0; i < pollingSensors.Length; i++)
            {
                float sample = pollingSensors[i].LastDetectionMilliseconds;
                TotalLastSensorMilliseconds += sample;
                if (sample > SlowestSensorMilliseconds) SlowestSensorMilliseconds = sample;
            }
            var perception = AIPerceptionManager.Instance;
            SchedulerMilliseconds = perception != null ? perception.LastSchedulerMilliseconds : 0f;
            var scent = AIPersistentScentManager.Instance;
            ScentQueryMilliseconds = scent != null ? scent.LastQueryMilliseconds : 0f;
            ScentCandidatesLastQuery = scent != null ? scent.LastQueryCandidateCount : 0;
            ScentSpatialCells = scent != null ? scent.SpatialCellCount : 0;
            var stimuli = AIStimulusManager.Instance;
            StimulusSpatialCells = stimuli != null ? stimuli.GridCellCount : 0;
            LastStimulusCandidates = stimuli != null ? stimuli.LastCandidateCount : 0;
            StimulusDispatchMilliseconds = stimuli != null ? stimuli.LastDispatchMilliseconds : 0f;
            StimulusIndexRefreshMilliseconds = stimuli != null ? stimuli.LastIndexRefreshMilliseconds : 0f;
        }

        public string FormatSnapshot()
        {
            return $"[Perception Performance] AI={AIControllers}, Sight={SightSensors}, Smell={SmellSensors}, HearingReceivers={HearingReceivers}, MemoryRecords={MemoryRecords}, ScentPoints={ScentPoints}, ScentCells={ScentSpatialCells}, ScentCandidates={ScentCandidatesLastQuery}, ScentQuery={ScentQueryMilliseconds:F3}ms, SensorsLastRun={TotalLastSensorMilliseconds:F3}ms (max {SlowestSensorMilliseconds:F3}ms), Scheduler={SchedulerMilliseconds:F3}ms, StimulusCells={StimulusSpatialCells}, LastStimulusCandidates={LastStimulusCandidates}, StimulusDispatch={StimulusDispatchMilliseconds:F3}ms (index refresh {StimulusIndexRefreshMilliseconds:F3}ms).";
        }
    }
}
