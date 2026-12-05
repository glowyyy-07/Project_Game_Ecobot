
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private EcoBotGameManager gameManager;

    [Header("Organic Spawn Points")]
    [SerializeField] private Transform[] organicSpawnPoints;

    [Header("Non-Organic Spawn Points")]
    [SerializeField] private Transform[] nonOrganicSpawnPoints;

    [Header("B3 Spawn Points")]
    [SerializeField] private Transform[] b3SpawnPoints;

    [Header("Organic Trash")]
    [SerializeField] private GameObject[] organicPrefabs;
    [SerializeField] private float organicStartTime = 0f;
    [SerializeField] private float organicInterval = 12f;
    [SerializeField] private int organicInitialCount = 10;

    [Header("Non-Organic Trash")]
    [SerializeField] private GameObject[] nonOrganicPrefabs;
    [SerializeField] private float nonOrganicStartTime = 4f;
    [SerializeField] private float nonOrganicInterval = 11.6f;
    [SerializeField] private int nonOrganicInitialCount = 10;

    [Header("B3 Trash")]
    [SerializeField] private GameObject[] b3Prefabs;
    [SerializeField] private float b3StartTime = 60f;
    [SerializeField] private float b3Interval = 6f;
    [SerializeField] private int b3InitialCount = 10;

    [Header("Spawn Settings")]
    [SerializeField] private int maxActiveTrash = 8;
    [SerializeField] private float retryDelay = 1f;

    // Mencatat objek yang menempati setiap Spawn Point.
    private readonly Dictionary<Transform, GameObject> occupiedPoints =
        new Dictionary<Transform, GameObject>();

    private float sessionStartTime;
    private bool isSpawning;

    private void Start()
    {
        if (gameManager == null)
        {
            Debug.LogError(
                "TrashSpawner: GameManager belum dihubungkan!"
            );
            enabled = false;
            return;
        }

        if (!HasValidPoint(organicSpawnPoints) ||
            !HasValidPoint(nonOrganicSpawnPoints) ||
            !HasValidPoint(b3SpawnPoints))
        {
            Debug.LogError(
                "TrashSpawner: Pastikan ketiga kelompok Spawn Point " +
                "memiliki setidaknya satu titik yang valid."
            );
            enabled = false;
            return;
        }

        if (maxActiveTrash <= 0)
        {
            Debug.LogError(
                "TrashSpawner: Max Active Trash harus lebih dari 0."
            );
            enabled = false;
            return;
        }

        retryDelay = Mathf.Max(0.1f, retryDelay);

        sessionStartTime = Time.time;
        isSpawning = true;

        StartCoroutine(SpawnCategory(
            organicPrefabs,
            organicSpawnPoints,
            organicStartTime,
            organicInterval,
            organicInitialCount,
            "Organik"
        ));

        StartCoroutine(SpawnCategory(
            nonOrganicPrefabs,
            nonOrganicSpawnPoints,
            nonOrganicStartTime,
            nonOrganicInterval,
            nonOrganicInitialCount,
            "Non-Organik"
        ));

        StartCoroutine(SpawnCategory(
            b3Prefabs,
            b3SpawnPoints,
            b3StartTime,
            b3Interval,
            b3InitialCount,
            "B3"
        ));
    }

    private void Update()
    {
        CleanOccupiedPoints();

        if (gameManager.IsGameOver || gameManager.HasWon)
        {
            isSpawning = false;
        }
    }

    private IEnumerator SpawnCategory(
        GameObject[] prefabs,
        Transform[] categoryPoints,
        float startTime,
        float interval,
        int initialCount,
        string categoryName
    )
    {
        // Menunggu waktu mulai kategori.
        while (Time.time - sessionStartTime < startTime)
        {
            if (!CanSpawn())
                yield break;

            yield return null;
        }

        if (!HasValidPrefab(prefabs))
        {
            Debug.LogWarning(
                "TrashSpawner: Prefab " + categoryName +
                " belum diisi."
            );
            yield break;
        }

        int spawnedCount = 0;

        // Gelombang awal.
        while (spawnedCount < initialCount)
        {
            if (!CanSpawn())
                yield break;

            while (GetActiveTrashCount() >= maxActiveTrash ||
                   GetAvailableSpawnPoint(categoryPoints) == null)
            {
                if (!CanSpawn())
                    yield break;

                yield return new WaitForSeconds(retryDelay);
                CleanOccupiedPoints();
            }

            if (SpawnTrash(prefabs, categoryPoints, categoryName))
            {
                spawnedCount++;

                Debug.Log(
                    categoryName + " awal: " +
                    spawnedCount + "/" + initialCount
                );

                yield return new WaitForSeconds(interval);
            }
            else
            {
                yield return new WaitForSeconds(retryDelay);
            }
        }

        // Spawn berulang setelah gelombang awal.
        while (CanSpawn())
        {
            while (GetActiveTrashCount() >= maxActiveTrash ||
                   GetAvailableSpawnPoint(categoryPoints) == null)
            {
                if (!CanSpawn())
                    yield break;

                yield return new WaitForSeconds(retryDelay);
                CleanOccupiedPoints();
            }

            if (SpawnTrash(prefabs, categoryPoints, categoryName))
            {
                yield return new WaitForSeconds(interval);
            }
            else
            {
                yield return new WaitForSeconds(retryDelay);
            }
        }
    }

    private bool SpawnTrash(
        GameObject[] prefabs,
        Transform[] categoryPoints,
        string categoryName
    )
    {
        if (!CanSpawn())
            return false;

        CleanOccupiedPoints();

        Transform selectedPoint =
            GetAvailableSpawnPoint(categoryPoints);

        if (selectedPoint == null)
            return false;

        GameObject selectedPrefab = GetRandomValidPrefab(prefabs);

        if (selectedPrefab == null)
            return false;

        GameObject spawnedTrash = Instantiate(
            selectedPrefab,
            selectedPoint.position,
            selectedPoint.rotation
        );

        occupiedPoints[selectedPoint] = spawnedTrash;

        Debug.Log(
            categoryName + " muncul di " +
            selectedPoint.name + "."
        );

        return true;
    }

    private Transform GetAvailableSpawnPoint(Transform[] categoryPoints)
    {
        List<Transform> availablePoints = new List<Transform>();

        if (categoryPoints == null)
            return null;

        foreach (Transform point in categoryPoints)
        {
            if (point == null)
                continue;

            if (!occupiedPoints.ContainsKey(point))
            {
                availablePoints.Add(point);
            }
        }

        if (availablePoints.Count == 0)
            return null;

        return availablePoints[
            Random.Range(0, availablePoints.Count)
        ];
    }

    private void CleanOccupiedPoints()
    {
        List<Transform> pointsToRemove = new List<Transform>();

        foreach (KeyValuePair<Transform, GameObject> entry
                 in occupiedPoints)
        {
            GameObject trash = entry.Value;

            if (entry.Key == null ||
                trash == null ||
                !trash.activeInHierarchy)
            {
                pointsToRemove.Add(entry.Key);
            }
        }

        foreach (Transform point in pointsToRemove)
        {
            occupiedPoints.Remove(point);
        }
    }

    private int GetActiveTrashCount()
    {
        int count = 0;

        foreach (GameObject trash in occupiedPoints.Values)
        {
            if (trash != null && trash.activeInHierarchy)
                count++;
        }

        return count;
    }

    private GameObject GetRandomValidPrefab(GameObject[] prefabs)
    {
        List<GameObject> validPrefabs = new List<GameObject>();

        if (prefabs == null)
            return null;

        foreach (GameObject prefab in prefabs)
        {
            if (prefab != null)
                validPrefabs.Add(prefab);
        }

        if (validPrefabs.Count == 0)
            return null;

        return validPrefabs[
            Random.Range(0, validPrefabs.Count)
        ];
    }

    private bool HasValidPrefab(GameObject[] prefabs)
    {
        if (prefabs == null)
            return false;

        foreach (GameObject prefab in prefabs)
        {
            if (prefab != null)
                return true;
        }

        return false;
    }

    private bool HasValidPoint(Transform[] points)
    {
        if (points == null)
            return false;

        foreach (Transform point in points)
        {
            if (point != null)
                return true;
        }

        return false;
    }

    private bool CanSpawn()
    {
        return isSpawning &&
               gameManager != null &&
               !gameManager.IsGameOver &&
               !gameManager.HasWon;
    }
}
