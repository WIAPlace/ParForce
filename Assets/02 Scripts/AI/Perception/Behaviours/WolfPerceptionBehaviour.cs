using System;
using System.Collections.Generic;

using Game.AI.Perception;
using UnityEngine;

// How the wolf will react to its perception information.
public class WolfPerceptionBehaviour : PerceptionBehaviourBase
{
    private List<PerceptionMemoryRecord> cachedRecordsA = new List<PerceptionMemoryRecord>(20);
    private List<PerceptionMemoryRecord> cachedRecordsB = new List<PerceptionMemoryRecord>(20);

    [SerializeField] private AIFaction faction;

    private Vector3 preyTargetPosition;

    public bool HasSight; // if has sigt of a prey target.
    public int AllyCount => AlliesInView();

    private float timer = 0;

    // reusable func variable to check what we are tracking.
    // the decision of what we are tracking will be decided by the sense? or some part of something?
    // 
    private Func<Vector3> currentTargetMethod; 
    

    // Reusable call by 
    public Vector3 GetTargetPosition(Func<Vector3> targetMethod)
    {
        if(currentTargetMethod==targetMethod) return preyTargetPosition;

        else currentTargetMethod = targetMethod;
        return targetMethod();
    }

    // Get the target with lowest threat
    public Vector3 WithLowestThreat()
    {
        if(memory.TrackedTargetCount <= 0) return Vector3.zero; 

        AIMemoryFunctions.GetAllOfSense(memory.Records,cachedRecordsA,PerceptionType.Sight);
        // Get All of Threat (Minimum threat amount)
        PerceptionMemoryRecord lowestThreat = AIMemoryFunctions.GetLowestThreat(cachedRecordsA);
        return lowestThreat.LastKnownPosition;
    }



    public int AlliesInView()
    {
        AIMemoryFunctions.GetAllOfFaction(memory.Records,cachedRecordsA,2); // using to for the moment, later update to check for alied factions
        return cachedRecordsA.Count;
    }

    public void Update()
    {
        if(!IsInitialized) return;
        timer += Time.deltaTime;
        if(timer < 1f) return;
        timer = 0; // reset timer;
        
        // if momory doesnt exist or is not initilized return
        if(memory==null || !memory.IsInitialized) return; 

        // set the prey position to the targetposition
        preyTargetPosition = currentTargetMethod();

    }
}


