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
    private NetworkEntity networkEntity;
    private float timer = 0;

    public override void OnNetworkSpawn()
    {
        agentBehaviour = GetComponent<AgentBehaviour>();
        provider = GetComponent<GoapActionProvider>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        networkEntity = GetComponent<NetworkEntity>();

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

    public void Update()
    {
        if(!IsServer) return;
        timer += Time.deltaTime;
        if(timer < 1f) return;
        timer = 0; // reset timer;
        
        if(networkEntity != null)
        {
            EntityData other = EntityRegistry.Instance.GetClosestEnemy(transform.position, networkEntity.team);
            float distSqr = -1; // negative one in case the other is null.
            if (other != null) distSqr = (other.Position - transform.position).sqrMagnitude;
            if(distSqr >= 0 && distSqr <= (networkEntity.detectionRadius*networkEntity.detectionRadius) && provider.CurrentPlan?.Goal is not TestKillPlayerGoal)
            {
                //Debug.Log("Goal Is Kill");
                networkEntity.CurrentTarget = other.Transform;
                provider.RequestGoal<TestKillPlayerGoal>(true);
            }
            
        }
    }

}
