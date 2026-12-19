using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemySpawner : MonoBehaviour
{
    [Header("Przeciwnik")]
    [SerializeField] private TargetDummy enemyPrefab;
    [SerializeField] private Transform enemiesParent;
    [SerializeField] private int maxSpawned = 30;

    [Header("Obszar odradzania")]
    [SerializeField] private Vector3 areaCenter = Vector3.zero;
    [SerializeField] private Vector2 areaSize = new Vector2(26f, 26f);
    [SerializeField] private float spawnHeight = 1f;
    [SerializeField] private float minDistanceFromMage = 3f;

    [Header("Kolizje")]
    [Tooltip("Warstwy, z którymi nowy przeciwnik nie może się nakładać (ustaw: Enemy)")]
    [SerializeField] private LayerMask blockingLayers;
    [SerializeField] private float freeSpaceRadius = 0.8f;
    [SerializeField] private int maxAttempts = 20;

    [Header("Stawianie myszką")]
    [Tooltip("Warstwy podłogi, w którą trafia kliknięcie (ustaw: Default)")]
    [SerializeField] private LayerMask groundLayers = 1;
    [SerializeField] private float maxClickDistance = 200f;

    private SimulationManager simManager;
    private AutoDummyUI healthBarBuilder;
    private MageBrain mage;
    private RuntimeDebugUI debugUI;
    private Camera mainCamera;
    private readonly List<TargetDummy> spawned = new List<TargetDummy>();
    private int spawnCounter;

    public bool PlacementMode { get; set; }

    public int SpawnedCount
    {
        get
        {
            spawned.RemoveAll(d => d == null);
            return spawned.Count;
        }
    }

    private void Awake()
    {
        simManager = FindFirstObjectByType<SimulationManager>();
        healthBarBuilder = FindFirstObjectByType<AutoDummyUI>();
        mage = FindFirstObjectByType<MageBrain>();
        debugUI = FindFirstObjectByType<RuntimeDebugUI>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!PlacementMode) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            PlacementMode = false;
            return;
        }

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        bool leftClick = mouse.leftButton.wasPressedThisFrame;
        bool rightClick = mouse.rightButton.wasPressedThisFrame;
        if (!leftClick && !rightClick) return;

        Vector2 screenPosition = mouse.position.ReadValue();
        if (debugUI != null && debugUI.IsPointerOverWindow(screenPosition)) return;

        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(screenPosition);

        if (leftClick)
        {
            if (Physics.Raycast(ray, out RaycastHit groundHit, maxClickDistance, groundLayers))
            {
                SpawnEnemyAt(groundHit.point);
            }
        }
        else if (rightClick)
        {
            if (Physics.Raycast(ray, out RaycastHit enemyHit, maxClickDistance, blockingLayers))
            {
                RemoveEnemy(enemyHit.collider.GetComponentInParent<TargetDummy>());
            }
        }
    }

    public TargetDummy SpawnEnemy()
    {
        if (!TryFindSpawnPosition(out Vector3 position))
        {
            Debug.LogWarning("[EnemySpawner] Brak wolnego miejsca na planszy.");
            return null;
        }

        return CreateEnemy(position);
    }

    public TargetDummy SpawnEnemyAt(Vector3 groundPoint)
    {
        Vector3 position = groundPoint + Vector3.up * spawnHeight;

        if (Physics.CheckSphere(position, freeSpaceRadius, blockingLayers))
        {
            Debug.LogWarning("[EnemySpawner] To miejsce jest zajęte.");
            return null;
        }

        return CreateEnemy(position);
    }

    public void RemoveEnemy(TargetDummy dummy)
    {
        if (dummy == null) return;

        spawned.Remove(dummy);
        Destroy(dummy.gameObject);
    }

    public void ClearSpawned()
    {
        foreach (var dummy in spawned)
        {
            if (dummy != null) Destroy(dummy.gameObject);
        }
        spawned.Clear();
    }

    private TargetDummy CreateEnemy(Vector3 position)
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("[EnemySpawner] Nie przypisano prefabu przeciwnika.");
            return null;
        }

        if (SpawnedCount >= maxSpawned) return null;

        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        TargetDummy dummy = Instantiate(enemyPrefab, position, rotation, enemiesParent);
        dummy.name = $"Dummy_Spawned_{++spawnCounter}";
        spawned.Add(dummy);

        if (simManager != null) simManager.RegisterDummy(dummy);
        if (healthBarBuilder != null) healthBarBuilder.SetupUIForDummy(dummy);

        return dummy;
    }

    private bool TryFindSpawnPosition(out Vector3 position)
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            position = areaCenter + new Vector3(
                Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f),
                spawnHeight,
                Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f));

            if (mage != null)
            {
                Vector3 toMage = position - mage.transform.position;
                toMage.y = 0f;
                if (toMage.magnitude < minDistanceFromMage) continue;
            }

            if (!Physics.CheckSphere(position, freeSpaceRadius, blockingLayers))
                return true;
        }

        position = Vector3.zero;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
        Gizmos.DrawWireCube(areaCenter + Vector3.up * spawnHeight, new Vector3(areaSize.x, 0.1f, areaSize.y));
    }
}