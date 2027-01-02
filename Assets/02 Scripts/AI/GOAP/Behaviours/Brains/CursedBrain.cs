using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using CrashKonijn.Goap.Cursed;
using Game.AI.Perception;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using UnityEditor.VersionControl;

public class CursedBrain : NetworkBehaviour
{
    private AgentBehaviour agentBehaviour;
    private GoapActionProvider provider;
    private GoapBehaviour goap;
    private NavMeshAgent navMeshAgent;
    private NetworkEntity networkEntity;
    private float timer = 0;
    private AIPerceptionMemory memory;
    private CursedPerceptionBehaviour perceptionBehaviour;
    private AIPerceptionTarget perceptionTarget;

    [SerializeField] LayerMask TestObstructionMask; // for test only
    private bool wasHiddenLastFrame;
    private Transform lastTarget;
    private Vector3 targetsLastPosition;
    [SerializeField]private float movementThreshold = 0.5f; // Distance in meters
    

    public override void OnNetworkSpawn()
    {
        agentBehaviour = GetComponent<AgentBehaviour>();
        provider = GetComponent<GoapActionProvider>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        networkEntity = GetComponent<NetworkEntity>();
        memory = GetComponent<AIPerceptionMemory>();
        perceptionBehaviour = GetComponent<CursedPerceptionBehaviour>();
        perceptionTarget = GetComponent<AIPerceptionTarget>();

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
            provider.AgentType = goap.GetAgentType("Cursed");
        }

        provider.RequestGoal<WanderGoal>(true);
    }

    // Update
    public void Update()
    {
        if(!IsServer) return;
        timer += Time.deltaTime;
        if(timer < .1f) return;
        timer = 0;
        
        // if momory doesnt exist or is not initilized return
        if(memory==null || !memory.IsInitialized) return; 
        // if nothing is in view, or memory
        if(memory.TrackedTargetCount <= 0)
        {
            if(provider.CurrentPlan?.Goal is not WanderGoal)
            {
                provider.RequestGoal<WanderGoal>(resolve: true);
            }
            return;
        }

        if(provider.CurrentPlan?.Goal is not EliminateThreatGoal) provider.RequestGoal<EliminateThreatGoal>(true);

        if(provider.CurrentPlan?.Action is WaitInAmbushAction){
            // check if they are looking at us
            if(perceptionBehaviour.CurrentTargetSourse!=null)
                perceptionBehaviour.IsHidden = !perceptionTarget.observers.Contains(perceptionBehaviour.CurrentTargetSourse);

            bool isHiddenNow = this.perceptionBehaviour.IsHidden;
            if (isHiddenNow != this.wasHiddenLastFrame)
            {
                this.wasHiddenLastFrame = isHiddenNow;
                this.agentBehaviour.StopAction();
            }

            // if target moved recalculate if we need to move
            if(lastTarget == perceptionBehaviour.CurrentTargetSourse)
            {
                
                if (Vector3.Distance(perceptionBehaviour.CurrentTargetPosition, targetsLastPosition) > movementThreshold)
                {
                    this.agentBehaviour.StopAction();
                    
                    // Update the reference point
                    targetsLastPosition = perceptionBehaviour.CurrentTargetPosition;
                }
            }
            else lastTarget = perceptionBehaviour.CurrentTargetSourse;
        }
    }



}
