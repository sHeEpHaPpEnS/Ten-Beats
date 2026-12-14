using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlatformController2D : MonoBehaviour
{
    [Min(0f)]
    [SerializeField] private float moveSpeed = 5f;

    [Min(0f)]
    [SerializeField] private float jumpSpeed = 10.5f;

    private Rigidbody2D body;
    private float moveInput;
    private bool jumpRequested;
    private readonly List<ContactPoint2D> contacts = new List<ContactPoint2D>(8);

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = 0f;
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            moveInput -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            moveInput += 1f;

        // Keep the key press until FixedUpdate consumes it.
        jumpRequested |= keyboard.spaceKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        moveInput = Input.GetAxisRaw("Horizontal");
        jumpRequested |= Input.GetKeyDown(KeyCode.Space);
#endif
    }

    private void FixedUpdate()
    {
        Vector2 velocity = body.linearVelocity;
        velocity.x = moveInput * moveSpeed;

        if (jumpRequested && velocity.y <= 0.1f && HasGroundContact())
            velocity.y = jumpSpeed;

        jumpRequested = false;
        body.linearVelocity = velocity;
    }

    private bool HasGroundContact()
    {
        // A supporting surface must be below the body and face roughly upwards.
        int count = body.GetContacts(contacts);
        Vector2 center = body.worldCenterOfMass;
        for (int i = 0; i < count; i++)
        {
            ContactPoint2D contact = contacts[i];
            Vector2 towardsBody = center - contact.point;
            Vector2 normal = contact.normal;
            if (Vector2.Dot(normal, towardsBody) < 0f)
                normal = -normal;

            if (towardsBody.y > 0f && normal.y >= 0.65f)
                return true;
        }

        return false;
    }

    private void OnDisable()
    {
        moveInput = 0f;
        jumpRequested = false;
        if (body != null)
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
    }
}
