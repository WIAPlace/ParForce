using System;
using System.Collections.Generic;

using Game.AI.Perception;
using Unity.VisualScripting;
using UnityEngine;

public class CursedPerceptionBehaviour : PerceptionBehaviourBase
{
    
    public override void Initialize()
    {
        base.Initialize();
        currentTargetMethod = WithLowestThreat;
    }

    // Reusable call by 
    public Vector3 GetTargetPosition(Func<Vector3> targetMethod)
    {
        if(currentTargetMethod==targetMethod) return currentTargetPosition;

        else currentTargetMethod = targetMethod;
        return targetMethod();
    }

    // Get the target with lowest threat
    public Vector3 WithLowestThreat()
    {
        if(memory.TrackedTargetCount <= 0) 
        {
            if(HasCurrentTarget) HasCurrentTarget = false;
            CurrentTargetSourse = null;
            return Vector3.zero; 
        }
        PerceptionMemoryRecord lowestThreat;
        /*
        // prioratize sight over all else
        AIMemoryFunctions.GetAllOfSense(memory.Records,cachedRecordsA,PerceptionType.Sight);
        if(cachedRecordsA.Count>0)
        {   
            // Get All of Threat (Minimum threat amount) 
            lowestThreat = AIMemoryFunctions.GetLowestThreat(cachedRecordsA);
        }
        else
        {
        */
        lowestThreat = AIMemoryFunctions.GetLowestThreat(memory.Records);
        //}
        CurrentTargetSourse = lowestThreat.Source;
        if(!HasCurrentTarget) HasCurrentTarget = true;
        return lowestThreat.LastKnownPosition;
    }


    public void CheckForEnemiesInView()
    {
        if(memory.TrackedTargetCount <= 0) 
        {
            return;
        }
        
        // prioratize sight over all else
        AIMemoryFunctions.GetAllOfSense(memory.Records,cachedRecordsA,PerceptionType.Sight);
        EnemiesInView = cachedRecordsA.Count; // change to sample out non hostiles.
    }

    public void Update()
    {
        if(!IsInitialized) return;
        timer += Time.deltaTime;
        if(timer < .1f) return;
        timer = 0; // reset timer;
        
        // if momory doesnt exist or is not initilized return
        if(memory==null || !memory.IsInitialized) return; 

        // set the prey position to the targetposition
        CheckForEnemiesInView();
        currentTargetPosition = currentTargetMethod();
    }
}
