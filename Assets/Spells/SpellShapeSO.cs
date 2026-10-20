using System.Collections.Generic;
using UnityEngine;


public abstract class SpellShapeSO : ScriptableObject
{

    [Header("Wizualizacja")]
    public Color elementColor = Color.white;

    public float range = 8f;

    // Pobiera listê manekinów w zasiêgu danego kszta³tu
    public abstract List<TargetDummy> GetTargets(Vector3 origin, Vector3 direction, LayerMask targetLayer);

    // Rysuje podgl¹d kszta³tu w oknie Scene
    public abstract void DrawGizmos(Vector3 origin, Vector3 direction);
}