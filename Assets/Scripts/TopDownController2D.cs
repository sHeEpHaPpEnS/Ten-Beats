using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class TopDownController2D : MonoBehaviour
{
    [Header("Movement")]

    [Tooltip("Maximum movement speed in world units per second.")]
    [Min(0f)]
    [SerializeField] private float maxSpeed = 5f;

    [Tooltip("If enabled, movement gradually accelerates and decelerates.")]
    [SerializeField] private bool useAcceleration = false;

    [Tooltip("How quickly the object reaches its target speed.")]
    [Min(0f)]
    [SerializeField] private float acceleration = 20f;

    [Tooltip("How quickly the object slows down when there is no input.")]
    [Min(0f)]
    [SerializeField] private float deceleration = 20f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = ReadMovementInput();
    }

    private void FixedUpdate()
    {
        Vector2 targetVelocity = moveInput * maxSpeed;

        if (!useAcceleration)
        {
            rb.linearVelocity = targetVelocity;
            return;
        }

        // Use acceleration while moving and deceleration while stopping.
        float rate = moveInput.sqrMagnitude > 0.001f
            ? acceleration
            : deceleration;

        rb.linearVelocity = Vector2.MoveTowards(
            rb.linearVelocity,
            targetVelocity,
            rate * Time.fixedDeltaTime
        );
    }

    /// <summary>
    /// Enables player-controlled movement.
    /// Useful when called from a UnityEvent.
    /// </summary>
    public void EnableMovement()
    {
        enabled = true;
    }

    /// <summary>
    /// Stops movement and disables this component.
    /// </summary>
    public void DisableMovement()
    {
        moveInput = Vector2.zero;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        enabled = false;
    }

    private void OnDisable()
    {
        // Avoid leaving the object moving when the controller is disabled.
        moveInput = Vector2.zero;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private Vector2 ReadMovementInput()
    {
        Vector2 input = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        // New Unity Input System.
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                input.x -= 1f;

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                input.x += 1f;

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                input.y -= 1f;

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                input.y += 1f;
        }

#elif ENABLE_LEGACY_INPUT_MANAGER
        // Legacy Input Manager.
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
#endif

        // Prevent diagonal movement from being faster.
        return Vector2.ClampMagnitude(input, 1f);
    }

    private void Reset()
    {
        // Sensible defaults for a top-down 2D controller.
        Rigidbody2D body = GetComponent<Rigidbody2D>();

        if (body != null)
        {
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
}