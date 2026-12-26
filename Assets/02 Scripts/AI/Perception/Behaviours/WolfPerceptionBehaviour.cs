using System.Collections.Generic;

using Game.AI.Perception;
using UnityEngine;

// How the wolf will react to its perception information.
public class WolfPerceptionBehaviour : PerceptionBehaviourBase
{
    private List<PerceptionMemoryRecord> cachedRecordsA = new List<PerceptionMemoryRecord>(20);
    private List<PerceptionMemoryRecord> cachedRecordsB = new List<PerceptionMemoryRecord>(20);

    private Vector3 preyTargetPosition;

    public bool HasSight; // if has sigt of a prey target.
    public int AllyCount => AlliesInView();
    
    public Vector3 PreyTargetPosition => preyTargetPosition;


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

    public int AlliesInView()
    {
        AIMemoryFunctions.GetAllOfFaction(memory.Records,cachedRecordsA,2); // using to for the moment, later update to check for alied factions
        return cachedRecordsA.Count;
    }
}
