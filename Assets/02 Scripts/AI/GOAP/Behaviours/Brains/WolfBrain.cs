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
