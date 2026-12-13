using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Marker component for objects that can be detected by perception sensors.</summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionTarget : MonoBehaviour
    {
        [SerializeField] private string targetId;
        [SerializeField] private Transform aimPoint;

        public string TargetId => string.IsNullOrWhiteSpace(targetId) ? gameObject.GetInstanceID().ToString() : targetId;
        public Transform AimPoint => aimPoint != null ? aimPoint : transform;

        private void OnValidate()
        {
            if (aimPoint == null) aimPoint = transform;
        }
    }
}
