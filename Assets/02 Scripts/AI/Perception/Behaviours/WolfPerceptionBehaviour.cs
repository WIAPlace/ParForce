using System.Collections.Generic;
using Game.AI.Perception;
using UnityEngine;

// How the wolf will react to its perception information.
public class WolfPerceptionBehaviour : PerceptionBehaviourBase
{
    private List<PerceptionMemoryRecord> cachedRecordsA = new List<PerceptionMemoryRecord>(20);
    private List<PerceptionMemoryRecord> cachedRecordsB = new List<PerceptionMemoryRecord>(20);

    // Test - Choose the Target with the Lowest Threat.
    public override Transform GetTargetInSight()
    {
        return GetTargetWithLowestThreat();
    }

    private Transform GetTargetWithLowestThreat()
    {
        AIMemoryFunctions.GetAllOfSense(memory.Records,cachedRecordsA,PerceptionType.Sight);
        // Get All of Threat (Minimum threat amount)
        PerceptionMemoryRecord lowestThreat = AIMemoryFunctions.GetLowestThreat(cachedRecordsA);
        return lowestThreat.Source;
    }
}
