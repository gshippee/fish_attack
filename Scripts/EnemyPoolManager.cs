using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPoolManager : MonoBehaviour
{
    public static EnemyPoolManager Instance;

    public GameObject enemyPrefab; // Assign this in the inspector
    public int poolSize = 10; // How many objects you want to pool
    public Sprite[] enemySprites; // Array of sprites to choose from
    public float minSpeed = 1.2f; // Minimum speed of the enemy
    public float maxSpeed = 1.8f; // Maximum speed of the enemy

    private Queue<GameObject> pool = new Queue<GameObject>();
    public Coroutine spawnRoutine;
    public List<GameObject> spawnedEnemies;

    /// Initializes the EnemyFishPoolManager singleton instance and object pool on startup.
    private void Awake()
    {
        Instance = this;
        InitializePool();
    }

    /// Starts spawning enemies by starting the SpawnEnemyRoutine coroutine when the EnemyPoolManager component activates.
    private void Start()
    {
        spawnRoutine = StartCoroutine(SpawnEnemyRoutine());
    }

    /// Stops spawning enemies by stopping the spawn coroutine, deactivating all spawned enemies, and logging messages.
    public void Stop()
    {
        Debug.Log("Stopping the enemy pool");
        if (spawnRoutine != null)
        {
            Debug.Log("Stopped");
            foreach (GameObject enemy in spawnedEnemies)
            {
                enemy.SetActive(false);
            }
            StopCoroutine(spawnRoutine);
        }
    }

    /// Adds a new dead fish instance to the object pool.
    /// Instantiates a new GameObject from the prefab.
    /// Sets the new instance inactive and adds it to the queue.
    /// Returns the new instance.
    GameObject AddNewInstanceToPool()
    {
        var enemyInstance = Instantiate(enemyPrefab);
        enemyInstance.SetActive(false);
        pool.Enqueue(enemyInstance);
        return enemyInstance;
    }
    /// Initializes the object pool by instantiating 
    /// initialPoolSize number of enemy fish instances
    /// and adding them to the pool queue.
    void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            AddNewInstanceToPool();
        }
    }
    /// Gets a dead fish instance from the object pool.
    /// Checks if pool is empty, gives warning if is.
    /// Sets position and activates instance before returning.
    public GameObject GetFromPool()
    {
        if (pool.Count > 0)
        {
            var instance = pool.Dequeue();
            instance.SetActive(true);
            spawnedEnemies.Add(instance);
            return instance;
        }
        else
        {
            // Log a message to know that the pool has run out and maybe consider increasing the pool size
            Debug.LogWarning("Pool is empty! Consider increasing the pool size.");
            return null;
        }
    }

    /// Returns the given game object instance to the object pool.
    /// Sets the instance to inactive and adds it back to the queue.
    public void ReturnToPool(GameObject instance)
    {
        instance.SetActive(false);
        pool.Enqueue(instance);
    }

    /// Gets a random spawn position for an enemy instance.
    /// Chooses a random x position just off screen left or right.
    /// Chooses a random y position within the viewport bounds.
    /// Converts the viewport position to world position and returns it.
    private Vector2 GetRandomSpawnPosition()
    {
        float xPosition, yPosition;

        // Randomly choose left or right spawn
        if (Random.value < 0.5f)
        {
            xPosition = -0.1f; // Just off-screen to the left
        }
        else
        {
            xPosition = 1.1f; // Just off-screen to the right
        }

        // Get a random y position within the viewport
        yPosition = Random.Range(0.1f, 0.9f); // Avoid spawning too close to the top or bottom

        // Convert viewport position to world position
        Vector2 spawnPosition = Camera.main.ViewportToWorldPoint(new Vector2(xPosition, yPosition));
        return spawnPosition;
    }

    /// Spawns enemies repeatedly at random intervals and positions. 
    /// Each spawned enemy is configured with random speed and sprite.
    IEnumerator SpawnEnemyRoutine()
    {
        while (true) // Infinite loop to keep spawning enemies
        {
            yield return new WaitForSeconds(Random.Range(0f, 3f)); // Wait for a random time interval between 2 and 5 seconds

            var enemyInstance = GetFromPool();
            if (enemyInstance != null)
            {
                enemyInstance.transform.position = GetRandomSpawnPosition();

                //Set a random speed
                var enemyMovement = enemyInstance.GetComponent<EnemyMovement>(); // Assuming you have an EnemyMovement script
                if (enemyMovement != null)
                {
                    enemyMovement.SetSpeed(Random.Range(minSpeed, maxSpeed));
                }
                // Set a random sprite
                var enemySpriteRenderer = enemyInstance.GetComponent<SpriteRenderer>(); // Assuming the enemy prefab has a SpriteRenderer
                if (enemySpriteRenderer != null && enemySprites.Length > 0)
                {
                    enemySpriteRenderer.sprite = enemySprites[Random.Range(0, enemySprites.Length)];
                }

            }
        }
    }
}
