using UnityEngine;

namespace Game.AI.Perception
{
    [CreateAssetMenu(menuName = "AI/Perception/Stimulus Profile", fileName = "StimulusProfile")]
    public sealed class AIStimulusProfile : ScriptableObject
    {
        public AIStimulusType type = AIStimulusType.Sound;
        [Range(0f, 1f)] public float intensity = 1f;
        [Min(0.1f)] public float radius = 20f;
    }
}
