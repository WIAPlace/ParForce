using System;
using System.Collections.Generic;

using Game.AI.Perception;
using Unity.VisualScripting;
using UnityEngine;

// How the AI should react to their perception, will be diffrent from Entit to entity
public abstract class PerceptionBehaviourBase : MonoBehaviour
{
    protected AIPerceptionMemory memory;
    protected bool IsInitialized = false;

    protected List<PerceptionMemoryRecord> cachedRecordsA = new List<PerceptionMemoryRecord>(20);
    protected List<PerceptionMemoryRecord> cachedRecordsB = new List<PerceptionMemoryRecord>(20);

    //[SerializeField] private AIFaction faction;

    protected Vector3 currentTargetPosition;
    
    [HideInInspector] public bool HasCurrentTarget;
    [HideInInspector] public bool HasSight; // if has sigt of a prey target.
    [HideInInspector] public int EnemiesInView;

    protected float timer = 0;
    public bool IsHidden = false; // Temp for testing, should be placed somewhere else, or replaced with a check for who percives them.

    public Vector3 CurrentTargetPosition => currentTargetPosition;

    // reusable func variable to check what we are tracking.
    // the decision of what we are tracking will be decided by the sense? or some part of something?
    // 
    protected Func<Vector3> currentTargetMethod;

    // use for threat evaluation
    public Transform CurrentTargetSourse {get;protected set;}

    public virtual void Initialize()
    {
        if(IsInitialized) return;
        memory = GetComponent<AIPerceptionMemory>();
        IsInitialized = true;
    }
}
