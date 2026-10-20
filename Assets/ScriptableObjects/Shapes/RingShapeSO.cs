using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Shapes/Ring")]
public class RingShapeSO : SpellShapeSO
{
    [Tooltip("Wewnêtrzny promieñ obrêczy (bezpieczna strefa wokó³ maga)")]
    public float innerRadius = 2f;

    public override List<TargetDummy> GetTargets(Vector3 origin, Vector3 direction, LayerMask targetLayer)
    {
        List<TargetDummy> targets = new List<TargetDummy>();
        Collider[] hits = Physics.OverlapSphere(origin, range, targetLayer);

        foreach (Collider hit in hits)
        {
            // Odleg³oœæ na p³aszczyŸnie poziomej
            Vector3 diff = hit.transform.position - origin;
            diff.y = 0f;
            float dist = diff.magnitude;

            if (dist >= innerRadius && dist <= range)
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
        DrawFlatCircle(origin, range, Color.yellow);
        DrawFlatCircle(origin, innerRadius, Color.red);
    }

    private void DrawFlatCircle(Vector3 center, float radius, Color color)
    {
        Gizmos.color = color;
        int segments = 30;
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + new Vector3(Mathf.Cos(0) * radius, 0f, Mathf.Sin(0) * radius);

        for (int i = 1; i <= segments; i++)
        {
            float rad = Mathf.Deg2Rad * (i * angleStep);
            Vector3 nextPoint = center + new Vector3(Mathf.Cos(rad) * radius, 0f, Mathf.Sin(rad) * radius);
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }
}