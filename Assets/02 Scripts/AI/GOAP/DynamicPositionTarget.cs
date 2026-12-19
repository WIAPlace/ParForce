using CrashKonijn.Agent.Core;
using UnityEngine;

public class DynamicPositionTarget : ITarget
{
    private readonly System.Func<Vector3> positionProvider;

    public DynamicPositionTarget(System.Func<Vector3> positionProvider)
    {
        this.positionProvider = positionProvider;
    }

    // Evaluated every frame by the agent's movement system without needing a Transform
    public Vector3 Position => this.positionProvider?.Invoke() ?? Vector3.zero;

    public bool IsValid() => this.positionProvider != null;
}