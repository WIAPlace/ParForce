using System;
using System.Collections.Generic;

using Game.AI.Perception;
using Unity.VisualScripting;
using UnityEngine;

public class CursedPerceptionBehaviour : PerceptionBehaviourBase
{
    private List<PerceptionMemoryRecord> cachedRecordsA = new List<PerceptionMemoryRecord>(20);
    private List<PerceptionMemoryRecord> cachedRecordsB = new List<PerceptionMemoryRecord>(20);

    //[SerializeField] private AIFaction faction;

    private Vector3 currentTargetPosition;
    
    [HideInInspector] public bool HasCurrentTarget;
    [HideInInspector] public bool HasSight; // if has sigt of a prey target.
    [HideInInspector] public int EnemiesInView;

    private float timer = 0;

    public Vector3 CurrentTargetPosition => currentTargetPosition;

    // reusable func variable to check what we are tracking.
    // the decision of what we are tracking will be decided by the sense? or some part of something?
    // 
    private Func<Vector3> currentTargetMethod;

    // use for threat evaluation
    public Transform CurrentTargetSourse {get;private set;}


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
        // prioratize sight over all else
        AIMemoryFunctions.GetAllOfSense(memory.Records,cachedRecordsA,PerceptionType.Sight);
        if(cachedRecordsA.Count>0)
        {   
            // Get All of Threat (Minimum threat amount) 
            lowestThreat = AIMemoryFunctions.GetLowestThreat(cachedRecordsA);
        }
        else
        {
            lowestThreat = AIMemoryFunctions.GetLowestThreat(memory.Records);
        }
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
