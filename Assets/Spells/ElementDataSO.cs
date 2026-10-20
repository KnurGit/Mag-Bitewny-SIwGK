using UnityEngine;

public enum ElementType { Water, Fire, Air, Earth }

[CreateAssetMenu(menuName = "Spells/Element")]
public class ElementDataSO : ScriptableObject
{
    public ElementType elementType;
    public float baseDamage = 20f;
    public float wetDuration = 5f;
    public float fireWetPenalty = 0.5f;  
    public float earthWetBonus = 1.0f;

    [Header("Wizualizacja")]
    public Color elementColor = Color.white;
}

