using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Owns polling sensors and event-driven stimulus receivers on one AI GameObject.</summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionController : NetworkBehaviour
    {
        [SerializeField] private bool initializeOnStart = true;

        private readonly List<IAIPerceptionSensor> sensors = new List<IAIPerceptionSensor>();
        private readonly List<IAIPerceptionStimulusReceiver> stimulusReceivers =
            new List<IAIPerceptionStimulusReceiver>();
        private bool hasStarted;
        private AIPerceptionMemory memory;
        private AIPerceptionSuppressionManager suppressionManager;

        public IReadOnlyList<IAIPerceptionSensor> Sensors => sensors;
        public IReadOnlyList<IAIPerceptionStimulusReceiver> StimulusReceivers => stimulusReceivers;
        public bool IsInitialized { get; private set; }
        public AIPerceptionSuppressionManager SuppressionManager => suppressionManager;

        public override void OnNetworkSpawn()
        {
            if(!IsServer) return;
            hasStarted = true;
            if (initializeOnStart) Initialize();
        }

        private void OnEnable()
        {
            if(!IsServer) return;
            if (hasStarted && initializeOnStart) Initialize();
        }

        public void Initialize()
        {
            if (IsInitialized) return;

            AIPerceptionManager perceptionManager = AIPerceptionManager.Instance;
            if (perceptionManager == null)
            {
                Debug.LogError($"No {nameof(AIPerceptionManager)} exists. Cannot initialize '{name}'.", this);
                return;
            }

            sensors.Clear();
            stimulusReceivers.Clear();
            MonoBehaviour[] components = GetComponents<MonoBehaviour>();

            for (int i = 0; i < components.Length; i++)
            {
                MonoBehaviour component = components[i];

                if (component is IAIPerceptionSensor sensor)
                {
                    sensor.Initialize(this);
                    sensors.Add(sensor);
                    perceptionManager.RegisterSensor(sensor);
                }

                if (component is IAIPerceptionStimulusReceiver receiver)
                {
                    receiver.Initialize(this);
                    stimulusReceivers.Add(receiver);

                    AIStimulusManager stimulusManager = AIStimulusManager.Instance;
                    if (stimulusManager != null)
                        stimulusManager.RegisterReceiver(receiver);
                    else
                        Debug.LogWarning($"No {nameof(AIStimulusManager)} exists. Stimulus receiver on '{name}' is not registered.", this);
                }
            }

            suppressionManager = GetComponent<AIPerceptionSuppressionManager>();
            if (suppressionManager != null)
                suppressionManager.Initialize(this);

            memory = GetComponent<AIPerceptionMemory>();
            if (memory != null)
                memory.Initialize(this, components);

            IsInitialized = true;
        }

        public T GetSensor<T>() where T : class, IAIPerceptionSensor
        {
            for (int i = 0; i < sensors.Count; i++)
                if (sensors[i] is T match) return match;
            return null;
        }

        public T GetStimulusReceiver<T>() where T : class, IAIPerceptionStimulusReceiver
        {
            for (int i = 0; i < stimulusReceivers.Count; i++)
                if (stimulusReceivers[i] is T match) return match;
            return null;
        }

        public void Shutdown()
        {
            if (memory != null)
            {
                memory.Shutdown();
                memory = null;
            }

            if (suppressionManager != null)
                suppressionManager.Shutdown();

            AIPerceptionManager perceptionManager = AIPerceptionManager.Instance;
            AIStimulusManager stimulusManager = AIStimulusManager.Instance;

            for (int i = sensors.Count - 1; i >= 0; i--)
            {
                if (perceptionManager != null) perceptionManager.UnregisterSensor(sensors[i]);
                sensors[i]?.Shutdown();
            }

            for (int i = stimulusReceivers.Count - 1; i >= 0; i--)
            {
                if (stimulusManager != null) stimulusManager.UnregisterReceiver(stimulusReceivers[i]);
                stimulusReceivers[i]?.Shutdown();
            }

            sensors.Clear();
            stimulusReceivers.Clear();
            IsInitialized = false;
        }

        private void OnDisable()
        {
            if(!IsServer) return;
            if (IsInitialized) Shutdown();
        }

        public override void OnNetworkDespawn()
        {
            if(!IsServer) return;
            if (IsInitialized) Shutdown();
        }
    }
}
