using UnityEngine;
using System;

public class TargetDummy : MonoBehaviour
{
    [Header("Statystyki")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Stan")]
    [SerializeField] private bool isWet = false;
    private float wetTimer = 0f;
    private bool isAlive = true;

    [Header("Wizualizacja Statusu")]
    [SerializeField] private MeshRenderer targetRenderer;
    [SerializeField] private Color dryColor = Color.red;
    [SerializeField] private Color wetColor = Color.cyan;
    [SerializeField] private Color deadColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

    public bool IsWet => isWet;
    public bool IsAlive => isAlive;
    public float CurrentHealth => currentHealth;

    public static event Action OnAnyDummyDied;

    private MaterialPropertyBlock propBlock;
    private static readonly int ColorPropertyId = Shader.PropertyToID("_BaseColor");
    private Collider dummyCollider;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();
        dummyCollider = GetComponent<Collider>();

        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<MeshRenderer>();
        }

        ResetState();
    }

    private void Update()
    {
        if (!isAlive) return;

        if (isWet)
        {
            wetTimer -= Time.deltaTime;
            if (wetTimer <= 0f)
            {
                isWet = false;
                UpdateVisualColor();
            }
        }
    }

    public void ApplyWet(float duration)
    {
        if (!isAlive) return;

        isWet = true;
        wetTimer = Mathf.Max(wetTimer, duration);
        UpdateVisualColor();
    }

    public void DryInstantly()
    {
        if (!isAlive || !isWet) return;

        isWet = false;
        wetTimer = 0f;
        UpdateVisualColor();
    }

    public void TakeDamage(float amount, bool isBonus = false)
    {
        if (!isAlive) return;

        currentHealth -= amount;
        Debug.Log($"{name} otrzyma³ {amount} dmg. Pozosta³o HP: {Mathf.Max(0f, currentHealth)} (Mokry: {isWet})");

       
        FloatingDamageNumber.Spawn(transform.position, amount, isBonus);
    

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        isAlive = false;
        currentHealth = 0f;
        isWet = false;

        // Wy³¹czamy kolizjê, by czary i fizyka OverlapSphere go pomija³y
        if (dummyCollider != null)
        {
            dummyCollider.enabled = false;
        }

        UpdateVisualColor();
        OnAnyDummyDied?.Invoke();
    }

    public void ResetState()
    {
        currentHealth = maxHealth;
        isAlive = true;
        isWet = false;
        wetTimer = 0f;

        if (dummyCollider != null)
        {
            dummyCollider.enabled = true;
        }

        UpdateVisualColor();
    }

    private void UpdateVisualColor()
    {
        if (targetRenderer == null) return;

        targetRenderer.GetPropertyBlock(propBlock);

        Color targetColor;
        if (!isAlive)
        {
            targetColor = deadColor;
        }
        else
        {
            targetColor = isWet ? wetColor : dryColor;
        }

        propBlock.SetColor(ColorPropertyId, targetColor);
        propBlock.SetColor("_Color", targetColor);

        targetRenderer.SetPropertyBlock(propBlock);
    }
}