using UnityEngine;
using UnityEngine.Events;

public class Collectible : MonoBehaviour
{
    [Header("Collection")]

    [Tooltip("Optional counter modified when this object is collected.")]
    [SerializeField] private ValueCounter targetCounter;

    [Tooltip("Amount added to the Target Counter.")]
    [SerializeField] private int amount = 1;

    [Tooltip("Destroy this GameObject after it is collected.")]
    [SerializeField] private bool destroyOnCollect = true;

    [Tooltip("Only objects with this tag can collect this item.")]
    [SerializeField] private string targetTag = "Player";

    [Header("Events")]

    [Tooltip("Invoked after this item has been collected.")]
    [SerializeField] private UnityEvent onCollected = new UnityEvent();

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        GameObject target = GetTargetObject(other);

        if (!MatchesTargetTag(target))
            return;

        // Prevent multiple collection events.
        collected = true;

        // The counter is optional.
        if (targetCounter != null)
            targetCounter.Add(amount);

        onCollected.Invoke();
        Debug.Log($"Collected: {gameObject.name}", this);

        if (destroyOnCollect)
            Destroy(gameObject);
    }

    private GameObject GetTargetObject(Collider2D other)
    {
        // Prefer the GameObject that owns the Rigidbody2D.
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
        // Collectibles normally work as trigger volumes.
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }
}
