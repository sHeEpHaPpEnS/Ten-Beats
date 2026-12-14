using System;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Respawn")]

    [Tooltip("Optional respawn point. If empty, the initial position is used.")]
    [SerializeField] private Transform spawnPoint;

    [Tooltip("Delay before the object returns to its respawn point.")]
    [Min(0f)]
    [SerializeField] private float respawnDelay = 0f;

    [Tooltip("Reset Rigidbody2D velocity when respawning.")]
    [SerializeField] private bool resetVelocity = true;

    [Header("Events")]

    [Tooltip("Invoked after the object has been repositioned.")]
    [SerializeField] private UnityEvent onRespawn = new UnityEvent();

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    
    private bool isRespawning = false;

    public UnityEvent OnRespawn => onRespawn;


    public static event Action<Player> OnEnemyKilled;
    [SerializeField] float health, maxHealth = 3f;

    Rigidbody2D rb;
    Transform target;
   
    [SerializeField] FloatingHealthBar healthBar;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        healthBar = GetComponentInChildren<FloatingHealthBar>();

        // Remember the original transform as the default respawn point.
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        health = maxHealth;
        healthBar.UpdateHealthBar(health, maxHealth);
    }

    public void TakeDamage(float damageAmount)
    {
        health = health - damageAmount;
        healthBar.UpdateHealthBar(health, maxHealth);
        
    }

    /// <summary>
    /// Starts the respawn process. Repeated calls are ignored until respawning is complete.
    /// </summary>
    public void Respawn()
    {
        if (isRespawning)
            return;

        StartCoroutine(RespawnRoutine());
    }
    /// <summary>
    /// Changes the current respawn point. Useful for checkpoints.
    /// </summary>
    public void SetSpawnPoint(Transform newSpawnPoint)
    {
        spawnPoint = newSpawnPoint;
    }
    private IEnumerator RespawnRoutine()
    {
        if (health <= 0) { 
            isRespawning = true;

            if (respawnDelay > 0f)
                yield return new WaitForSeconds(respawnDelay);

            Vector3 targetPosition = spawnPoint != null ? spawnPoint.position : initialPosition;
            Quaternion targetRotation = spawnPoint != null ? spawnPoint.rotation : initialRotation;

            transform.SetPositionAndRotation(targetPosition, targetRotation);

            if (resetVelocity && rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            onRespawn.Invoke();
            Debug.Log($"Respawned: {gameObject.name}", this);

            isRespawning = false;
        }
    }

    void Update()
    {

    }
}
