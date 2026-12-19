using Unity.Netcode;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Leaves persistent scent samples at an interval, creating a trail as the object moves.</summary>
    [DisallowMultipleComponent]
    public sealed class AIPersistentScentEmitter : NetworkBehaviour
    {
        [SerializeField] private AIScentProfile profile;
        [SerializeField] private Transform emissionPoint;
        [SerializeField] private bool emitOnStart = true;
        [SerializeField] private bool emitWhileMoving = true;
        [SerializeField, Min(0.01f)] private float minimumMovementDistance = 0.35f;
        [SerializeField, Range(0f, 2f)] private float intensityMultiplier = 1f;
        [SerializeField] private bool debugEnabled = true;

        private float nextEmissionTime;
        private Vector3 lastEmissionPosition;
        private bool hasEmitted;
        private int faction = 0;

        public AIScentProfile Profile => profile;

        public override void OnNetworkSpawn()
        {
            if(!IsServer) return;
            if(TryGetComponent<AIFaction>(out AIFaction aIFaction))
            {
                faction = aIFaction.FactionId;
            }
            else faction = 0; 
            if (emitOnStart) EmitScent();
        }

        private void Update()
        {
            if(!IsServer) return;
            if (!emitWhileMoving || profile == null || Time.time < nextEmissionTime) return;
            Vector3 position = emissionPoint != null ? emissionPoint.position : transform.position;
            if (!hasEmitted || (position - lastEmissionPosition).sqrMagnitude >= minimumMovementDistance * minimumMovementDistance)
                EmitScent();
        }

        [ContextMenu("Emit Scent Now")]
        public void EmitScent()
        {
            if (profile == null)
            {
                Debug.LogWarning($"[{nameof(AIPersistentScentEmitter)}] No scent profile assigned on '{name}'.", this);
                return;
            }

            AIPersistentScentManager manager = AIPersistentScentManager.Instance;
            if (manager == null)
            {
                Debug.LogWarning($"[{nameof(AIPersistentScentEmitter)}] No {nameof(AIPersistentScentManager)} exists in the scene.", this);
                return;
            }

            Vector3 position = emissionPoint != null ? emissionPoint.position : transform.position;
            manager.AddScentPoint(transform, profile, position, faction, intensityMultiplier);
            lastEmissionPosition = position;
            hasEmitted = true;
            nextEmissionTime = Time.time + Mathf.Max(0.02f, profile.emissionInterval);

#if UNITY_EDITOR
            if (debugEnabled && (AIPerceptionDebugSettings.Instance == null || AIPerceptionDebugSettings.Instance.DebugEnabled))
                Debug.DrawRay(position, Vector3.up * 0.4f, Color.green, 1f);
#endif
        }

        public void SetProfile(AIScentProfile newProfile) => profile = newProfile;
    }
}
