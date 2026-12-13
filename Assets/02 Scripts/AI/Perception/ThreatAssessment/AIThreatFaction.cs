using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Simple replaceable faction adapter. Faction 0 is neutral/unassigned.</summary>
    [DisallowMultipleComponent]
    public sealed class AIThreatFaction : MonoBehaviour
    {
        [SerializeField] private int factionId = 1;
        [SerializeField] private List<int> alliedFactionIds = new List<int>();
        public int FactionId => factionId;

        public bool IsAllyOf(AIThreatFaction other)
        {
            if (other == null || factionId == 0 || other.factionId == 0) return false;
            if (factionId == other.factionId) return true;
            return alliedFactionIds.Contains(other.factionId) || other.alliedFactionIds.Contains(factionId);
        }

        public void SetFaction(int value)
        {
            factionId = value;
            AIThreatWorldManager.Instance?.RequestReassessment();
        }
        public void SetAlliedFactions(IEnumerable<int> values)
        {
            alliedFactionIds.Clear();
            if (values != null) alliedFactionIds.AddRange(values);
            AIThreatWorldManager.Instance?.RequestReassessment();
        }
    }
}
