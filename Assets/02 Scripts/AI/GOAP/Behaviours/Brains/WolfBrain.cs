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
    private PackMember member;

    public override void OnNetworkSpawn()
    {
        agentBehaviour = GetComponent<AgentBehaviour>();
        provider = GetComponent<GoapActionProvider>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        networkEntity = GetComponent<NetworkEntity>();
        memory = GetComponent<AIPerceptionMemory>();
        perceptionBehaviour = GetComponent<WolfPerceptionBehaviour>();
        member = GetComponent<PackMember>();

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
        if(timer < .1f) return;
        float intervalTime = timer;
        timer = 0;
        
        // if momory doesnt exist or is not initilized return
        if(memory==null || !memory.IsInitialized) return; 
        // if nothing is in view, or memory
        if(memory.TrackedTargetCount <= 0) return;

        if (member.IsLeader)
        {
            if(member.Group.CurrentTarget != perceptionBehaviour.CurrentTargetSourse)
            {
                member.Group.CurrentTarget = perceptionBehaviour.CurrentTargetSourse;
            }
            member.Group.TickGroup(intervalTime);
        } 

        // 1. In Combat: Give ONE goal. The GOAP planner picks the right tactical action!
        if (member.Group?.CurrentTarget != null)
        {
            member.InterpretOrders(); // get the desired destination to move to.
            provider.RequestGoal<EliminateThreatGoal>();
            return;
        }

        // 2. Out of Combat: Follow leader if in a pack, otherwise wander
        if (member.Group != null && member.Group.Members.Count > 1 && !member.IsLeader)
        {
            //provider.RequestGoal<FollowLeaderGoal>();
            return;
        }
        else
        {
            if (perceptionBehaviour.HasCurrentTarget)
            {
                provider.RequestGoal<TestKillPlayerGoal>();
                return;
            }
            provider.RequestGoal<WanderGoal>();
        }
    }

}
