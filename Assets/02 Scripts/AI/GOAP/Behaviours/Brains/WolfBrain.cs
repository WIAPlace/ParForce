using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using Game.AI.Perception;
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
    private AIPerceptionMemory memory;
    private WolfPerceptionBehaviour perceptionBehaviour;

    public override void OnNetworkSpawn()
    {
        agentBehaviour = GetComponent<AgentBehaviour>();
        provider = GetComponent<GoapActionProvider>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        networkEntity = GetComponent<NetworkEntity>();
        memory = GetComponent<AIPerceptionMemory>();
        perceptionBehaviour = GetComponent<WolfPerceptionBehaviour>();

        goap = FindFirstObjectByType<GoapBehaviour>();
        
        if (!IsServer)
        {
            agentBehaviour.enabled = false;
            provider.enabled = false;
            navMeshAgent.enabled = false;
            memory.enabled = false;
            perceptionBehaviour.enabled = false;

            return;
        }

        agentBehaviour.ActionProvider = provider;
        perceptionBehaviour.Initialize();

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
        
        // if momory doesnt exist or is not initilized return
        if(memory==null || !memory.IsInitialized) return; 

        // if nothing is in view, or memory
        if(memory.TrackedTargetCount <= 0) return; 

        // Deal with what is infront of you.
        if(memory.CurrentlyDetectedCount > 0) 
        {
            float minSqrDistance = Mathf.Infinity;
            PerceptionMemoryRecord targetRecord = null;

            // run through each record getting data on which will be most important to follow.
            foreach(PerceptionMemoryRecord record in memory.Records)
            {
                Vector3 offset = record.LastKnownPosition - transform.position;
                float sqrDistance = offset.sqrMagnitude;

                if(sqrDistance < minSqrDistance) // if target is closer than the last
                {
                    minSqrDistance = sqrDistance;
                    targetRecord = record; 
                }
            }

            if(targetRecord != null)
            {
                networkEntity.CurrentTarget = targetRecord.LastKnownPosition;
                if(provider.CurrentPlan?.Goal is not TestKillPlayerGoal)provider.RequestGoal<TestKillPlayerGoal>(true);
            }
        }
        else if(provider.CurrentPlan?.Goal is not WanderGoal) provider.RequestGoal<WanderGoal>(true);
    }

}
