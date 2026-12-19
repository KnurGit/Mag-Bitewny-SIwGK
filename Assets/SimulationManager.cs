using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // <-- 1. Dodaj ten using

public class SimulationManager : MonoBehaviour
{
    [Header("Ustawienia Odradzania")]
    [Tooltip("Czas w sekundach przed zresetowaniem manekin�w po ich pokonaniu")]
    [SerializeField] private float resetDelay = 1.5f;

    private List<TargetDummy> allDummies = new List<TargetDummy>();
    private Coroutine resetCoroutine;

    private void Awake()
    {
        allDummies.AddRange(FindObjectsByType<TargetDummy>(FindObjectsSortMode.None));
    }

    private void OnEnable()
    {
        TargetDummy.OnAnyDummyDied += CheckSimulationStatus;
    }

    private void OnDisable()
    {
        TargetDummy.OnAnyDummyDied -= CheckSimulationStatus;
    }

    private void Update()
    {
        // 2. Obs�uga klawisza R w nowym Input Systemie
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetSimulation();
        }
    }

    private void CheckSimulationStatus()
    {
        bool anyAlive = false;
        foreach (var dummy in allDummies)
        {
            if (dummy != null && dummy.IsAlive)
            {
                anyAlive = true;
                break;
            }
        }

        if (!anyAlive && resetCoroutine == null)
        {
            Debug.Log("<color=green>[SYMULACJA]</color> Wszyscy wrogowie pokonani. Resetowanie za " + resetDelay + " s...");
            resetCoroutine = StartCoroutine(AutoResetRoutine());
        }
    }

    private IEnumerator AutoResetRoutine()
    {
        yield return new WaitForSeconds(resetDelay);
        ResetSimulation();
        resetCoroutine = null;
    }

    [ContextMenu("Reset Simulation")]
    public void ResetSimulation()
    {
        if (resetCoroutine != null)
        {
            StopCoroutine(resetCoroutine);
            resetCoroutine = null;
        }

        foreach (var dummy in allDummies)
        {
            if (dummy != null)
            {
                dummy.ResetState();
            }
        }

        Debug.Log("<color=green>[SYMULACJA]</color> Przywr�cono stan pocz�tkowy manekin�w.");
    }

    public void RegisterDummy(TargetDummy dummy)
    {
        if (dummy != null && !allDummies.Contains(dummy))
            allDummies.Add(dummy);
    }
}