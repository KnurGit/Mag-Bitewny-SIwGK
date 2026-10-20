using System.Collections.Generic;
using UnityEngine;

public class MageBrain : MonoBehaviour
{

    public float CastCooldown
    {
        get => castCooldown;
        set => castCooldown = Mathf.Max(0.1f, value);
    }

    public bool AutoCast
    {
        get => autoCast;
        set => autoCast = value;
    }

    // Pola informacyjne do UI
    public string LastCastInfo { get; private set; } = "Oczekiwanie...";
    public int LastTargetCount { get; private set; } = 0;
    public float LastTotalDamage { get; private set; } = 0f;

    [Header("Dostêpne Zasoby")]
    [SerializeField] private List<SpellShapeSO> availableShapes;
    [SerializeField] private List<ElementDataSO> availableElements;

    [Header("Detekcja")]
    [SerializeField] private LayerMask enemyLayer;
    [Tooltip("Maksymalny zasiêg poszukiwania wrogów na arenie")]
    [SerializeField] private float detectionRange = 25f;

    [Header("Pêtla Rzucania Zaklêæ")]
    [SerializeField] private bool autoCast = true;
    [SerializeField] private float castCooldown = 2.0f;
    private float currentCooldown = 0f;

    [Header("Wizualizacja w Edytorze")]
    [SerializeField] private int gizmoShapeIndex = 0;

    // Struktura rozszerzona o optymalny kierunek rzutu
    private struct SpellEvaluation
    {
        public SpellShapeSO shape;
        public ElementDataSO element;
        public Vector3 direction;
        public List<TargetDummy> targets;
        public float totalDamage;
    }

    private void Update()
    {
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
            return;
        }

