using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "AI/Threat/FactionIdentity", fileName = "ScentProfile")]
public class AIFactionIdentity : ScriptableObject
{
    [SerializeField,Tooltip("0 is anarch / No allies")] public int FactionID = 1;
    [SerializeField] public List<int> AlliedFactionIDs = new List<int>();
}
