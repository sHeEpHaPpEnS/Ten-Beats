using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
[RequireComponent(typeof(PrefabSpawner2D))]
public sealed class PlayerShooter2D : MonoBehaviour
{
    [Tooltip("Horizontal offset is mirrored when facing left. Keep it close to the player's collider.")]
    [SerializeField] private Vector2 fireOffset = new Vector2(0.25f, 0f);

    [SerializeField] private bool startFacingLeft;

    private PrefabSpawner2D spawner;
    private int facing = 1;

    private void Awake()
    {
        spawner = GetComponent<PrefabSpawner2D>();
        facing = startFacingLeft ? -1 : 1;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        float moveDirection = 0f;
        bool firePressed = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            moveDirection--;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            moveDirection++;

        firePressed = keyboard.fKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        moveDirection = Input.GetAxisRaw("Horizontal");
        firePressed = Input.GetKeyDown(KeyCode.F);
#endif

        if (moveDirection != 0f)
            facing = moveDirection < 0f ? -1 : 1;

        if (firePressed)
            Fire();
    }

    /// <summary>Fires one projectile in the last horizontal direction.</summary>
    public void Fire()
    {
        if (!isActiveAndEnabled || Time.timeScale <= 0f)
            return;

        Vector3 position = transform.position;
        position.x += facing * Mathf.Abs(fireOffset.x);
        position.y += fireOffset.y;

        Quaternion rotation = Quaternion.Euler(0f, 0f, facing < 0 ? 180f : 0f);
        spawner.SpawnOnce(position, rotation);
    }
}
