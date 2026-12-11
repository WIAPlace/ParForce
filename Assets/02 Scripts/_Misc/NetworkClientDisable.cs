using Unity.Netcode;
using UnityEngine;

public class NetworkClientDisable : NetworkBehaviour
{
    [SerializeField,Tooltip("When a Client Spawns in it will disable these Behaviours")] 
    private Behaviour[] networkDisableBehaviours;

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            // Disable all of the behaviours so that they don't go off client side
            foreach(Behaviour behaviour in networkDisableBehaviours)
            {
                behaviour.enabled = false;
            }
        }
    }
}
