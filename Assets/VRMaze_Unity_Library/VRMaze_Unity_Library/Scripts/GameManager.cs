using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using Debug = UnityEngine.Debug;

/// <summary>
/// Central controller for the VR Maze exercise.
/// Handles score, timer, reset, random NavMesh spawning, win/lose state and UI text.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private NavMeshAgent playerAgent;
    [SerializeField] private Transform spawnPoint;

    [Header("Pickups")]
    [SerializeField] private Transform pickupsRoot;
    [SerializeField] private Collectable collectablePrefab;
    [SerializeField, Min(0)] private int nPickups = 8;
    [SerializeField] private float pickupHeightOffset = 1.4f;
    [SerializeField] private float minPickupDistance = 1.5f;

    [Header("Enemies")]
    [SerializeField] private Transform enemiesRoot;
    [SerializeField] private EnemyController enemyPrefab;
    [SerializeField, Min(0)] private int nEnemies = 3;
    [SerializeField] private float enemyHeightOffset = 0.0f;
    [SerializeField] private float minEnemyDistanceFromPlayer = 4.0f;

    [Header("UI")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private GameObject frontMenu;
    [SerializeField] private HealthBarController healthBar;

    [Header("Settings")]
    [SerializeField] private int maxSpawnAttempts = 120;

    private readonly Stopwatch stopwatch = new Stopwatch();
    private NavMeshTriangulation navMeshData;
    private int score;
    private int generatedPickups;
    private bool gameRunning;

    public bool GameRunning => gameRunning;
    public Transform Player => player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        navMeshData = NavMesh.CalculateTriangulation();
        ResetGame();
    }

    private void FixedUpdate()
    {
        if (!gameRunning) return;
        UpdateHud();
    }

    public void ResetGame()
    {
        score = 0;
        generatedPickups = 0;
        gameRunning = true;
        stopwatch.Restart();

        SetMessage(string.Empty);
        CloseMenu();
        ResetPlayerPosition();
        ClearChildren(pickupsRoot);
        ClearChildren(enemiesRoot);
        SpawnPickups();
        SpawnEnemies();

        if (healthBar != null)
        {
            healthBar.ResetHealth();
        }

        UpdateHud();
    }

    public void AddScore(int amount = 1)
    {
        if (!gameRunning) return;

        score += amount;
        UpdateHud();

        if (generatedPickups > 0 && score >= generatedPickups)
        {
            SetMessage("All pickups collected. Find the exit!");
        }
    }

    public void ExitReached()
    {
        if (!gameRunning) return;
        StopGame($"Exit reached!\nTime: {FormatTime()}\nScore: {score}/{generatedPickups}");
    }

    public void PlayerHit()
    {
        if (!gameRunning || healthBar == null) return;

        bool stillAlive = healthBar.TakeDamage();
        if (!stillAlive)
        {
            StopGame($"Game over!\nTime: {FormatTime()}\nScore: {score}/{generatedPickups}");
        }
    }

    public void StopGame(string message)
    {
        gameRunning = false;
        stopwatch.Stop();
        SetMessage(message);

        SetChildrenActive(pickupsRoot, false);
        SetChildrenActive(enemiesRoot, false);
    }

    public void OpenMenu()
    {
        if (frontMenu != null)
        {
            frontMenu.SetActive(true);
        }
    }

    public void CloseMenu()
    {
        if (frontMenu != null)
        {
            frontMenu.SetActive(false);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public Vector3 GetRandomLocation(float yOffset = 0f)
    {
        if (navMeshData.vertices == null || navMeshData.vertices.Length == 0 || navMeshData.indices.Length < 3)
        {
            Debug.LogWarning("NavMesh is empty. Bake the NavMesh before spawning objects.");
            return spawnPoint != null ? spawnPoint.position : Vector3.zero;
        }

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            int triangleStart = Random.Range(0, navMeshData.indices.Length / 3) * 3;
            Vector3 a = navMeshData.vertices[navMeshData.indices[triangleStart]];
            Vector3 b = navMeshData.vertices[navMeshData.indices[triangleStart + 1]];
            Vector3 c = navMeshData.vertices[navMeshData.indices[triangleStart + 2]];

            Vector3 centroid = (a + b + c) / 3f;
            if (NavMesh.SamplePosition(centroid, out NavMeshHit hit, 3.0f, NavMesh.AllAreas))
            {
                Vector3 position = hit.position;
                position.y += yOffset;
                return position;
            }
        }

        return spawnPoint != null ? spawnPoint.position : Vector3.zero;
    }

    private void SpawnPickups()
    {
        if (collectablePrefab == null || pickupsRoot == null) return;

        List<Vector3> usedPositions = new List<Vector3>();
        int attempts = 0;

        while (generatedPickups < nPickups && attempts < maxSpawnAttempts * Mathf.Max(1, nPickups))
        {
            attempts++;
            Vector3 position = GetRandomLocation(pickupHeightOffset);

            if (!IsFarEnough(position, usedPositions, minPickupDistance)) continue;

            Collectable pickup = Instantiate(collectablePrefab, position, Quaternion.identity, pickupsRoot);
            pickup.SetPlayer(player);
            generatedPickups++;
            usedPositions.Add(position);
        }
    }

    private void SpawnEnemies()
    {
        if (enemyPrefab == null || enemiesRoot == null) return;

        for (int i = 0; i < nEnemies; i++)
        {
            Vector3 position = GetRandomLocation(enemyHeightOffset);
            if (player != null && Vector3.Distance(position, player.position) < minEnemyDistanceFromPlayer)
            {
                position = GetRandomLocation(enemyHeightOffset);
            }

            EnemyController enemy = Instantiate(enemyPrefab, position, Quaternion.identity, enemiesRoot);
            enemy.SetPlayer(player);
        }
    }

    private void ResetPlayerPosition()
    {
        if (player == null || spawnPoint == null) return;

        if (playerAgent != null)
        {
            playerAgent.isStopped = true;
            playerAgent.enabled = false;
        }

        Vector3 newPosition = player.position;
        newPosition.x = spawnPoint.position.x;
        newPosition.z = spawnPoint.position.z;
        player.position = newPosition;

        if (playerAgent != null)
        {
            playerAgent.enabled = true;
            playerAgent.Warp(player.position);
            playerAgent.isStopped = false;
        }
    }

    private static void ClearChildren(Transform root)
    {
        if (root == null) return;

        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Destroy(root.GetChild(i).gameObject);
        }
    }

    private static void SetChildrenActive(Transform root, bool active)
    {
        if (root == null) return;

        foreach (Transform child in root)
        {
            child.gameObject.SetActive(active);
        }
    }

    private static bool IsFarEnough(Vector3 position, List<Vector3> usedPositions, float minDistance)
    {
        foreach (Vector3 used in usedPositions)
        {
            if (Vector3.Distance(position, used) < minDistance) return false;
        }
        return true;
    }

    private void UpdateHud()
    {
        if (timeText != null) timeText.text = $"Time {FormatTime()}";
        if (scoreText != null) scoreText.text = $"Score {score}/{generatedPickups}";
    }

    private string FormatTime()
    {
        return stopwatch.Elapsed.ToString(@"mm\:ss");
    }

    private void SetMessage(string message)
    {
        if (messageText != null) messageText.text = message;
    }
}
