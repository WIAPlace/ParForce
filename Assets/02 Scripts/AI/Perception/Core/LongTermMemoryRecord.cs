using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LongTermMemoryRecord 
{
    [SerializeField] private int sourceKey;
    [SerializeField] private Transform source;
    [SerializeField] private Vector3 lastKnownPosition;
    [SerializeField] private TempLTMInfo info;

    public int SourceKey => sourceKey;
    public Transform Source => source;
    public Vector3 LastKnownPosition => lastKnownPosition;
    public TempLTMInfo Info => info;

    public void Initialize(int key, Transform transform, TempLTMInfo ltmInfo)
    {
        sourceKey = key;
        source = transform;
        lastKnownPosition = transform.position; // get info from when it was first made
        info = ltmInfo;
    }

    public void UpdateInfo(Vector3 position, TempLTMInfo ltmInfo)
    {
        lastKnownPosition = position;
        info = ltmInfo;
    }

}

public enum TempLTMInfo
{
    Food,
    Enemy,
    Ally,
    Home,
    POI
}
