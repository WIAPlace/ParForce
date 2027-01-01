using UnityEngine;

public enum TargetRole {
    Enemy,
    Ally,
    Objective,
    Neutral
}

[System.Serializable]
public struct WeightedTarget {
    public Transform Transform;
    public TargetRole Role;
    [Range(0f, 5f)] public float Weight;
    public Vector3 Position => Transform != null ? Transform.position : Vector3.zero;
}
