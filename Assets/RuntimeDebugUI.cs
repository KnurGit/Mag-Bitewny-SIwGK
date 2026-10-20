using UnityEngine;

public class RuntimeDebugUI : MonoBehaviour
{
    [Header("Referencje")]
    [SerializeField] private MageBrain mageBrain;
    [SerializeField] private SimulationManager simManager;

    [Header("Modyfikowane Zasoby (Wszystkie 4 ¯ywio³y)")]
    [SerializeField] private ElementDataSO waterElement;
    [SerializeField] private ElementDataSO earthElement;
    [SerializeField] private ElementDataSO fireElement;
    [SerializeField] private ElementDataSO airElement; // <-- Dodany ¿ywio³ Powietrza

    // Pozycja i wymiary okna (zwiêkszona wysokoœæ, by pomieœciæ wszystkie elementy)
    private Rect windowRect = new Rect(20, 20, 340, 560);
    private bool isVisible = true;

    private void Awake()
    {
        if (mageBrain == null) mageBrain = FindFirstObjectByType<MageBrain>();
        if (simManager == null) simManager = FindFirstObjectByType<SimulationManager>();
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

        GUI.backgroundColor = new Color(0.1f, 0.12f, 0.15f, 0.95f);
        windowRect = GUI.Window(0, windowRect, DrawControlPanelWindow, "<b>Panel Kontrolny Symulacji (TAB)</b>");
    }

    private void DrawControlPanelWindow(int windowID)
    {
        GUILayout.Space(8);

        // --- SEKCJA 1: STAN MAGA ---
        GUILayout.Label("<color=#FFD700><b>STAN MAGA:</b></color>");
        if (mageBrain != null)
        {
            GUILayout.Label($"Ostatnie zaklêcie: <b>{mageBrain.LastCastInfo}</b>");
            GUILayout.Label($"Trafionych celów: <b>{mageBrain.LastTargetCount}</b>");
            GUILayout.Label($"£¹czne obra¿enia: <b>{mageBrain.LastTotalDamage:F1} pkt</b>");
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

            if (GUILayout.Button("Wymuœ rzucenie czaru"))
            {
                mageBrain.CastBestSpell();
            }
        }

        GUILayout.Space(8);

        // --- SEKCJA 3: BALANS ¯YWIO£ÓW (W CZASIE RZECZYWISTYM) ---
        GUILayout.Label("<color=#76FF03><b>BALANS ¯YWIO£ÓW:</b></color>");

        // 1. WODA
        if (waterElement != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Woda (Czas WET): {waterElement.wetDuration:F1} s", GUILayout.Width(170));
            waterElement.wetDuration = GUILayout.HorizontalSlider(waterElement.wetDuration, 1f, 10f);
            GUILayout.EndHorizontal();
        }

        // 2. ZIEMIA
        if (earthElement != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Ziemia (Bonus WET): +{earthElement.earthWetBonus * 100:F0}%", GUILayout.Width(170));
            earthElement.earthWetBonus = GUILayout.HorizontalSlider(earthElement.earthWetBonus, 0.2f, 2.0f);
            GUILayout.EndHorizontal();
        }

        // 3. OGIEÑ
        if (fireElement != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Ogieñ (Kara WET): -{fireElement.fireWetPenalty * 100:F0}%", GUILayout.Width(170));
            fireElement.fireWetPenalty = GUILayout.HorizontalSlider(fireElement.fireWetPenalty, 0.1f, 0.9f);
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

        // --- SEKCJA 4: RESET ---
        GUI.backgroundColor = new Color(0.9f, 0.2f, 0.2f, 1f);
        if (GUILayout.Button("<b>Zresetuj Manekiny (Klawisz R)</b>", GUILayout.Height(30)))
        {
            if (simManager != null)
            {
                simManager.ResetSimulation();
            }
        }

        GUI.DragWindow();
    }
}