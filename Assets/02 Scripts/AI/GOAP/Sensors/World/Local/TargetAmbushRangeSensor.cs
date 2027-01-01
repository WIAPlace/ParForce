using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class PlayerAmbushRangeSensor : LocalWorldSensorBase
{
    private Transform playerTransform;
    private float ambushRadius = 6f;

    public override void Created()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
            this.playerTransform = player.transform;
    }

    public override void Update() { }

    public override SenseValue Sense(IActionReceiver agent, IComponentReference references)
    {
        if (this.playerTransform == null)
            return false;

        float distance = Vector3.Distance(agent.Transform.position, this.playerTransform.position);
        return distance <= this.ambushRadius;
    }
}
