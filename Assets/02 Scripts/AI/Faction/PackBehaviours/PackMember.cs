using CrashKonijn.Goap.Runtime;
using Unity.Netcode;
using UnityEngine;

public enum PackOrder
{
    None = 0,
    FollowLeader = 1,
    FlankLeft = 2,
    FlankRight = 3,
    Distract = 4,     
    AllOutAttack = 5,  
    HoldRange = 6,  
    CircleTarget = 7, 
    ChipAttack = 8 
}

public class PackMember : NetworkBehaviour
{
    [Header("Hierarchy & Identity")]
    public string factionTag = "Wolf"; // change to int when we have factions set up
    public int hierarchyRank = 10; 
    //public bool isRangedUnit = false;

    [Header("Runtime State (Read by GOAP Sensors)")]
    public PackGroup Group { get; set; }
    
    public Transform CurrentGroupTarget => InGroup ? Group.CurrentTarget : null;
    public bool IsInTacticalPosition { get; set; } = false; 

    [Header("Runtime State (Read by GOAP & Gizmos)")]
    public Vector3? CurrentTacticalDestination { get; set; } = null;

    public bool InGroup => Group != null && Group.Members.Count > 1;
    public bool IsLeader => Group != null && Group.Leader == this;    

    [Header("Tactics Profile")]
    public PackTacticsProfile defaultTacticsProfile;
    public float TimeOutOfRange { get; set; }

    [Header("Order Interpreter")]
    [SerializeField] private PackOrderInterpreter orderInterpreter;

    private GoapActionProvider actionProvider;

    private PackOrder currentOrder = PackOrder.None;
    public PackOrder CurrentOrder
    {
        get => currentOrder;
        set
        {
            if (currentOrder == value) return;
            currentOrder = value;

            // Force CrashKonijn GOAP v3 to re-run sensors and re-plan immediately
            if (actionProvider != null && actionProvider.CurrentPlan != null)
            {
                actionProvider.ResolveAction();
            }
        }
    }

    public float personalNoise {get;private set;}

    public override void OnNetworkSpawn()
    {
        if(!IsHost) return;
        actionProvider = GetComponent<GoapActionProvider>();
        personalNoise = Random.Range(0f, 1000f); 
        
        InitializeSoloPack();
        PackProximityManager.Instance?.Register(this);
    }

    public override void OnNetworkDespawn()
    {
        if(!IsHost) return;
        Group?.RemoveMember(this);
        PackProximityManager.Instance?.Unregister(this);
    }

    public void InitializeSoloPack()
    {
        Group = new PackGroup(this, defaultTacticsProfile);
    }

    public void InterpretOrders()
    {
        if(orderInterpreter==null) return;

        CurrentTacticalDestination = orderInterpreter.InterpretOrderedPosition(this);
    }


    void OnDrawGizmosSelected()
    {
        DrawTacticalDestinationGizmo();
    }


#if UNITY_EDITOR
    private void DrawTacticalDestinationGizmo()
    {
        if (!CurrentTacticalDestination.HasValue) return;

        Vector3 dest = CurrentTacticalDestination.Value;
        Vector3 wolfPos = transform.position + Vector3.up * 0.2f;
        Vector3 destGroundPos = dest + Vector3.up * 0.2f;

        Color orderColor = Color.orange; //GetOrderColor(CurrentOrder);

        // 1. Draw a dotted line from the wolf to its target flank coordinate
        UnityEditor.Handles.color = orderColor;
        UnityEditor.Handles.DrawDottedLine(wolfPos, destGroundPos, 4f);

        // 2. Draw a ring on the ground at the destination
        UnityEditor.Handles.DrawWireDisc(destGroundPos, Vector3.up, 0.75f);

        // 3. Draw a solid inner sphere: Green if arrived, Order Color if still running there
        Gizmos.color = IsInTacticalPosition ? Color.green : orderColor;
        Gizmos.DrawSphere(destGroundPos, 0.25f);

        // 4. Label the spot so you can tell Left Flank from Right Flank at a glance
        string status = IsInTacticalPosition ? "READY" : "MOVING";
        UnityEditor.Handles.Label(
            destGroundPos + Vector3.up * 0.5f,
            $"{currentOrder} ({status})"
        );
    }
#endif
}
