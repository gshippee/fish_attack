
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Manages an object pool for dead fish GameObjects. 
/// Inherits from MonoBehaviour.
public class DeadFishPoolManager : MonoBehaviour
{
    public static DeadFishPoolManager Instance;

    public GameObject deadFishPrefab;
    public int initialPoolSize = 20;

    private Queue<GameObject> pool = new Queue<GameObject>();

    /// Initializes the DeadFishPoolManager singleton instance and object pool on startup.
    private void Awake()
    {
        Instance = this;
        InitializePool();
    }

    /// Initializes the object pool by instantiating 
    /// initialPoolSize number of dead fish instances
    /// and adding them to the pool queue.
    void InitializePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            AddNewInstanceToPool();
        }
    }

    /// Adds a new dead fish instance to the object pool.
    /// Instantiates a new GameObject from the prefab.
    /// Sets the new instance inactive and adds it to the queue.
    /// Returns the new instance.
    GameObject AddNewInstanceToPool()
    {
        var deadFishInstance = Instantiate(deadFishPrefab);
        deadFishInstance.SetActive(false);
        pool.Enqueue(deadFishInstance);
        return deadFishInstance;
    }

    /// Gets a dead fish instance from the object pool.
    /// Checks if pool is empty, instantiates new instance if needed.
    /// Sets position and activates instance before returning.
    public GameObject GetFromPool(Vector3 position)
    {
        if (pool.Count == 0)
        {
            AddNewInstanceToPool();
        }

        var instance = pool.Dequeue();
        instance.transform.position = position;
        instance.SetActive(true);
        return instance;
    }

    /// Returns the given game object instance to the object pool.
    /// Sets the instance to inactive and adds it back to the queue.
    public void ReturnToPool(GameObject instance)
    {
        instance.SetActive(false);
        pool.Enqueue(instance);
    }
}
