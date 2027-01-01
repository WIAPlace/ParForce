using Animancer;
using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using EQS;
using UnityEngine;

public abstract class BaseEQSTargetSensor : LocalTargetSensorBase
{
    protected EnvironmentQueryAsset Query { get; private set; }

    public void Inject(EnvironmentQueryAsset query) => this.Query = query;

    public override void Created() { }
    public override void Update() { }

    public override ITarget Sense(IActionReceiver agent, IComponentReference references, ITarget existingTarget)
    {
        if (this.Query == null)
            return null;
        
        // get the perception behaviour's perfered target as the target
        var perception = references.GetCachedComponent<PerceptionBehaviourBase>();
        if(perception == null || !perception.HasCurrentTarget) return null; // ?? idk

        // get the runner to run the query with
        var runner = references.GetCachedComponent<EnvironmentQueryRunner>();
        if(runner==null) return null;

        // get best option
        var bestOption = runner.RunQuery(Query,perception.CurrentTargetSourse);
        
        // if no best option return null
        if(!bestOption.Success) return null;
        Vector3 bestPosition = bestOption.BestPosition;

        // Reuse PositionTarget if it already exists to avoid garbage collection
        if (existingTarget is PositionTarget posTarget)
            return posTarget.SetPosition(bestPosition);

        return new PositionTarget(bestPosition);
    }
}
