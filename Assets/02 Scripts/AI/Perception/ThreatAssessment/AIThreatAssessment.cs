using System;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Observer-independent threat value for this creature, based on its local surroundings.</summary>
    [DisallowMultipleComponent]
    public sealed class AIThreatAssessment : MonoBehaviour
    {
        [SerializeField] private AIThreatProfile profile;
        [SerializeField, Min(0f)] private float baseThreatOverride = -1f;
        [SerializeField] private AIThreatFaction faction;
        [SerializeField] private bool debugEnabled = true;
        [SerializeField] private bool drawAssessmentRadius = true;

        [SerializeField, HideInInspector] private float actualThreat;
        [SerializeField, HideInInspector] private float allySupport;
        [SerializeField, HideInInspector] private float enemyPressure;
        [SerializeField, HideInInspector] private int nearbyAllies;
        [SerializeField, HideInInspector] private int nearbyEnemies;
        private float runtimeBaseModifier;
        private bool registered;

        public event Action<AIThreatAssessment> ThreatChanged;
        public float BaseThreat => Mathf.Max(0f, (baseThreatOverride >= 0f ? baseThreatOverride : profile != null ? profile.BaseThreat : 10f) + runtimeBaseModifier);
        public float ActualThreat => actualThreat;
        public float AllySupport => allySupport;
        public float EnemyPressure => enemyPressure;
        public int NearbyAllies => nearbyAllies;
        public int NearbyEnemies => nearbyEnemies;
        public AIThreatFaction Faction => faction != null ? faction : GetComponent<AIThreatFaction>();
        public float AssessmentRadius => profile != null ? profile.AssessmentRadius : 12f;
        public float AllySupportWeight => profile != null ? profile.AllySupportWeight : 0.5f;
        public float EnemyPressureWeight => profile != null ? profile.EnemyPressureWeight : 0.75f;
        public float MinimumMultiplier => profile != null ? profile.MinimumMultiplier : 0.25f;
        public float MaximumMultiplier => profile != null ? profile.MaximumMultiplier : 2f;
        public bool DebugEnabled => debugEnabled;

        private void Awake()
        {
            if (faction == null) faction = GetComponent<AIThreatFaction>();
            actualThreat = BaseThreat;
        }
        private void OnEnable() => TryRegister();
        private void Start() => TryRegister();
        private void OnDisable()
        {
            if (registered && AIThreatWorldManager.Instance != null) AIThreatWorldManager.Instance.Unregister(this);
            registered = false;
        }
        private void TryRegister()
        {
            if (registered || !isActiveAndEnabled || AIThreatWorldManager.Instance == null) return;
            AIThreatWorldManager.Instance.Register(this);
            registered = true;
        }

        /// <summary>Set an explicit base value, useful when stats/equipment are recalculated.</summary>
        public void SetBaseThreat(float value)
        {
            baseThreatOverride = Mathf.Max(0f, value);
            AIThreatWorldManager.Instance?.RequestReassessment();
        }
        public void UseProfileBaseThreat()
        {
            baseThreatOverride = -1f;
            AIThreatWorldManager.Instance?.RequestReassessment();
        }
        public void SetRuntimeBaseModifier(float value)
        {
            runtimeBaseModifier = value;
            AIThreatWorldManager.Instance?.RequestReassessment();
        }

        internal void ApplyAssessment(float support, float pressure, int allies, int enemies)
        {
            allySupport = support;
            enemyPressure = pressure;
            nearbyAllies = allies;
            nearbyEnemies = enemies;
            float multiplier = Mathf.Clamp(1f + support - pressure, MinimumMultiplier, MaximumMultiplier);
            float next = BaseThreat * multiplier;
            if (Mathf.Abs(next - actualThreat) > 0.001f)
            {
                actualThreat = next;
                ThreatChanged?.Invoke(this);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!debugEnabled || !drawAssessmentRadius || (AIPerceptionDebugSettings.Instance != null && !AIPerceptionDebugSettings.Instance.DebugEnabled) || (AIThreatWorldManager.Instance != null && !AIThreatWorldManager.Instance.DebugEnabled)) return;
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.65f);
            Gizmos.DrawWireSphere(transform.position, AssessmentRadius);
        }
    }
}
