using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using UnityEngine;

public class ThreatMultisensor : MultiSensorBase
{
    public override void Created(){}
    public override void Update(){}

    public ThreatMultisensor() 
    {
        AddLocalWorldSensor<Threat>((agent,refs)=>{
            return (int)refs.GetCachedComponent<NetworkEntity>().Data.CurrentThreat;
            }, SensorTimer.Always
            );
        AddLocalWorldSensor<TargetsThreat>((agent, refs) =>
        {
            var targetEntity = refs.GetCachedComponent<WolfPerceptionBehaviour>().CurrentTargetSourse;
            if(targetEntity==null) return 0;
            return (int)EntityRegistry.Instance.GetEntityData(targetEntity.gameObject).CurrentThreat;
        });
        
    }
}
