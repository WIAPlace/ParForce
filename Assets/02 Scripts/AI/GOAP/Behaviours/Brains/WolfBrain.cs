using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class WolfBrain : NetworkBehaviour
{
    private AgentBehaviour agentBehaviour;
    private GoapActionProvider provider;
    private GoapBehaviour goap;
    private NavMeshAgent navMeshAgent;
    
    [SerializeField,Tooltip("When a Client Spawns in it will disable these Behaviours")] 
        private Behaviour[] networkDisableBehaviours;

    public override void OnNetworkSpawn()
    {
        agentBehaviour = GetComponent<AgentBehaviour>();
        provider = GetComponent<GoapActionProvider>();
        navMeshAgent = GetComponent<NavMeshAgent>();

        goap = FindFirstObjectByType<GoapBehaviour>();

        if (!IsServer)
        {
            agentBehaviour.enabled = false;
            provider.enabled = false;
            navMeshAgent.enabled = false;

            // Disable all of the behaviours so that they don't go off client side
            foreach(Behaviour behaviour in networkDisableBehaviours)
            {
                behaviour.enabled = false;
            }
            return;
        }

        agentBehaviour.ActionProvider = provider;

        if(provider.AgentTypeBehaviour == null)
        {
            provider.AgentType = goap.GetAgentType("Wolf");
        }

        provider.RequestGoal<WanderGoal>(true);

    } 
}
