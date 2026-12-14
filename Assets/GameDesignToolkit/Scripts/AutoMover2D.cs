using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class AutoMover2D : MonoBehaviour
{
    [Header("Movement")]

    [Tooltip("Direction of travel. Its length does not affect the speed.")]
    [SerializeField] private Vector2 direction = Vector2.right;

    [Tooltip("Movement speed in world units per second.")]
    [Min(0f)]
    [SerializeField] private float speed = 2f;

    [Tooltip("Use the object's rotation to interpret Direction. Otherwise use world axes.")]
    [SerializeField] private bool useLocalDirection;

    [Tooltip("Begin moving when the object starts.")]
    [SerializeField] private bool startEnabled = true;

    private Rigidbody2D body;
    private bool? moving;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        moving ??= startEnabled;

        if (body.bodyType != RigidbodyType2D.Kinematic)
        {
            Debug.LogWarning("AutoMover2D needs a Kinematic Rigidbody2D.", this);
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (moving != true)
            return;

        Vector2 worldDirection = direction;

        if (useLocalDirection)
            worldDirection = transform.TransformDirection(direction);

        Vector2 displacement = worldDirection.normalized * (speed * Time.fixedDeltaTime);
        body.MovePosition(body.position + displacement);
    }

    /// <summary>Starts or resumes movement. Can be called from a UnityEvent.</summary>
    public void StartMoving()
    {
        moving = true;
    }

    /// <summary>Stops at the current position. Can be called from a UnityEvent.</summary>
    public void StopMoving()
    {
        moving = false;

        if (body != null && isActiveAndEnabled)
        {
            body.linearVelocity = Vector2.zero;
            body.MovePosition(body.position);
        }
    }

    /// <summary>Reverses the configured direction without changing the movement state.</summary>
    public void ReverseDirection()
    {
        direction = -direction;
    }

    private void OnDisable()
    {
        if (body != null && body.bodyType == RigidbodyType2D.Kinematic)
            body.linearVelocity = Vector2.zero;
    }

    private void Reset()
    {
        Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();
        rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
    }
}
