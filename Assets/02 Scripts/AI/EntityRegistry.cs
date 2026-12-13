using UnityEngine;
using System.Collections.Generic;


public class EntityRegistry : MonoBehaviour
{
    public static EntityRegistry Instance { get; private set; }

    // Key: GameObject InstanceID, Value: The entity's live data
    public Dictionary<int, EntityData> Entities { get; private set; } = new Dictionary<int, EntityData>();

    [Header("Performance Budget")]
    [Tooltip("Total AI checks allowed per frame across all priority tiers.")]
    [SerializeField] private int totalChecksPerFrame = 12;

    [Tooltip("Percentage of the frame budget reserved for High Priority AI (0.7 = 70%).")]
    [Range(0.1f, 0.9f)]
    [SerializeField] private float highPriorityBudgetRatio = 0.7f;
    private readonly Collider[] _overlapBuffer = new Collider[32];

    private readonly List<EntityData> _highPrioritySensors = new List<EntityData>();
    private readonly List<EntityData> _lowPrioritySensors = new List<EntityData>();

    private int _highIndex = 0;
    private int _lowIndex = 0;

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

    public void PriorityRegister(EntityData sensor, SensorPriority priority)
    {
        var targetList = priority == SensorPriority.High ? _highPrioritySensors : _lowPrioritySensors;
        if (!targetList.Contains(sensor))
            targetList.Add(sensor);
    }

    public void PriorityUnregister(EntityData sensor, SensorPriority priority)
    {
        if (priority == SensorPriority.High)
            RemoveSwapBack(_highPrioritySensors, sensor, ref _highIndex);
        else
            RemoveSwapBack(_lowPrioritySensors, sensor, ref _lowIndex);
    }
    public void SetPriority(EntityData sensor, SensorPriority oldPriority, SensorPriority newPriority)
    {
        if (oldPriority == newPriority) return;

        PriorityUnregister(sensor, oldPriority);
        PriorityRegister(sensor, newPriority);
    }

    private void RemoveSwapBack(List<EntityData> list, EntityData sensor, ref int currentIndex)
    {
        int index = list.IndexOf(sensor);
        if (index == -1) return;

        int lastIndex = list.Count - 1;
        list[index] = list[lastIndex];
        list.RemoveAt(lastIndex);

        if (currentIndex >= list.Count)
            currentIndex = 0;
    }


    private void Update()
    {
        int highCount = _highPrioritySensors.Count;
        int lowCount = _lowPrioritySensors.Count;

        if (highCount == 0 && lowCount == 0) return;

        // Calculate budget split
        int desiredHighChecks = Mathf.RoundToInt(totalChecksPerFrame * highPriorityBudgetRatio);
        int actualHighChecks = Mathf.Min(desiredHighChecks, highCount);

        // Any unused high-priority budget automatically rolls over to low-priority AI
        int remainingBudget = totalChecksPerFrame - actualHighChecks;
        int actualLowChecks = Mathf.Min(remainingBudget, lowCount);

        // If low-priority didn't use its full share either, give extra checks back to high-priority
        if (actualLowChecks < remainingBudget && highCount > actualHighChecks)
        {
            int leftover = remainingBudget - actualLowChecks;
            actualHighChecks = Mathf.Min(actualHighChecks + leftover, highCount);
        }

        ProcessList(_highPrioritySensors, ref _highIndex, actualHighChecks);
        ProcessList(_lowPrioritySensors, ref _lowIndex, actualLowChecks);
    }

    private void ProcessList(List<EntityData> list, ref int index, int checksToRun)
    {
        for (int i = 0; i < checksToRun; i++)
        {
            if (index >= list.Count)
                index = 0;

            EntityData sensor = list[index];
            if (sensor != null )
            {
                sensor.Entity.EvaluateSight(_overlapBuffer);
            }

            index++;
        }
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
