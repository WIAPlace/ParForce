using UnityEngine;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Agent.Core;
using UnityEngine.AI;
using CrashKonijn.Agent.Runtime;

public class WanderTargetSensor : LocalTargetSensorBase
{
    public override void Created()
    {
        
    }

    public override void Update()
    {
        
    }

    // Get a random position and add that as the target.
    public override ITarget Sense(IActionReceiver agent, IComponentReference references, ITarget existingTarget)
    {
        Vector3 position = GetRandomPosition(agent);
        return new PositionTarget(position);
    }
    
    private Vector3 GetRandomPosition(IActionReceiver agent)
    {
        int count = 0;

        while (count < 5)
        {
            Vector2 randomPos = Random.insideUnitCircle * 20;
            Vector3 position = agent.Transform.position + new Vector3(randomPos.x,0,randomPos.y);
            if(NavMesh.SamplePosition(position,out NavMeshHit hit, 1f, NavMesh.AllAreas))
            {
                return hit.position;
            }

            count++;
        }
        return agent.Transform.position;
    }
}
