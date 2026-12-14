using UnityEngine;

[DisallowMultipleComponent]
public sealed class PrefabSpawner2D : MonoBehaviour
{
    private const float MinimumInterval = 0.05f;

    [SerializeField] private GameObject prefab;

    [Tooltip("Optional spawn position and rotation. Defaults to this object's transform.")]
    [SerializeField] private Transform spawnPoint;

    [Min(MinimumInterval)]
    [SerializeField] private float spawnInterval = 3f;

    [Tooltip("Lifetime in game seconds. Set to zero to keep the spawned objects.")]
    [Min(0f)]
    [SerializeField] private float spawnedLifetime = 6f;

    [SerializeField] private bool startOnAwake = true;

    private bool spawning;
    private float timeUntilNextSpawn;

    private void Awake()
    {
        if (startOnAwake)
            StartSpawning();
    }

    private void Update()
    {
        if (!spawning || Time.timeScale <= 0f)
            return;

        timeUntilNextSpawn -= Time.deltaTime;

        if (timeUntilNextSpawn > 0f)
            return;

        SpawnOnce();
        timeUntilNextSpawn = Mathf.Max(MinimumInterval, spawnInterval);
    }

    /// <summary>Spawns once at the configured spawn point. Can be called from a UnityEvent.</summary>
    public void SpawnOnce()
    {
        Transform origin = spawnPoint != null ? spawnPoint : transform;
        SpawnOnce(origin.position, origin.rotation);
    }

    /// <summary>Spawns once at a supplied position and rotation.</summary>
    public void SpawnOnce(Vector3 position, Quaternion rotation)
    {
        if (prefab == null)
        {
            StopSpawning();
            Debug.LogWarning("PrefabSpawner2D needs a Prefab to spawn.", this);
            return;
        }

        GameObject spawned = Instantiate(prefab, position, rotation);

        if (spawnedLifetime > 0f)
            Destroy(spawned, spawnedLifetime);
    }

    /// <summary>Starts spawning after one interval. Repeated calls leave the current schedule in place.</summary>
    public void StartSpawning()
    {
        if (spawning)
            return;

        if (prefab == null)
        {
            Debug.LogWarning("PrefabSpawner2D needs a Prefab to spawn.", this);
            return;
        }

        timeUntilNextSpawn = Mathf.Max(MinimumInterval, spawnInterval);
        spawning = true;
    }

    /// <summary>Stops future spawns. Objects already spawned keep their configured lifetime.</summary>
    public void StopSpawning()
    {
        spawning = false;
    }
}
