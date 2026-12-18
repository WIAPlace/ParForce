using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;

namespace Game.AI.Perception
{
    /// <summary>
    /// Scene-level coordinator for polling perception sensors.
    /// Add one instance to the server/host scene.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class AIPerceptionManager : NetworkBehaviour
    {
        public static AIPerceptionManager Instance { get; private set; }

        [Header("Frame Budget")]
        [SerializeField, Min(1)]
        private int maxSensorTasksPerFrame = 16;

        [SerializeField, Min(0f)]
        [Tooltip("Zero disables the time budget; the task-count limit still applies.")]
        private float budgetMilliseconds = 1.5f;

        [Header("Scheduling")]
        [SerializeField]
        private bool staggerInitialExecution = true;

        [SerializeField, Min(0f)]
        private float maximumInitialOffset = 0.2f;

        private readonly PerceptionScheduler scheduler = new PerceptionScheduler();

        public int RegisteredSensorCount => scheduler.RegisteredSensorCount;
        public int LastDueSensorCount => scheduler.LastDueTaskCount;
        public int LastProcessedSensorCount => scheduler.LastProcessedTaskCount;
        public float LastSchedulerMilliseconds => scheduler.LastFrameMilliseconds;
        public long TotalSensorExecutions => scheduler.TotalProcessedTaskCount;

        private readonly Dictionary<int, AIPerceptionTarget> targets = new Dictionary<int, AIPerceptionTarget>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError(
                    $"Multiple {nameof(AIPerceptionManager)} instances found. " +
                    "Only one manager should exist per active world.",
                    this);
                enabled = false;
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            if(!IsServer)return;
            scheduler.ProcessFrame(
                Time.realtimeSinceStartupAsDouble,
                maxSensorTasksPerFrame,
                budgetMilliseconds,
                ExecuteSensor);
        }

        public bool RegisterSensor(IAIPerceptionSensor sensor)
        {
            if (sensor == null || !sensor.IsInitialized)
                return false;

            float offset = staggerInitialExecution
                ? Random.Range(0f, maximumInitialOffset)
                : 0f;

            scheduler.Register(sensor, Time.realtimeSinceStartupAsDouble, offset);
            return true;
        }

        public void UnregisterSensor(IAIPerceptionSensor sensor)
        {
            scheduler.Unregister(sensor);
        }

        private void ExecuteSensor(IAIPerceptionSensor sensor)
        {
            try
            {
                sensor.PerformDetection();
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        public override void OnNetworkDespawn()
        {
            if(!IsServer)return;
            if (Instance == this)
                Instance = null;

            scheduler.Clear();
            ClearAllTargets();
        }
    
        public void RegisterTarget(GameObject objectKey, AIPerceptionTarget newTarget)
        {
            int key = objectKey.GetInstanceID();
            if (!targets.ContainsKey(key))
            {
                targets.Add(key,newTarget);
            }
            else
            {
                targets[key]=newTarget;
            }
        }
        public void UnregisterTarget(GameObject objectKey)
        {
            int key = objectKey.GetInstanceID();
            targets.Remove(key);
        }

        private void ClearAllTargets()
        {
            targets.Clear();
        }

        public AIPerceptionTarget GetTarget(GameObject keyObject)
        {
            int key = keyObject.GetInstanceID();

            if(!targets.TryGetValue(key, out AIPerceptionTarget result))
            {
                // Only runs once per unique GameObject
                result = keyObject.GetComponentInParent<AIPerceptionTarget>();
                targets[key] = result; // Caches nulls too, avoiding repeated failed searches!
            }
            return result;
        }
    }
}
