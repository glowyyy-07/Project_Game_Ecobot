
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private EcoBotGameManager gameManager;

    [Header("Power-Up Spawn Points")]
    [SerializeField] private Transform[] powerUpSpawnPoints;

    [Header("Power-Up Prefabs")]
    [SerializeField] private GameObject[] powerUpPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private float firstSpawnTime = 15f;
    [SerializeField] private float minSpawnInterval = 15f;
    [SerializeField] private float maxSpawnInterval = 25f;
    [SerializeField] private int maxActivePowerUps = 2;
    [SerializeField] private float retryDelay = 1f;

    [Header("Power-Up Manager")]
    [SerializeField] private PowerUpManager powerUpManager;

    private readonly Dictionary<Transform, GameObject> occupiedPoints =
        new Dictionary<Transform, GameObject>();

    private bool isSpawning;

    private void Start()
    {
        if (gameManager == null)
        {
            Debug.LogError(
                "PowerUpSpawner: GameManager belum dihubungkan!"
            );
            enabled = false;
            return;
        }

        if (!HasValidPoint(powerUpSpawnPoints))
        {
            Debug.LogError(
                "PowerUpSpawner: Belum ada Spawn Point yang valid!"
            );
            enabled = false;
            return;
        }

        if (!HasValidPrefab(powerUpPrefabs))
        {
            Debug.LogError(
                "PowerUpSpawner: Belum ada Prefab Power-Up yang valid!"
            );
            enabled = false;
            return;
        }

        firstSpawnTime = Mathf.Max(0f, firstSpawnTime);
        minSpawnInterval = Mathf.Max(0.1f, minSpawnInterval);
        maxSpawnInterval = Mathf.Max(
            minSpawnInterval, maxSpawnInterval
        );
        maxActivePowerUps = Mathf.Max(1, maxActivePowerUps);
        retryDelay = Mathf.Max(0.1f, retryDelay);

        isSpawning = true;
        StartCoroutine(SpawnPowerUps());
    }

    private void Update()
    {
        CleanOccupiedPoints();

        if (gameManager.IsGameOver || gameManager.HasWon)
        {
            isSpawning = false;
        }
    }

    private IEnumerator SpawnPowerUps()
    {
        // Menunggu sebelum kemunculan pertama.
        yield return new WaitForSeconds(firstSpawnTime);

        while (CanSpawn())
        {
            CleanOccupiedPoints();

            // Menunggu jika jumlah Power-Up aktif sudah mencapai batas
            // atau semua titik spawn sedang terisi.
            while (CanSpawn() &&
                   (GetActivePowerUpCount() >= maxActivePowerUps ||
                    GetAvailableSpawnPoint() == null))
            {
                yield return new WaitForSeconds(retryDelay);
                CleanOccupiedPoints();
            }

            if (!CanSpawn())
                yield break;

            if (SpawnPowerUp())
            {
                float nextInterval = Random.Range(
                    minSpawnInterval,
                    maxSpawnInterval
                );

                yield return new WaitForSeconds(nextInterval);
            }
            else
            {
                yield return new WaitForSeconds(retryDelay);
            }
        }
    }

    private bool SpawnPowerUp()
    {
        if (!CanSpawn())
            return false;

        CleanOccupiedPoints();

        Transform selectedPoint = GetAvailableSpawnPoint();
        GameObject selectedPrefab = GetRandomValidPrefab();

        if (selectedPoint == null || selectedPrefab == null)
            return false;

        GameObject spawnedPowerUp = Instantiate(
            selectedPrefab,
            selectedPoint.position,
            selectedPoint.rotation
        );

        PowerUpItem powerUpItem =
            spawnedPowerUp.GetComponent<PowerUpItem>();

        if (powerUpItem == null)
        {
            Debug.LogError(
                "Prefab " + selectedPrefab.name +
                " tidak memiliki komponen PowerUpItem!"
            );

            Destroy(spawnedPowerUp);
            return false;
        }

        if (powerUpManager == null)
        {
            Debug.LogError(
                "PowerUpSpawner: PowerUpManager belum dihubungkan!"
            );

            Destroy(spawnedPowerUp);
            return false;
        }

        powerUpItem.Initialize(powerUpManager);

        occupiedPoints[selectedPoint] = spawnedPowerUp;

        Debug.Log(
            "Power-Up " + spawnedPowerUp.name +
            " muncul di " + selectedPoint.name + "."
        );

        return true;
    }

    private Transform GetAvailableSpawnPoint()
    {
        List<Transform> availablePoints = new List<Transform>();

        if (powerUpSpawnPoints == null)
            return null;

        foreach (Transform point in powerUpSpawnPoints)
        {
            if (point == null)
                continue;

            if (!occupiedPoints.ContainsKey(point))
                availablePoints.Add(point);
        }

        if (availablePoints.Count == 0)
            return null;

        return availablePoints[
            Random.Range(0, availablePoints.Count)
        ];
    }

    private GameObject GetRandomValidPrefab()
    {
        List<GameObject> validPrefabs = new List<GameObject>();

        if (powerUpPrefabs == null)
            return null;

        foreach (GameObject prefab in powerUpPrefabs)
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

    private void CleanOccupiedPoints()
    {
        List<Transform> pointsToRemove = new List<Transform>();

        foreach (KeyValuePair<Transform, GameObject> entry
                 in occupiedPoints)
        {
            GameObject powerUp = entry.Value;

            if (entry.Key == null ||
                powerUp == null ||
                !powerUp.activeInHierarchy)
            {
                pointsToRemove.Add(entry.Key);
            }
        }

        foreach (Transform point in pointsToRemove)
        {
            occupiedPoints.Remove(point);
        }
    }

    private int GetActivePowerUpCount()
    {
        int count = 0;

        foreach (GameObject powerUp in occupiedPoints.Values)
        {
            if (powerUp != null && powerUp.activeInHierarchy)
                count++;
        }

        return count;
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

    private bool CanSpawn()
    {
        return isSpawning &&
               gameManager != null &&
               !gameManager.IsGameOver &&
               !gameManager.HasWon;
    }
}
