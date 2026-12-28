using UnityEngine;
using Game.AI.Perception;
using System.Collections.Generic;

// Static class used for functions related to parsing information from memories easily.
public static class AIMemoryFunctions 
{
    //// Return Full Lists ////////////////////////////////////////////////////////////////////////////////////////////////////////////

    // Get all of the memories of a sertain sense type into one list, the result. (Result should be preallocated in the sensor)
    public static void GetAllOfSense(IReadOnlyList<PerceptionMemoryRecord> records, List<PerceptionMemoryRecord> results, PerceptionType type)
    {
        results.Clear();

        int count = records.Count;
        for (int i = 0; i < count; i++)
        {
            if (records[i].LatestPerceptionType == type)
            {
                results.Add(records[i]);
            }
        }
    }

    // Get all of the ones of a certain faction
    public static void GetAllOfFaction(IReadOnlyList<PerceptionMemoryRecord> records, List<PerceptionMemoryRecord> results, int factionId)
    {
        results.Clear();

        int count = records.Count;
        for (int i = 0; i < count; i++)
        {
            if (records[i].Faction == factionId)
            {
                results.Add(records[i]);
            }
        }
    }
    // Get all that are not of this faction
    public static void GetAllOfOtherFaction(IReadOnlyList<PerceptionMemoryRecord> records, List<PerceptionMemoryRecord> results, int factionId)
    {
        results.Clear();

        int count = records.Count;
        for (int i = 0; i < count; i++)
        {
            if (records[i].Faction != factionId)
            {
                results.Add(records[i]);
            }
        }
    }
    // Get all above a certain confidence threshold, inclusive.
    public static void GetAllOfGreaterConfidence(IReadOnlyList<PerceptionMemoryRecord> records, List<PerceptionMemoryRecord> results, float minConfidence)
    {
        results.Clear();

        int count = records.Count;
        for (int i = 0; i < count; i++)
        {
            if (records[i].Confidence >= minConfidence)
            {
                results.Add(records[i]);
            }
        }
    }

    //// Return Single Memory Record ///////////////////////////////////////////////////////////////////////////////////////////////////
    
    // Get the greatest confidence
    public static PerceptionMemoryRecord GetMostConfident(List<PerceptionMemoryRecord> records)
    {
        PerceptionMemoryRecord mostConfident = null;
        float highestConfidence = 0;

        int count = records.Count;

        for(int i = 0; i < count; i++)
        {
            // probably needs a fall back for when two confidences are the same.
            if(records[i].Confidence > highestConfidence)
            {
                mostConfident = records[i];
                highestConfidence = records[i].Confidence;
            }
        }
        return mostConfident;
    }

    // Get the greatest threat
    public static PerceptionMemoryRecord GetGreatestThreat(List<PerceptionMemoryRecord> records)
    {
        PerceptionMemoryRecord greatestThreat = null;
        float highestThreat = 0;

        int count = records.Count;
        for(int i = 0; i < count; i++)
        {
            float currentThreat = EntityRegistry.Instance.GetEntityData(records[i].Source.gameObject).CurrentThreat;
            
            // fall back likley needed in cases where this is the same;
            if(currentThreat > highestThreat)
            {
                greatestThreat = records[i];
                highestThreat = currentThreat;
            }
        }

        return greatestThreat;
    }

    // Get the Lowest threat
    public static PerceptionMemoryRecord GetLowestThreat(IReadOnlyList<PerceptionMemoryRecord> records)
    {
        PerceptionMemoryRecord lowestThreat = null;
        float lowThreat = 1000f;

        int count = records.Count;
        for(int i = 0; i < count; i++)
        {
            
            if(records[i].Source.gameObject == null) continue;
            float currentThreat = EntityRegistry.Instance.GetEntityData(records[i].Source.gameObject).CurrentThreat;
            
            // fall back likley needed in cases where this is the same;
            if(currentThreat < lowThreat)
            {
                lowestThreat = records[i];
                lowThreat = currentThreat;
            }
        }
        
        return lowestThreat;
    }

    
}
