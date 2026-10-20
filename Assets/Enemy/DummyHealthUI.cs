using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DummyHealthUI : MonoBehaviour
{
    [Header("Referencje UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private GameObject wetIndicator; // Obiekt tekstu lub ikonki "WET"
    [SerializeField] private TargetDummy dummy;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        if (dummy == null) dummy = GetComponentInParent<TargetDummy>();
    }

    private void LateUpdate()
    {
        // Sprawia, ¿e pasek zawsze obraca siê frontem do kamery (Billboard)
        if (mainCamera != null)
        {
            transform.forward = mainCamera.transform.forward;
        }

        if (dummy == null) return;

        // Aktualizacja widocznoœci
        gameObject.SetActive(dummy.IsAlive);

        if (!dummy.IsAlive) return;

        // Aktualizacja paska zdrowia
        if (healthSlider != null)
        {
            healthSlider.value = dummy.CurrentHealth;
        }

        // Aktualizacja wskaŸnika WET
        if (wetIndicator != null)
        {
            wetIndicator.SetActive(dummy.IsWet);
        }
    }
}