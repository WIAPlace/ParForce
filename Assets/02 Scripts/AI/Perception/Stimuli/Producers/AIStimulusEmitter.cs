using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Optional reusable component for publishing configured stimuli.</summary>
    [DisallowMultipleComponent]
    public sealed class AIStimulusEmitter : MonoBehaviour
    {
        [SerializeField] private AIStimulusProfile profile;
        [SerializeField] private Transform emissionPoint;
        [SerializeField] private AIFaction faction;

        public AIStimulusProfile Profile => profile;

        public int Emit()
        {
            if (profile == null)
            {
                Debug.LogWarning($"[{nameof(AIStimulusEmitter)}] No profile assigned on {name}.", this);
                return 0;
            }

            AIStimulusManager manager = AIStimulusManager.Instance;
            if (manager == null)
            {
                Debug.LogWarning($"[{nameof(AIStimulusEmitter)}] No AIStimulusManager exists in the scene.", this);
                return 0;
            }

            Vector3 position = emissionPoint != null ? emissionPoint.position : transform.position;
            return manager.Emit(new AIStimulusRequest(
                profile.type, transform, position, profile.intensity, profile.radius, faction.FactionId));
        }

        public int EmitAt(Vector3 position, float intensity, float radius)
        {
            AIStimulusManager manager = AIStimulusManager.Instance;
            if (manager == null) return 0;

            return manager.Emit(new AIStimulusRequest(
                profile != null ? profile.type : AIStimulusType.Sound,
                transform, position, intensity, radius,faction.FactionId));
        }
    }
}
