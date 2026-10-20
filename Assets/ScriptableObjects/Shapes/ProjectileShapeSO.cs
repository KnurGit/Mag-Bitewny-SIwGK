using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Shapes/Projectile")]
public class ProjectileShapeSO : SpellShapeSO
{
    public float projectileRadius = 0.3f;

    public override List<TargetDummy> GetTargets(Vector3 origin, Vector3 direction, LayerMask targetLayer)
    {
        List<TargetDummy> targets = new List<TargetDummy>();
        Vector3 dir = direction.normalized;

        // SphereCast zatrzymuje siê na PIERWSZYM napotkanym manekinie
        if (Physics.SphereCast(origin, projectileRadius, dir, out RaycastHit hit, range, targetLayer))
        {
            if (hit.collider.TryGetComponent<TargetDummy>(out var dummy))
            {
                targets.Add(dummy); // Tylko 1 cel!
            }
        }

        return targets;
    }

    public override void DrawGizmos(Vector3 origin, Vector3 direction)
    {
        Gizmos.color = Color.magenta;
        Vector3 dir = direction.normalized;
        Gizmos.DrawRay(origin, dir * range);
        Gizmos.DrawWireSphere(origin + dir * range, projectileRadius);
    }
}