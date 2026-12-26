using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using UnityEngine;

public class HealthAndThreatSensor : MultiSensorBase
{
    public HealthAndThreatSensor()
    {
        this.AddLocalWorldSensor<Health>((agent, references) =>
        {
            var status = references.GetCachedComponent<EntityData>();
            return status != null ? status.Health : 0;
        });

        this.AddLocalWorldSensor<Threat>((agent, references) =>
        { 
            var status = references.GetCachedComponent<EntityData>();
            return status != null ? (int)status.CurrentThreat : 0;
            // may need to multi threat by 100 depending on what it is currently.
        });
    }

    public override void Created() {}
    public override void Update()  {}
}
