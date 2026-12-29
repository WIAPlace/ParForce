using UnityEngine;

public interface ICombatant
{
    void TriggerChipAttackAnimation();
    void PerformAttackHit(Transform target, float damageMultiplier);
}
