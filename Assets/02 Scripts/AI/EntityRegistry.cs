using UnityEngine;
using System.Collections.Generic;
using Game.AI.Perception;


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

    public EntityData GetEntityData(GameObject obj)
    {
        if(obj == null) return null;
        int id = obj.GetInstanceID();
        
        if (Entities.TryGetValue(id, out EntityData data))
        {
            return data;
        }
        else return null;
    }    
    public EntityData GetEntityData(int id)
    {      
        if (Entities.TryGetValue(id, out EntityData data))
        {
            return data;
        }
        else return null;
    }    
}
// EntityRegistry.Instance.RegisterEntity(gameObject, Data);

public enum Team { Player, Enemy, Neutral }

public class EntityData
{
    public Transform Transform;
    public int Team;
    public int Health;
    public float HealthPercentage => Entity!=null && Entity.baseHealth > 0f ? Health / Entity.baseHealth : 0f;
    public float BaseThreat;
    public float CurrentThreat;


    // A helpful property to always get the live position without manual updates
    public Vector3 Position => Transform != null ? Transform.position : Vector3.zero;

    public NetworkEntity Entity {get;private set;}
    

    public EntityData(Transform transform, int team, int health, float baseThreat,NetworkEntity entity)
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