        if (autoCast)
        {
            CastBestSpell();
            currentCooldown = castCooldown;
        }
    }

    [ContextMenu("Execute Best Spell")]
    public void CastBestSpell()
    {
        // 1. Pobierz wszystkich dostêpnych wrogów w okolicy maga
        List<TargetDummy> allPotentialEnemies = GetAllEnemiesInRange();

        if (allPotentialEnemies.Count == 0)
        {
            Debug.LogWarning("[MageBrain] Brak ¿ywych wrogów w zasiêgu detekcji.");
            return;
        }

        // 2. Przygotuj listê kandydatów na wektory kierunku
        List<Vector3> candidateDirections = new List<Vector3>();

        // Zawsze dodajemy obecny kierunek patrzenia jako opcjê bazow¹
        candidateDirections.Add(transform.forward);

        // Dodajemy kierunki bezpoœrednio do ka¿dego wroga (na p³aszczyŸnie poziomej XZ)
        Vector3 magePos = transform.position;
        foreach (var enemy in allPotentialEnemies)
        {
            Vector3 toEnemy = enemy.transform.position - magePos;
            toEnemy.y = 0f; // Ignorujemy ró¿nice wysokoœci
            if (toEnemy.sqrMagnitude > 0.001f)
            {
                candidateDirections.Add(toEnemy.normalized);
            }
        }

        SpellEvaluation bestOption = default;
        float highestScore = -1f;

        // 3. Sprawdzamy ka¿d¹ formê
        foreach (var shape in availableShapes)
        {
            if (shape == null) continue;

            // Dla formy Ring kierunek nie ma znaczenia (360 stopni wokó³ maga)
            bool isOmniDirectional = shape is RingShapeSO;
            var directionsToTest = isOmniDirectional
                ? new List<Vector3> { transform.forward }
                : candidateDirections;

            foreach (var testDir in directionsToTest)
            {
                List<TargetDummy> hitTargets = shape.GetTargets(magePos, testDir, enemyLayer);
                if (hitTargets.Count == 0) continue;

                foreach (var element in availableElements)
                {
                    if (element == null) continue;

                    float simulatedDamage = CalculateTotalDamage(hitTargets, element);

                    if (simulatedDamage > highestScore)
                    {
                        highestScore = simulatedDamage;
                        bestOption = new SpellEvaluation
                        {
                            shape = shape,
                            element = element,
                            direction = testDir,
                            targets = hitTargets,
                            totalDamage = simulatedDamage
                        };
                    }
                }
            }
        }

        // 4. Wykonaj rzut w najlepszym wybranym kierunku
        if (bestOption.shape != null && bestOption.element != null && highestScore > 0f)
        {
            ApplySpell(bestOption);
        }
        else
        {
            Debug.LogWarning("[MageBrain] Nie znaleziono kombinacji zadaj¹cej obra¿enia.");
        }
    }

    private List<TargetDummy> GetAllEnemiesInRange()
    {
        List<TargetDummy> enemies = new List<TargetDummy>();
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRange, enemyLayer);

        foreach (var col in colliders)
        {
            if (col.TryGetComponent<TargetDummy>(out var dummy))
            {
                if (dummy.IsAlive && !enemies.Contains(dummy))
                {
                    enemies.Add(dummy);
                }
            }
        }
        return enemies;
    }

    private float CalculateTotalDamage(List<TargetDummy> targets, ElementDataSO element)
    {
        float total = 0f;

        foreach (var dummy in targets)
        {
            if (dummy == null) continue;

            float dmg = element.baseDamage;

            if (dummy.IsWet)
            {
                if (element.elementType == ElementType.Fire)
                {
                    dmg -= dmg * element.fireWetPenalty;
                }
                else if (element.elementType == ElementType.Earth)
                {
                    dmg += dmg * element.earthWetBonus;
                }
            }

            total += dmg;
        }

        return total;
    }

    private void ApplySpell(SpellEvaluation spell)
    {
        // Zapis danych dla panelu ui
        LastCastInfo = $"{spell.shape.name} + {spell.element.elementType}";
        LastTargetCount = spell.targets.Count;
        LastTotalDamage = spell.totalDamage;

        // Obróæ maga w stronê celu (jeœli forma ma zorientowany kierunek)
        if (spell.direction != Vector3.zero)
        {
            transform.forward = new Vector3(spell.direction.x, 0f, spell.direction.z);
        }

        Debug.Log($"<color=cyan>[MageBrain]</color> Rzut w kierunku: <b>{spell.direction}</b> | " +
                  $"Forma: <b>{spell.shape.name}</b>, ¯ywio³: <b>{spell.element.elementType}</b> | " +
                  $"Trafiono: <b>{spell.targets.Count}</b>, Obra¿enia: <b>{spell.totalDamage}</b>");

        SpawnSpellVisual(spell);

        foreach (var dummy in spell.targets)
        {
            if (dummy == null) continue;

            float dmg = spell.element.baseDamage;
            bool isBonusDamage = false;

            if (dummy.IsWet)
            {
                if (spell.element.elementType == ElementType.Fire)
                {
                    dmg -= dmg * spell.element.fireWetPenalty;
                }
                else if (spell.element.elementType == ElementType.Earth)
                {
                    dmg += dmg * spell.element.earthWetBonus;
                    isBonusDamage = true; 
                }
            }

        
            dummy.TakeDamage(dmg, isBonusDamage);

            switch (spell.element.elementType)
            {
                case ElementType.Water:
                    dummy.ApplyWet(spell.element.wetDuration);
                    break;
                case ElementType.Air:
                    dummy.DryInstantly();
                    break;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (availableShapes == null || availableShapes.Count == 0) return;

        if (gizmoShapeIndex >= 0 && gizmoShapeIndex < availableShapes.Count)
        {
            var shape = availableShapes[gizmoShapeIndex];
            if (shape != null)
            {
                shape.DrawGizmos(transform.position, transform.forward);
            }
        }
    }

    private void SpawnSpellVisual(SpellEvaluation spell)
    {
        Color color = spell.element.elementColor;
        Vector3 origin = transform.position;

        if (spell.shape is RingShapeSO ring)
        {
            VisualAreaEffect.SpawnRing(origin, ring.innerRadius, ring.range, color);
        }
        else if (spell.shape is ConeShapeSO cone)
        {
            VisualAreaEffect.SpawnCone(origin, spell.direction, cone.range, cone.coneAngle, color);
        }
        else if (spell.shape is ProjectileShapeSO proj)
        {
            // Stwórz kulkê pocisku
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            p.name = "VFX_Projectile";
            p.transform.position = origin + spell.direction * 0.8f; // lekko przed magiem
            p.transform.localScale = Vector3.one * (proj.projectileRadius * 2f);

            var collider = p.GetComponent<SphereCollider>();
            if (collider != null) collider.isTrigger = true;

            var visual = p.AddComponent<VisualProjectile>();

            visual.Initialize(spell.direction, 20f, proj.range, color);
        }
    }

}