using UnityEngine;

namespace Game.AI.Perception
{
    [CreateAssetMenu(fileName = "AIThreatProfile", menuName = "Game/AI/Threat Assessment/Threat Profile")]
    public sealed class AIThreatProfile : ScriptableObject
    {
        [Min(0f)] [SerializeField] private float baseThreat = 10f;
        [Min(0.1f)] [SerializeField] private float assessmentRadius = 12f;
        [Min(0f)] [SerializeField] private float allySupportWeight = 0.5f;
        [Min(0f)] [SerializeField] private float enemyPressureWeight = 0.75f;
        [Min(0f)] [SerializeField] private float minimumMultiplier = 0.25f;
        [Min(0f)] [SerializeField] private float maximumMultiplier = 2f;

        public float BaseThreat => baseThreat;
        public float AssessmentRadius => assessmentRadius;
        public float AllySupportWeight => allySupportWeight;
        public float EnemyPressureWeight => enemyPressureWeight;
        public float MinimumMultiplier => minimumMultiplier;
        public float MaximumMultiplier => Mathf.Max(minimumMultiplier, maximumMultiplier);
    }
}
