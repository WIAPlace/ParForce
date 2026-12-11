using Unity.Netcode;
using UnityEngine;

public class NetworkEntity : NetworkBehaviour
{
    [SerializeField] private NetworkThreatEntity networkThreat;

    public EntityData Data;
    public int baseHealth;
    public Team team;
    public int currentHealth => Data.Health;
    public float baseThreat;



    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            Data = new EntityData(transform,team,baseHealth,baseThreat);
            EntityRegistry.Instance.RegisterEntity(gameObject, Data);
            networkThreat.OnSpawn();
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
        {
            EntityRegistry.Instance.UnregisterEntity(gameObject);
            networkThreat.OnDespawn();
        }
    }
}
