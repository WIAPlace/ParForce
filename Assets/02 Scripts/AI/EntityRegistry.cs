using UnityEngine;
using System.Collections.Generic;


public class EntityRegistry : MonoBehaviour
{
    public static EntityRegistry Instance { get; private set; }

    // Key: GameObject InstanceID, Value: The entity's live data
    public Dictionary<int, EntityData> Entities { get; private set; } = new Dictionary<int, EntityData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RegisterEntity(GameObject obj, EntityData data)
    {
        int id = obj.GetInstanceID();
        if (!Entities.ContainsKey(id))
        {
            Entities.Add(id, data);
         
        }
    }

    public void UnregisterEntity(GameObject obj)
    {
        if (obj == null) return;
        int InstanceID = obj.GetInstanceID();
        Entities.Remove(InstanceID);


    }

    // Helper method for AI decision making
    public EntityData GetClosestEnemy(Vector3 myPosition, Team myTeam)
    {
        EntityData closest = null;
        float minDistanceSqr = Mathf.Infinity;

        foreach (var kvp in Entities)
        {
            EntityData data = kvp.Value;

            // Skip self, teammates, or dead entities
            if (data.Team == myTeam || data.Transform == null)
                continue;

            // sqrMagnitude is much faster than Vector3.Distance for comparisons
            float distSqr = (data.Position - myPosition).sqrMagnitude;
            if (distSqr < minDistanceSqr)
            {
                minDistanceSqr = distSqr;
                closest = data;
            }
        }

        return closest;
    }

    
}
// EntityRegistry.Instance.RegisterEntity(gameObject, Data);

public enum Team { Player, Enemy, Neutral }

public class EntityData
{
    public Transform Transform;
    public Team Team;
    public int Health;
    public float BaseThreat;
    public float CurrentThreat;

    // A helpful property to always get the live position without manual updates
    public Vector3 Position => Transform != null ? Transform.position : Vector3.zero;

    public NetworkEntity Entity {get;private set;}

    public EntityData(Transform transform, Team team, int health, float baseThreat,NetworkEntity entity)
    {
        Transform = transform;
        Team = team;
        Health = health;
        BaseThreat = baseThreat;
        Entity = entity;
    }
}


public enum SensorPriority
{
    Low,  // Patrolling, idle, or far from player
    High  // Alerted, in combat, or actively tracking a target
}
