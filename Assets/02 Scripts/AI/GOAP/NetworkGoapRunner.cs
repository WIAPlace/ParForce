using Unity.Netcode;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class NetworkGoapRunner : NetworkBehaviour
{
    [SerializeField] private GoapBehaviour goapBehaviour;
    [SerializeField] private MonoBehaviour goapController; // ReactiveController or ProactiveController

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            goapController.enabled = false;
            goapBehaviour.enabled = false;
        }
    }
}
