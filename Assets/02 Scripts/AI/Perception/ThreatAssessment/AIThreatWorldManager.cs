using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Scene-level spatial index and update coordinator for observer-independent threat values.</summary>
    [DefaultExecutionOrder(-80)]
    public sealed class AIThreatWorldManager : MonoBehaviour
    {
        public static AIThreatWorldManager Instance { get; private set; }
        [SerializeField, Min(0.1f)] private float spatialCellSize = 10f;
        [SerializeField, Min(0.02f)] private float assessmentInterval = 0.5f;
        [SerializeField] private bool debugEnabled = true;
        [SerializeField] private bool simulationEnabled = true;

        private readonly List<AIThreatAssessment> agents = new List<AIThreatAssessment>();
        private readonly Dictionary<Vector3Int, List<AIThreatAssessment>> cells = new Dictionary<Vector3Int, List<AIThreatAssessment>>();
        private readonly List<AIThreatAssessment> candidates = new List<AIThreatAssessment>();
        private float nextUpdate;
        private bool forceUpdate = true;
        public int RegisteredCount => agents.Count;
        public int SpatialCellCount => cells.Count;
        public bool DebugEnabled => debugEnabled;
        public bool SimulationEnabled => simulationEnabled;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Debug.LogWarning("Multiple AIThreatWorldManager instances found.", this); enabled = false; return; }
            Instance = this;
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }
        private void Update()
        {
            if (!simulationEnabled) return;
            if (!forceUpdate && Time.time < nextUpdate) return;
            RebuildSpatialIndex();
            for (int i = agents.Count - 1; i >= 0; i--)
            {
                if (agents[i] == null) { agents.RemoveAt(i); continue; }
                Assess(agents[i]);
            }
            forceUpdate = false;
            nextUpdate = Time.time + Mathf.Max(0.02f, assessmentInterval);
        }
        public void Register(AIThreatAssessment agent)
        {
            if (agent == null || agents.Contains(agent)) return;
            agents.Add(agent); forceUpdate = true;
        }
        public void Unregister(AIThreatAssessment agent)
        {
            agents.Remove(agent); forceUpdate = true;
        }
        public void RequestReassessment() => forceUpdate = true;
        /// <summary>Allows an NGO owner to enable simulation only on the authoritative instance.</summary>
        public void SetSimulationEnabled(bool value) { simulationEnabled = value; if (value) forceUpdate = true; }

        private void RebuildSpatialIndex()
        {
            cells.Clear();
            float size = Mathf.Max(0.1f, spatialCellSize);
            for (int i = 0; i < agents.Count; i++)
            {
                AIThreatAssessment agent = agents[i];
                if (agent == null || !agent.isActiveAndEnabled) continue;
                Vector3Int key = CellFor(agent.transform.position, size);
                if (!cells.TryGetValue(key, out List<AIThreatAssessment> list)) cells.Add(key, list = new List<AIThreatAssessment>(8));
                list.Add(agent);
            }
        }
        private void Assess(AIThreatAssessment subject)
        {
            float radius = subject.AssessmentRadius;
            float radiusSq = radius * radius;
            Vector3 position = subject.transform.position;
            float size = Mathf.Max(0.1f, spatialCellSize);
            Vector3Int center = CellFor(position, size);
            int range = Mathf.CeilToInt(radius / size);
            candidates.Clear();
            for (int x = -range; x <= range; x++)
            for (int y = -range; y <= range; y++)
            for (int z = -range; z <= range; z++)
            {
                if (cells.TryGetValue(center + new Vector3Int(x, y, z), out List<AIThreatAssessment> list)) candidates.AddRange(list);
            }

            float allyPower = 0f, enemyPower = 0f;
            int allies = 0, enemies = 0;
            AIThreatFaction ownFaction = subject.Faction;
            for (int i = 0; i < candidates.Count; i++)
            {
                AIThreatAssessment other = candidates[i];
                if (other == null || other == subject || !other.isActiveAndEnabled) continue;
                float distanceSq = (other.transform.position - position).sqrMagnitude;
                if (distanceSq <= 0.0001f || distanceSq > radiusSq) continue;
                AIThreatFaction otherFaction = other.Faction;
                if (ownFaction == null || otherFaction == null || ownFaction.FactionId == 0 || otherFaction.FactionId == 0) continue;
                float distanceFactor = 1f - Mathf.Sqrt(distanceSq) / Mathf.Max(0.01f, radius);
                float contribution = other.BaseThreat * distanceFactor;
                if (ownFaction.IsAllyOf(otherFaction)) { allyPower += contribution; allies++; }
                else { enemyPower += contribution; enemies++; }
            }
            // Saturation gives diminishing returns and prevents large groups from producing runaway values.
            float denominator = Mathf.Max(1f, subject.BaseThreat);
            float support = (allyPower / (denominator + allyPower)) * subject.AllySupportWeight;
            float pressure = (enemyPower / (denominator + enemyPower)) * subject.EnemyPressureWeight;
            subject.ApplyAssessment(support, pressure, allies, enemies);
        }
        private static Vector3Int CellFor(Vector3 position, float size)
        {
            return new Vector3Int(Mathf.FloorToInt(position.x / size), Mathf.FloorToInt(position.y / size), Mathf.FloorToInt(position.z / size));
        }
        [ContextMenu("Force Threat Reassessment")]
        private void ForceReassessmentFromInspector() => RequestReassessment();
    }
}
