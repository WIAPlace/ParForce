using Game.AI.Perception;
using UnityEngine;

// How the AI should react to their perception, will be diffrent from Entit to entity
public abstract class PerceptionBehaviourBase : MonoBehaviour
{
    protected AIPerceptionMemory memory;
    protected bool IsInitialized = false;

    public virtual void Initialize()
    {
        if(IsInitialized) return;
        memory = GetComponent<AIPerceptionMemory>();
        IsInitialized = true;
    }

    // Basic Function To get the last remembered guy.
    public abstract Transform GetTargetInSight(); 
}
