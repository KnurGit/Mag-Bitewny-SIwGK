using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Shapes/Cone")]
public class ConeShapeSO : SpellShapeSO
{
    [Range(10f, 180f)]
    public float coneAngle = 60f;

    public override List<TargetDummy> GetTargets(Vector3 origin, Vector3 direction, LayerMask targetLayer)
    {
        List<TargetDummy> targets = new List<TargetDummy>();
        Collider[] hits = Physics.OverlapSphere(origin, range, targetLayer);

        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z).normalized;

        foreach (Collider hit in hits)
        {
            Vector3 toTarget = (hit.transform.position - origin);
            toTarget.y = 0f; // Ignorujemy ró¿nicê wysokoœci dla równego k¹ta
            toTarget.Normalize();

            if (Vector3.Angle(flatDirection, toTarget) <= coneAngle / 2f)
            {
                if (hit.TryGetComponent<TargetDummy>(out var dummy))
                {
                    targets.Add(dummy);
                }
            }
        }
        return targets;
    }

    public override void DrawGizmos(Vector3 origin, Vector3 direction)
    {
        Gizmos.color = Color.cyan;
        Vector3 flatDir = new Vector3(direction.x, 0f, direction.z).normalized;

        float halfAngle = coneAngle / 2f;
        Quaternion leftRayRotation = Quaternion.AngleAxis(-halfAngle, Vector3.up);
        Quaternion rightRayRotation = Quaternion.AngleAxis(halfAngle, Vector3.up);

        Vector3 leftRay = leftRayRotation * flatDir;
        Vector3 rightRay = rightRayRotation * flatDir;

        // Krawêdzie sto¿ka
        Gizmos.DrawRay(origin, leftRay * range);
        Gizmos.DrawRay(origin, rightRay * range);

        // £uk wycinka ko³a
        int segments = 15;
        Vector3 prevPoint = origin + leftRay * range;
        float angleStep = coneAngle / segments;

        for (int i = 1; i <= segments; i++)
        {
            float currentAngle = -halfAngle + (angleStep * i);
            Vector3 currentRay = Quaternion.AngleAxis(currentAngle, Vector3.up) * flatDir;
            Vector3 nextPoint = origin + currentRay * range;

            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }
}