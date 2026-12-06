using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using UnityEngine;

public class WolfBrain : MonoBehaviour
{
    private AgentBehaviour agentBehaviour;
    private GoapActionProvider provider;
    private GoapBehaviour goap;

    void Awake()
    {
        agentBehaviour = GetComponent<AgentBehaviour>();
        provider = GetComponent<GoapActionProvider>();

        goap = FindFirstObjectByType<GoapBehaviour>();

        agentBehaviour.ActionProvider = provider;

        if(provider.AgentTypeBehaviour == null)
        {
            provider.AgentType = goap.GetAgentType("Wolf");
        }

    } 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        provider.RequestGoal<WanderGoal>(true);
    }
}
