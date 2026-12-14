using UnityEngine;
using UnityEngine.Events;

public class GoalZone : MonoBehaviour
{
    [Header("Goal")]

    [Tooltip("Only objects with this tag can reach the goal.")]
    [SerializeField] private string targetTag = "Player";

    [Tooltip("Optional counter that must reach the required value.")]
    [SerializeField] private ValueCounter requiredCounter;

    [Tooltip("Minimum counter value required to complete the goal.")]
    [SerializeField] private int requiredValue = 1;

    [Tooltip("Allow this goal to be completed only once.")]
    [SerializeField] private bool triggerOnce = true;

    [Header("Events")]

    [Tooltip("Invoked when the goal is successfully reached.")]
    [SerializeField] private UnityEvent onGoalReached = new UnityEvent();

    [Tooltip("Invoked when the player reaches the goal without satisfying its requirement.")]
    [SerializeField] private UnityEvent onRequirementMissing = new UnityEvent();

    private bool completed = false;

    public UnityEvent OnGoalReached => onGoalReached;
    public UnityEvent OnRequirementMissing => onRequirementMissing;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && completed)
            return;

        GameObject target = GetTargetObject(other);

        if (!MatchesTargetTag(target))
            return;

        // A missing counter means there is no numerical requirement.
        bool requirementSatisfied = requiredCounter == null || requiredCounter.CurrentValue >= requiredValue;

        if (!requirementSatisfied)
        {
            Debug.Log($"Goal requirement missing: {requiredCounter.CurrentValue}/{requiredValue}", this);
            onRequirementMissing.Invoke();
            return;
        }

        completed = true;
        Debug.Log($"Goal reached: {gameObject.name}", this);
        onGoalReached.Invoke();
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
        // Goals normally work as trigger volumes.
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }
}
