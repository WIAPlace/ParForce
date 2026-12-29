using UnityEngine;

public abstract class PackOrderInterpreter : ScriptableObject
{
    public abstract Vector3? InterpretOrderedPosition(PackMember packMember);
}
