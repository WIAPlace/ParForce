using UnityEngine;

namespace Game.AI.Perception
{
    [CreateAssetMenu(menuName = "Game/AI/Perception/Scent Profile", fileName = "ScentProfile")]
    public sealed class AIScentProfile : ScriptableObject
    {
        [Tooltip("Stable gameplay category, e.g. Player, Creature, Blood, Chemical.")]
        public string scentId = "Generic";
        [Range(0f, 1f)] public float intensity = 1f;
        [Min(0.1f)] public float detectionRadius = 18f;
        [Min(0.1f)] public float trailLifetime = 30f;
        [Min(0.02f)] public float emissionInterval = 0.5f;
        [Min(1)] public int maxTrailPoints = 64;
        [Range(0f, 2f)] public float windInfluence = 0.35f;
    }
}
