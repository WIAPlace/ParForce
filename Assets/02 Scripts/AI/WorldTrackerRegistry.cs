using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

using UnityEngine.Rendering;
#if UNITY_EDITOR
using UnityEditor;
#endif


public class WorldTrackerRegistry : MonoBehaviour
{
    public static WorldTrackerRegistry Instance { get; private set; }

    // Key: NetworkObjectId | Value: Transform (or a custom EntityData class)
    public Dictionary<ulong, Transform> Players { get; private set; } = new();
    public Dictionary<ulong, Transform> AIEntities { get; private set; } = new();
    public Dictionary<ulong, Transform> PointsOfInterest { get; private set; } = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Register(EntityType type, ulong networkObjectId, Transform targetTransform)
    {
        GetDictionary(type)[networkObjectId] = targetTransform;
    }

    public void Unregister(EntityType type, ulong networkObjectId)
    {
        GetDictionary(type).Remove(networkObjectId);
    }

    private Dictionary<ulong, Transform> GetDictionary(EntityType type) => type switch
    {
        EntityType.Player => Players,
        EntityType.AI => AIEntities,
        _ => PointsOfInterest
    };

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        foreach(Transform transform in AIEntities.Values)
        {
            Gizmos.DrawSphere(transform.position,.5f);
        }

#if UNITY_EDITOR
        // Ensure depth testing is disabled so it renders through objects
        Handles.zTest = CompareFunction.Always;
        Handles.color = Color.limeGreen;

        foreach(Transform transform in Players.Values){
            Handles.SphereHandleCap(
                0,
                transform.position,
                Quaternion.identity,
                2f,
                EventType.Repaint
            );
        }
#endif
    }


}

public enum EntityType { Player, AI, PointOfInterest }
