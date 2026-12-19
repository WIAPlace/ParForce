using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Simple replaceable faction adapter. Faction 0 is neutral/unassigned.</summary>
    [DisallowMultipleComponent]
    public sealed class AIFaction : MonoBehaviour
    {
        //[SerializeField] private int factionId = 1;
        //[SerializeField] private List<int> alliedFactionIds = new List<int>();
        [SerializeField] private AIFactionIdentity identity; // reusable scriptable object
        public int FactionId => identity.FactionID;

        public bool IsAllyOf(AIFaction other)
        {
            if (other == null || identity.FactionID == 0 || other.identity.FactionID == 0) return false;
            if (identity.FactionID == other.identity.FactionID) return true;
            return identity.AlliedFactionIDs.Contains(other.identity.FactionID) || other.identity.AlliedFactionIDs.Contains(identity.FactionID);
        }

        public void SetFaction(int value)
        {
            identity.FactionID = value;
            AIThreatWorldManager.Instance?.RequestReassessment();
        }
        public void SetAlliedFactions(IEnumerable<int> values)
        {
            identity.AlliedFactionIDs.Clear();
            if (values != null) identity.AlliedFactionIDs.AddRange(values);
            AIThreatWorldManager.Instance?.RequestReassessment();
        }
    }   
}
