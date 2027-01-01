using Game.AI.Perception;
using Unity.Netcode;
using UnityEngine;
using System;

public class PlayerSightSensor : NetworkBehaviour
{
    //[SerializeField]private float scanRange;
    [SerializeField] private Transform eyePoint;
    [SerializeField] LayerMask targetLayers;
    [SerializeField] LayerMask blockLayers;
    //[SerializeField] private bool debugEnabled = true;

    [SerializeField] private float viewRange;
    [SerializeField] private float viewFOV;

    private Collider[] _overlapResults;
    private RaycastHit[] _losHits;

    public override void OnNetworkSpawn()
    {
        if(!IsServer)return;
        _overlapResults = new Collider[32];
        _losHits = new RaycastHit[32];
    }
    void Update()
    {
        if(!IsServer) return;
        OnPerformDetection();
    }


    private void OnPerformDetection()
    {
        int count = Physics.OverlapSphereNonAlloc(
            eyePoint.position,
            viewRange,
            _overlapResults,
            targetLayers);

        for (int i = 0; i < count; i++)
        {
            Collider candidateCollider = _overlapResults[i];
            if (candidateCollider == null)
                continue;

            AIPerceptionTarget target = AIPerceptionManager.Instance.GetTarget(candidateCollider.gameObject);
            if (target == null ||
                target.transform == transform)
                continue;

            EvaluateTarget(target);
        }
        Array.Clear(_overlapResults, 0, count);
    }

    private void EvaluateTarget(AIPerceptionTarget target)
    {
        Vector3 aimPosition = target.AimPoint.position;
        Vector3 toTarget = aimPosition - eyePoint.position;
        float distance = toTarget.magnitude;
        if (distance <= 0.001f)
            return;

        float angle = Vector3.Angle(transform.forward, toTarget);
        bool inSight = distance <= viewRange &&
                       angle <= viewFOV * 0.5f;

        if (!inSight)
        {
            target.RemoveObserver(transform);
            return;
        }

        bool hasLineOfSight = HasLineOfSight(target, eyePoint.position, aimPosition, distance);

        if (!hasLineOfSight) target.RemoveObserver(transform);
        else target.AddObserver(transform);
    }

    private bool HasLineOfSight(
            AIPerceptionTarget target,
            Vector3 origin,
            Vector3 aimPosition,
            float distance)
        {
        Vector3 direction = (aimPosition - origin) / distance;
        int hitCount = Physics.RaycastNonAlloc(
            origin,
            direction,
            _losHits,
            distance,
            blockLayers);

        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = _losHits[i].collider;
            if (hitCollider == null)
                continue;

            // Ignore the target's own colliders and colliders belonging to this AI.
            AIPerceptionTarget hitTarget = AIPerceptionManager.Instance.GetTarget(hitCollider.gameObject);
            if (hitTarget == target)
                continue;

            if (hitCollider.transform == transform ||
                hitCollider.transform.IsChildOf(transform))
                continue;

            Array.Clear(_losHits, 0, hitCount);
            return false;
        }

        Array.Clear(_losHits, 0, hitCount);
        return true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if(eyePoint!=null)
        DrawFov(eyePoint.position,viewRange,viewFOV,Color.green);
    }
    private void DrawFov(Vector3 origin, float range, float fov, Color color)
    {
        Gizmos.color = color;
        const int segments = 32;
        float half = fov * 0.5f;

        Vector3 previous = origin + Quaternion.Euler(0f, -half, 0f) * transform.forward * range;
        Gizmos.DrawLine(origin, previous);

        for (int i = 1; i <= segments; i++)
        {
            float angle = Mathf.Lerp(-half, half, i / (float)segments);
            Vector3 current = origin + Quaternion.Euler(0f, angle, 0f) * transform.forward * range;
            Gizmos.DrawLine(previous, current);
            previous = current;
        }

        Gizmos.DrawLine(origin, previous);
    }
#endif
}