using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class PressureSwitch2D : MonoBehaviour
{
    [Tooltip("Tag of the object that presses the switch, on the Rigidbody2D object if present.")]
    [SerializeField] private string activatorTag = "Player";

    [Tooltip("After the first press, keep the switch pressed until the scene restarts.")]
    [SerializeField] private bool stayPressed;

    [SerializeField] private UnityEvent onPressed = new UnityEvent();
    [SerializeField] private UnityEvent onReleased = new UnityEvent();

    private BoxCollider2D sensor;
    private ContactFilter2D solidColliders;
    private readonly List<Collider2D> overlaps = new List<Collider2D>(4);

    public bool IsPressed { get; private set; }

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void Awake()
    {
        sensor = GetComponent<BoxCollider2D>();
        solidColliders = new ContactFilter2D { useTriggers = false };
    }

    private void FixedUpdate()
    {
        if (stayPressed && IsPressed)
            return;

        // Read current occupancy, including when more than one collider is on the plate.
        bool occupied = sensor.enabled && HasActivator();
        if (occupied == IsPressed)
            return;

        IsPressed = occupied;
        if (IsPressed)
            onPressed.Invoke();
        else
            onReleased.Invoke();
    }

    private bool HasActivator()
    {
        int count = sensor.Overlap(solidColliders, overlaps);
        for (int i = 0; i < count; i++)
        {
            Collider2D other = overlaps[i];
            GameObject activator = other.attachedRigidbody != null
                ? other.attachedRigidbody.gameObject
                : other.gameObject;

            if (activator.tag == activatorTag)
                return true;
        }

        return false;
    }
}
