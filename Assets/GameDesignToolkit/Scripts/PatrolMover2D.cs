using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class PatrolMover2D : MonoBehaviour
{
    public enum PatrolLoopMode
    {
        Loop,
        PingPong
    }

    [Header("Patrol")]

    [Tooltip("Waypoints in visit order. Place them outside the moving object's hierarchy.")]
    [SerializeField] private Transform[] waypoints = System.Array.Empty<Transform>();

    [Tooltip("Movement speed in world units per second.")]
    [Min(0f)]
    [SerializeField] private float speed = 2f;

    [Tooltip("Seconds to wait when reaching a waypoint. Zero means continuous movement.")]
    [FormerlySerializedAs("pauseAtEnds")]
    [Min(0f)]
    [SerializeField] private float waitTime;

    [Tooltip("Loop travels from last to first. Ping Pong reverses at both ends.")]
    [SerializeField] private PatrolLoopMode loopMode = PatrolLoopMode.PingPong;

    [Tooltip("Begin the patrol when the object starts.")]
    [SerializeField] private bool startEnabled = true;

    [Header("Events")]

    [Tooltip("Invoked on arrival, before waiting. The argument is the waypoint's zero-based index.")]
    [SerializeField] private UnityEvent<int> onWaypointReached = new UnityEvent<int>();

    // Earlier scenes and prefabs store two separate points.
    [SerializeField, HideInInspector] private Transform pointA;
    [SerializeField, HideInInspector] private Transform pointB;

    private Rigidbody2D body;
    private bool? moving;
    private int targetIndex;
    private int patrolDirection = 1;
    private Transform reachedWaypoint;
    private float waitRemaining;

    public UnityEvent<int> OnWaypointReached => onWaypointReached;

    private bool HasWaypointArray => waypoints != null && waypoints.Length > 0;
    private int WaypointCount => HasWaypointArray ? waypoints.Length : 2;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        moving ??= startEnabled;

        if (body.bodyType != RigidbodyType2D.Kinematic)
        {
            Debug.LogWarning("PatrolMover2D needs a Kinematic Rigidbody2D.", this);
            enabled = false;
            return;
        }

        targetIndex = FindWaypoint(0, 1);
        if (targetIndex >= 0)
        {
            Transform firstWaypoint = GetWaypoint(targetIndex);
            if (body.position == (Vector2)firstWaypoint.position)
                reachedWaypoint = firstWaypoint;
        }
    }

    private void FixedUpdate()
    {
        if (moving != true)
            return;

        if (waitRemaining > 0f)
        {
            waitRemaining -= Time.fixedDeltaTime;
            if (waitRemaining > 0f)
                return;
        }

        // Recover if a waypoints entry is removed or cleared in Play Mode.
        if (targetIndex < 0 || targetIndex >= WaypointCount || GetWaypoint(targetIndex) == null)
        {
            targetIndex = FindWaypoint(0, 1);
            patrolDirection = 1;
            if (targetIndex < 0)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }
        }

        Transform waypoint = GetWaypoint(targetIndex);
        Vector2 position = body.position;
        Vector2 destination = waypoint.position;

        if (position != destination)
        {
            reachedWaypoint = null;
            MoveTowards(destination);
            return;
        }

        if (reachedWaypoint != waypoint)
        {
            reachedWaypoint = waypoint;
            waitRemaining = waitTime;
            body.linearVelocity = Vector2.zero;
            onWaypointReached.Invoke(targetIndex);

            // The event can stop the patrol or disable the object.
            if (moving != true || !isActiveAndEnabled || waitRemaining > 0f)
                return;
        }

        int nextIndex = FindFollowingWaypoint(position);
        if (nextIndex < 0)
            return;

        targetIndex = nextIndex;
        reachedWaypoint = null;
        MoveTowards(GetWaypoint(targetIndex).position);
    }

    /// <summary>Starts or resumes the patrol from its current position.</summary>
    public void StartMoving()
    {
        moving = true;
    }

    /// <summary>Pauses the patrol, including any time still left at a waypoint.</summary>
    public void StopMoving()
    {
        moving = false;

        if (body != null && isActiveAndEnabled)
        {
            body.linearVelocity = Vector2.zero;
            body.MovePosition(body.position);
        }
    }

    private void MoveTowards(Vector2 destination)
    {
        Vector2 nextPosition = Vector2.MoveTowards(
            body.position, destination, speed * Time.fixedDeltaTime
        );
        body.MovePosition(nextPosition);
    }

    private Transform GetWaypoint(int index)
    {
        if (HasWaypointArray)
            return waypoints[index];

        return index == 0 ? pointA : pointB;
    }

    private int FindFollowingWaypoint(Vector2 currentPosition)
    {
        int direction = loopMode == PatrolLoopMode.Loop ? 1 : patrolDirection;
        int next = FindWaypoint(targetIndex + direction, direction, currentPosition);
        if (next >= 0)
            return next;

        if (loopMode == PatrolLoopMode.Loop)
            return FindWaypoint(0, 1, currentPosition);

        int reversedDirection = -direction;
        next = FindWaypoint(targetIndex + reversedDirection, reversedDirection, currentPosition);
        if (next >= 0)
            patrolDirection = reversedDirection;

        return next;
    }

    private int FindWaypoint(int startIndex, int direction, Vector2? skipPosition = null)
    {
        int count = WaypointCount;
        for (int index = startIndex; index >= 0 && index < count; index += direction)
        {
            Transform waypoint = GetWaypoint(index);
            if (waypoint != null && (!skipPosition.HasValue || (Vector2)waypoint.position != skipPosition.Value))
                return index;
        }

        return -1;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Transform first = null;
        Transform previous = null;

        for (int index = 0; index < WaypointCount; index++)
        {
            Transform waypoint = GetWaypoint(index);
            if (waypoint == null)
                continue;

            if (first == null)
                first = waypoint;

            if (previous != null)
                Gizmos.DrawLine(previous.position, waypoint.position);

            Gizmos.DrawWireSphere(waypoint.position, 0.12f);
            previous = waypoint;
        }

        if (loopMode == PatrolLoopMode.Loop && first != previous)
            Gizmos.DrawLine(previous.position, first.position);
    }
}
