using UnityEngine;
using UnityEngine.Events;

public class Hazard : MonoBehaviour
{
    [Header("Hazard")]

    [Tooltip("Only objects with this tag can trigger the hazard.")]
    [SerializeField] private string targetTag = "Player";

    [Tooltip("Automatically respawn the triggering object if it has a Respawnable component.")]
    [SerializeField] private bool respawnTarget = true;

    [Header("Events")]

    [Tooltip("Invoked whenever a valid object enters the hazard.")]
    [SerializeField] private UnityEvent onTriggered = new UnityEvent();

    public UnityEvent OnTriggered => onTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject target = GetTargetObject(other);

        if (!MatchesTargetTag(target))
            return;

        Debug.Log($"Hazard triggered by: {target.name}", this);

        // Custom consequences can be connected in the Inspector.
        onTriggered.Invoke();

        if (!respawnTarget)
            return;

        Respawnable respawnable = other.GetComponentInParent<Respawnable>();

        if (respawnable != null)
        {
            respawnable.Respawn();
        }
        else
        {
            Debug.LogWarning(
                $"{target.name} triggered a Hazard but has no Respawnable component.",
                target
            );
        }
    }

    private GameObject GetTargetObject(Collider2D other)
    {
        if (other.attachedRigidbody != null)
            return other.attachedRigidbody.gameObject;

        return other.gameObject;
    }

    private bool MatchesTargetTag(GameObject target)
    {
        return string.IsNullOrEmpty(targetTag) || target.CompareTag(targetTag);
    }

    private void Reset()
    {
        // Hazards normally work as trigger volumes.
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }
}
