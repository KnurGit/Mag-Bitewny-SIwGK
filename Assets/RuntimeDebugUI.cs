using UnityEngine;

public class RuntimeDebugUI : MonoBehaviour
{
    [Header("Referencje")]
    [SerializeField] private MageBrain mageBrain;
    [SerializeField] private SimulationManager simManager;
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("Modyfikowane Zasoby (Wszystkie 4 Żywioły)")]
    [SerializeField] private ElementDataSO waterElement;
    [SerializeField] private ElementDataSO earthElement;
    [SerializeField] private ElementDataSO fireElement;
    [SerializeField] private ElementDataSO airElement; // <-- Dodany żywioł Powietrza

    [Header("Kształty zaklęć")]
    [SerializeField] private ConeShapeSO coneShape;
    [SerializeField] private RingShapeSO ringShape;

    [Header("Skalowanie okna")]
    [SerializeField] private Vector2 referenceResolution = new Vector2(1280f, 720f);
    [SerializeField, Range(0.5f, 2f)] private float userScale = 1f;

    // Pozycja i wymiary okna (zwiększona wysokość, by pomieścić wszystkie elementy)
    private const float WindowWidth = 360f;
    private const float WindowMargin = 20f;
    private Rect windowRect = new Rect(20, 20, WindowWidth, 0);
    private Vector2 scrollPosition;
    private float guiScale = 1f;
    private bool isVisible = true;

    private void Awake()
    {
        if (mageBrain == null) mageBrain = FindFirstObjectByType<MageBrain>();
        if (simManager == null) simManager = FindFirstObjectByType<SimulationManager>();
        if (enemySpawner == null) enemySpawner = FindFirstObjectByType<EnemySpawner>();
        if (coneShape == null) coneShape = FindShape<ConeShapeSO>();
        if (ringShape == null) ringShape = FindShape<RingShapeSO>();
    }

    private static T FindShape<T>() where T : SpellShapeSO
    {
        T[] shapes = Resources.FindObjectsOfTypeAll<T>();
        return shapes.Length > 0 ? shapes[0] : null;
    }

    private void Update()
    {
        // Klawisz TAB chowa lub pokazuje panel
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.tabKey.wasPressedThisFrame)
        {
            isVisible = !isVisible;
        }
    }

    private void OnGUI()
    {
        if (!isVisible) return;

        // Lekko mniejsza skala, żeby panel nie zajmował całego zmaksymalizowanego okna
        float scale = Mathf.Min(Screen.width / referenceResolution.x,
                                Screen.height / referenceResolution.y) * userScale * 0.9f;
        guiScale = scale;

        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        float virtualWidth = Screen.width / scale;
        float virtualHeight = Screen.height / scale;
        float maxWindowHeight = Mathf.Max(220f, virtualHeight - WindowMargin * 2f);
        windowRect.height = maxWindowHeight;
        windowRect.width = WindowWidth;

        HandleScrollWheel();

        GUI.backgroundColor = new Color(0.1f, 0.12f, 0.15f, 0.95f);
        windowRect = GUILayout.Window(0, windowRect, DrawControlPanelWindow,
            "<b>Panel Kontrolny Symulacji (TAB)</b>",
            GUILayout.Width(WindowWidth), GUILayout.Height(maxWindowHeight));

        windowRect.x = Mathf.Clamp(windowRect.x, 0f, Mathf.Max(0f, virtualWidth - windowRect.width));
        windowRect.y = Mathf.Clamp(windowRect.y, 0f, Mathf.Max(0f, virtualHeight - windowRect.height));

        GUI.matrix = previousMatrix;
    }

    private void HandleScrollWheel()
    {
        Event currentEvent = Event.current;
        if (currentEvent.type != EventType.ScrollWheel) return;
        if (!windowRect.Contains(currentEvent.mousePosition)) return;

        scrollPosition.y += currentEvent.delta.y * 20f;
        currentEvent.Use();
    }

    public bool IsPointerOverWindow(Vector2 screenPosition)
    {
        if (!isVisible) return false;

        Vector2 guiPoint = new Vector2(screenPosition.x, Screen.height - screenPosition.y) / guiScale;
        return windowRect.Contains(guiPoint);
    }

    private void DrawControlPanelWindow(int windowID)
    {
        scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
        GUILayout.Space(8);

        // --- SEKCJA 1: STAN MAGA ---
        GUILayout.Label("<color=#FFD700><b>STAN MAGA:</b></color>");
        if (mageBrain != null)
        {
            GUILayout.Label($"Ostatnie zaklęcie: <b>{mageBrain.LastCastInfo}</b>");
            GUILayout.Label($"Trafionych celów: <b>{mageBrain.LastTargetCount}</b>");
            GUILayout.Label($"Łączne obrażenia: <b>{mageBrain.LastTotalDamage:F1} pkt</b>");
        }
        else
        {
            GUILayout.Label("<i>Brak referencji do MageBrain</i>");
        }

        GUILayout.Space(8);

        // --- SEKCJA 2: STEROWANIE CZASEM ---
        GUILayout.Label("<color=#00E5FF><b>PARAMETRY CZASOWE:</b></color>");

        if (mageBrain != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Cooldown rzutu: {mageBrain.CastCooldown:F2} s", GUILayout.Width(170));
            mageBrain.CastCooldown = GUILayout.HorizontalSlider(mageBrain.CastCooldown, 0.2f, 4f);
            GUILayout.EndHorizontal();

            mageBrain.AutoCast = GUILayout.Toggle(mageBrain.AutoCast, " Automatyczne rzucanie czarów");

            if (GUILayout.Button("Wymuś rzucenie czaru"))
            {
                mageBrain.CastBestSpell();
            }
        }

        GUILayout.Space(8);

        // --- SEKCJA 3: BALANS ŻYWIOŁÓW (W CZASIE RZECZYWISTYM) ---
        GUILayout.Label("<color=#76FF03><b>BALANS ŻYWIOŁÓW:</b></color>");

        // 1. WODA
        if (waterElement != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Woda (Czas WET): {waterElement.wetDuration:F1} s", GUILayout.Width(170));
            waterElement.wetDuration = GUILayout.HorizontalSlider(waterElement.wetDuration, 1f, 10f);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label($"Woda (Bazowy Dmg): {waterElement.baseDamage:F0}", GUILayout.Width(170));
            waterElement.baseDamage = GUILayout.HorizontalSlider(waterElement.baseDamage, 5f, 60f);
            GUILayout.EndHorizontal();
        }

        // 2. ZIEMIA
        if (earthElement != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Ziemia (Bonus WET): +{earthElement.earthWetBonus * 100:F0}%", GUILayout.Width(170));
            earthElement.earthWetBonus = GUILayout.HorizontalSlider(earthElement.earthWetBonus, 0.2f, 2.0f);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label($"Ziemia (Bazowy Dmg): {earthElement.baseDamage:F0}", GUILayout.Width(170));
            earthElement.baseDamage = GUILayout.HorizontalSlider(earthElement.baseDamage, 5f, 60f);
            GUILayout.EndHorizontal();
        }

        // 3. OGIEŃ
        if (fireElement != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Ogień (Kara WET): -{fireElement.fireWetPenalty * 100:F0}%", GUILayout.Width(170));
            fireElement.fireWetPenalty = GUILayout.HorizontalSlider(fireElement.fireWetPenalty, 0.1f, 0.9f);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label($"Ogień (Bazowy Dmg): {fireElement.baseDamage:F0}", GUILayout.Width(170));
            fireElement.baseDamage = GUILayout.HorizontalSlider(fireElement.baseDamage, 5f, 60f);
            GUILayout.EndHorizontal();
        }

        // 4. POWIETRZE (Osusza + bazowy dmg)
        if (airElement != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Powietrze (Bazowy Dmg): {airElement.baseDamage:F0}", GUILayout.Width(170));
            airElement.baseDamage = GUILayout.HorizontalSlider(airElement.baseDamage, 5f, 60f);
            GUILayout.EndHorizontal();
            GUILayout.Label("<color=#CCCCCC><i>(Powietrze natychmiastowo zdejmuje stan WET)</i></color>");
        }

        GUILayout.Space(10);

        // --- SEKCJA: KSZTAŁTY ZAKLĘĆ ---
        GUILayout.Label("<color=#CE93D8><b>KSZTAŁTY ZAKLĘĆ:</b></color>");

        // STOŻEK
        if (coneShape != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Stożek (Zasięg): {coneShape.range:F1}", GUILayout.Width(170));
            coneShape.range = GUILayout.HorizontalSlider(coneShape.range, 2f, 15f);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label($"Stożek (Kąt): {coneShape.coneAngle:F0}°", GUILayout.Width(170));
            coneShape.coneAngle = GUILayout.HorizontalSlider(coneShape.coneAngle, 10f, 180f);
            GUILayout.EndHorizontal();
        }
        else
        {
            GUILayout.Label("<i>Brak kształtu stożka</i>");
        }

        // OKRĄG
        if (ringShape != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Okrąg (Zewn. promień): {ringShape.range:F1}", GUILayout.Width(170));
            ringShape.range = GUILayout.HorizontalSlider(ringShape.range, 1f, 12f);
            GUILayout.EndHorizontal();

            if (ringShape.innerRadius > ringShape.range - 0.2f)
            {
                ringShape.innerRadius = Mathf.Max(0f, ringShape.range - 0.2f);
            }

            GUILayout.BeginHorizontal();
            GUILayout.Label($"Okrąg (Wewn. promień): {ringShape.innerRadius:F1}", GUILayout.Width(170));
            ringShape.innerRadius = GUILayout.HorizontalSlider(ringShape.innerRadius, 0f, Mathf.Max(0.2f, ringShape.range - 0.2f));
            GUILayout.EndHorizontal();
        }
        else
        {
            GUILayout.Label("<i>Brak kształtu okręgu</i>");
        }

        GUILayout.Space(10);

        // --- SEKCJA 4: PRZECIWNICY ---
        GUILayout.Label("<color=#FF8A65><b>PRZECIWNICY:</b></color>");
        if (enemySpawner != null)
        {
            GUILayout.Label($"Dodanych przeciwników: <b>{enemySpawner.SpawnedCount}</b>");

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Dodaj przeciwnika")) enemySpawner.SpawnEnemy();
            if (GUILayout.Button("Dodaj 5"))
            {
                for (int i = 0; i < 5; i++) enemySpawner.SpawnEnemy();
            }
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Usuń dodanych przeciwników")) enemySpawner.ClearSpawned();

            string placementLabel = enemySpawner.PlacementMode
                ? "LPM: dodaj | PPM: usuń | Esc: wyłącz"
                : "Dodawaj / usuwaj przeciwników myszką";
            enemySpawner.PlacementMode = GUILayout.Toggle(enemySpawner.PlacementMode, placementLabel, "Button");
        }
        else
        {
            GUILayout.Label("<i>Brak EnemySpawner na scenie</i>");
        }

        GUILayout.Space(10);

        // --- SEKCJA 5: RESET ---
        GUI.backgroundColor = new Color(0.9f, 0.2f, 0.2f, 1f);
        if (GUILayout.Button("<b>Zresetuj Manekiny (Klawisz R)</b>", GUILayout.Height(30)))
        {
            if (simManager != null)
            {
                simManager.ResetSimulation();
            }
        }

        GUILayout.EndScrollView();
        GUI.DragWindow();
    }
}