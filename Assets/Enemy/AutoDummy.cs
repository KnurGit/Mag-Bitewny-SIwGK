using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(100)]
public class AutoDummyUI : MonoBehaviour
{
    private static Sprite defaultWhiteSprite;

    private void Start()
    {
        if (defaultWhiteSprite == null)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            defaultWhiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        }

        TargetDummy[] dummies = FindObjectsByType<TargetDummy>(FindObjectsSortMode.None);

        foreach (var dummy in dummies)
        {
            SetupUIForDummy(dummy);
        }
    }

    private void SetupUIForDummy(TargetDummy dummy)
    {
        // 1. Obiekt Canvas
        GameObject canvasGo = new GameObject("HealthBarCanvas");
        canvasGo.transform.SetParent(dummy.transform);
        canvasGo.transform.localPosition = new Vector3(0f, 1.4f, 0f);
        canvasGo.transform.localScale = Vector3.one * 0.015f;

        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasGo.AddComponent<CanvasScaler>();

        RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(100f, 30f);

        // 2. Tło (Ciemne)
        GameObject bgGo = new GameObject("Background");
        bgGo.transform.SetParent(canvasGo.transform, false);
        Image bgImg = bgGo.AddComponent<Image>();
        bgImg.sprite = defaultWhiteSprite;
        bgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);

        RectTransform bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0f, 0.35f);
        bgRect.anchorMax = new Vector2(1f, 0.65f);
        bgRect.sizeDelta = Vector2.zero;

        // 3. Wypełnienie HP (Zielone)
        GameObject fillGo = new GameObject("HealthBarFill");
        fillGo.transform.SetParent(bgGo.transform, false);
        Image fillImg = fillGo.AddComponent<Image>();
        fillImg.sprite = defaultWhiteSprite;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImg.color = new Color(0.2f, 0.85f, 0.2f, 1f);

        RectTransform fillRect = fillGo.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        // 4. Tekst WET
        GameObject textGo = new GameObject("WetIndicator");
        textGo.transform.SetParent(canvasGo.transform, false);
        TextMeshProUGUI wetText = textGo.AddComponent<TextMeshProUGUI>();
        wetText.text = "<color=#00E5FF><b>● WET ●</b></color>";
        wetText.fontSize = 20f;
        wetText.fontStyle = FontStyles.Bold;
        wetText.alignment = TextAlignmentOptions.Center;

        RectTransform textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0.7f);
        textRect.anchorMax = new Vector2(1f, 1.25f);
        textRect.sizeDelta = Vector2.zero;
        textGo.SetActive(false);

        // 5. Inicjalizacja kontrolera
        var controller = canvasGo.AddComponent<ProceduralDummyUIController>();
        controller.Initialize(dummy, canvas, fillImg, textGo);
    }
}

public class ProceduralDummyUIController : MonoBehaviour
{
    private TargetDummy dummy;
    private Canvas parentCanvas;
    private Image healthFill;
    private GameObject wetIndicator;
    private Camera mainCamera;
    private float maxHp = 100f;

    public void Initialize(TargetDummy targetDummy, Canvas canvas, Image fill, GameObject wetObj)
    {
        dummy = targetDummy;
        parentCanvas = canvas;
        healthFill = fill;
        wetIndicator = wetObj;
        mainCamera = Camera.main;

        maxHp = dummy.CurrentHealth > 0f ? dummy.CurrentHealth : 100f;
    }

    private void LateUpdate()
    {
        if (mainCamera != null)
        {
            transform.forward = mainCamera.transform.forward;
        }

        if (dummy == null) return;

        // Kluczowa zmiana: włączamy/wyłączamy renderowanie Canvasu zamiast niszczyć/deaktywować obiekt ze skryptem
        if (!dummy.IsAlive)
        {
            if (parentCanvas != null && parentCanvas.enabled)
            {
                parentCanvas.enabled = false;
            }
            return;
        }

        // Gdy manekin znowu żyje (np. po resecie), przywracamy widoczność paska
        if (parentCanvas != null && !parentCanvas.enabled)
        {
            parentCanvas.enabled = true;
        }

        // Płynna aktualizacja paska życia
        if (healthFill != null)
        {
            healthFill.fillAmount = Mathf.Clamp01(dummy.CurrentHealth / maxHp);
        }

        // Aktualizacja wskaźnika WET
        if (wetIndicator != null)
        {
            wetIndicator.SetActive(dummy.IsWet);
        }
    }
}