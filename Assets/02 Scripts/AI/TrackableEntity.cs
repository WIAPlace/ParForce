using Unity.Netcode;
using UnityEngine;

public class TrackableEntity : NetworkBehaviour
{
    [SerializeField] private EntityType entityType;

    public override void OnNetworkSpawn()
    {
        // Only the server runs AI logic, so only register on the server
        if (!IsServer) return;

        WorldTrackerRegistry.Instance.Register(entityType, NetworkObjectId, transform);
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;

        if (WorldTrackerRegistry.Instance != null)
        {
            WorldTrackerRegistry.Instance.Unregister(entityType, NetworkObjectId);
        }
    }
}
