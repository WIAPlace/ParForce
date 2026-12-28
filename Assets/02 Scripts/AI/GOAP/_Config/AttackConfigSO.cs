using UnityEngine;

[CreateAssetMenu(menuName = "AI/Config/Attack Config",fileName = "Attack Config")]
public class AttackConfigSO : ScriptableObject
{
    public float SensorRadius = 10;
    public float MeleeAttackRadius = 1f;
    public int MeleeAttackCost = 1;
    public float AttackDelay = 1f;
    public LayerMask AttackableLayerMask;
}
