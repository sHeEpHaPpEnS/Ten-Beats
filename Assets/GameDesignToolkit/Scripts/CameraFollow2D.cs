using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [Header("Follow")]

    [Tooltip("The object the camera follows, usually the player.")]
    [SerializeField] private Transform target;

    [Tooltip("Offset from the target in world units. Y is used only when Follow Vertically is enabled.")]
    [SerializeField] private Vector2 offset;

    [Tooltip("Enable to follow the target's height. Leave off to keep a fixed camera height.")]
    [SerializeField] private bool followVertically;

    [Tooltip("Approximate time to catch up to the target. Set to zero for immediate movement.")]
    [Min(0f)]
    [SerializeField] private float smoothTime = 0.2f;

    private Vector3 followVelocity;

    private void OnEnable()
    {
        SnapToTarget();
    }

    private void LateUpdate()
    {
        if (target == null || Time.deltaTime <= 0f)
            return;

        Vector3 destination = GetFollowPosition();

        if (smoothTime <= 0f)
        {
            transform.position = destination;
            followVelocity = Vector3.zero;
            return;
        }

        if (!followVertically)
            followVelocity.y = 0f;

        transform.position = Vector3.SmoothDamp(
            transform.position, destination, ref followVelocity, smoothTime
        );
    }

    /// <summary>
    /// Immediately aligns the camera. Can be connected to Respawnable's On Respawn event.
    /// </summary>
    public void SnapToTarget()
    {
        followVelocity = Vector3.zero;

        if (target != null)
            transform.position = GetFollowPosition();
    }

    private Vector3 GetFollowPosition()
    {
        Vector3 position = transform.position;
        position.x = target.position.x + offset.x;

        if (followVertically)
            position.y = target.position.y + offset.y;

        return position;
    }
}
