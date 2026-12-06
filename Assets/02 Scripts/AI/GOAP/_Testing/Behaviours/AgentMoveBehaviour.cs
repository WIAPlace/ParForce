using CrashKonijn.Agent.Core;
using CrashKonijn.Agent.Runtime;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent),typeof(AgentBehaviour))]
public class AgentMoveBehaviour : MonoBehaviour // will probably be changed to a network behavior
{
    private NavMeshAgent navMeshAgent;
    private AgentBehaviour agentBehaviour;
    private ITarget currentTarget;
    [SerializeField] private float minMoveDistance = 0.25f;
    private Vector3 lastPosition;
    
    private void Awake()
    {
        // Move to network spawn 
        navMeshAgent = GetComponent<NavMeshAgent>();
        agentBehaviour = GetComponent<AgentBehaviour>();
    }

    private void OnEnable()
    {
        //agentBehaviour.Events.OnTargetInRange += HandleTargetInRange;
        agentBehaviour.Events.OnTargetChanged += HandleTargetChanged;
        agentBehaviour.Events.OnTargetNotInRange += HandleTargetNotInRange;
    }

    private void OnDisable()
    {
        //agentBehaviour.Events.OnTargetInRange -= HandleTargetInRange;
        agentBehaviour.Events.OnTargetChanged -= HandleTargetChanged;
        agentBehaviour.Events.OnTargetNotInRange -= HandleTargetNotInRange;
    }

    private void HandleTargetChanged(ITarget target, bool inRange)
    {
        currentTarget = target;
        lastPosition = currentTarget.Position;
        navMeshAgent.SetDestination(target.Position);
        // change anim state to follow

    }

    private void HandleTargetNotInRange(ITarget target)
    {
        // change anim state to not follow
    }

    private void Update()
    {
        if(currentTarget == null) return;

        if(minMoveDistance <= Vector3.Distance(currentTarget.Position, lastPosition))
        {
            lastPosition = currentTarget.Position;
            navMeshAgent.SetDestination(currentTarget.Position);
        }

        // Set anim speed to velocity
    }
}
