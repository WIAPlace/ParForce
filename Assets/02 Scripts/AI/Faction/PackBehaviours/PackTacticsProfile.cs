using System.Collections.Generic;
using UnityEngine;

//[CreateAssetMenu(menuName = "AI/PackTacticsProfile", fileName = "TacticsProfile")]
public abstract class PackTacticsProfile : ScriptableObject
{
    /// Called periodically by the Alpha to assign PackOrders to all members.
    public abstract void EvaluateAndAssignOrders(PackGroup group, float deltaTime);
}
