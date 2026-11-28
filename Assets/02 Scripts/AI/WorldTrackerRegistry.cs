using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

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
}

public enum EntityType { Player, AI, PointOfInterest }
