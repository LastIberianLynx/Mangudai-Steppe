using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeMonkey;
using CodeMonkey.Utils;

public class GameHandler : MonoBehaviour
{
    public Texture2D customCursor;
    public Vector2 hotSpot = Vector2.zero; // Cursor “click point” in pixels (0,0 is top-left)
    public CursorMode cursorMode = CursorMode.Auto;

    [SerializeField] private float spawnInterval = 12f;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-5, -5);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(5, 5);

    [SerializeField] private SnakeManager snakeManager;

    [Header("Enemy Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float enemySpawnInterval = 5f; // Starting spawn interval
    [SerializeField] private float minEnemySpawnInterval = 1f; // Fastest spawn rate
    [SerializeField] private float difficultyIncreaseRate = 0.05f; // Interval decrease per second

    private float enemyTimer = 0f;
    private float timer;
    private float elapsedTime = 0f;

    [Header("Ammo Spawn Settings")]
    [SerializeField] private GameObject arrowsBundlePrefab;  // assign your ArrowsBundle prefab
    [SerializeField] private float arrowsSpawnInterval = 10f; // interval for ammo spawn
    private float arrowsTimer = 0f;

    [Header("Heart Spawn Settings")]
    [SerializeField] private GameObject heartPrefab;  // assign your ArrowsBundle prefab
    [SerializeField] private float heartsSpawnInterval = 30f; // interval for ammo spawn
    private float heartsTimer = 0f;

    void Start()
    {
        Debug.Log("GameHandler started");
        Vector2 hotSpot = new Vector2(customCursor.width / 2f, customCursor.height / 2f);
        Cursor.SetCursor(customCursor, hotSpot, cursorMode);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        timer += Time.deltaTime;
        enemyTimer += Time.deltaTime;

        // Food spawn
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnFood();
        }

        // Gradually make enemies spawn faster
        enemySpawnInterval = Mathf.Max(minEnemySpawnInterval,
                                       enemySpawnInterval - (difficultyIncreaseRate * Time.deltaTime));

        // Enemy spawn
        if (enemyTimer >= enemySpawnInterval)
        {
            enemyTimer = 0f;
            SpawnEnemy();
        }

        // Ammo spawn timer
        arrowsTimer += Time.deltaTime;
        if (arrowsTimer >= arrowsSpawnInterval)
        {
            arrowsTimer = 0f;
            SpawnArrowsBundle();
        }

        // Ammo spawn timer
        heartsTimer += Time.deltaTime;
        if (heartsTimer >= heartsSpawnInterval)
        {
            heartsTimer = 0f;
            SpawnHeart();
        }
    }

    void SpawnFood()
    {
        Vector2 spawnPos = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        Instantiate(GameAssets.i.foodPrefab, spawnPos, Quaternion.identity);
    }

    void SpawnEnemy()
    {
        float minSafeDistance = 2.0f;
        Vector2 spawnPos;
        int maxAttempts = 20;
        int attempts = 0;
        bool positionValid;

        do
        {
            spawnPos = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );

            positionValid = true;

            foreach (GameObject unit in snakeManager.snakeBody)
            {
                if (Vector2.Distance(spawnPos, unit.transform.position) < minSafeDistance)
                {
                    positionValid = false;
                    break;
                }
            }

            attempts++;

        } while (!positionValid && attempts < maxAttempts);

        if (positionValid)
        {
            GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            Enemy enemyScript = enemyObj.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.Init(snakeManager);
            }
        }
        else
        {
            Debug.LogWarning("Could not find safe spawn position for enemy after " + maxAttempts + " attempts.");
        }
    }

    void SpawnArrowsBundle()
    {
        Vector2 spawnPos = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        Instantiate(arrowsBundlePrefab, spawnPos, Quaternion.identity);
    }

    void SpawnHeart()
    {
        Vector2 spawnPos = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        Instantiate(heartPrefab, spawnPos, Quaternion.identity);
    }

}
