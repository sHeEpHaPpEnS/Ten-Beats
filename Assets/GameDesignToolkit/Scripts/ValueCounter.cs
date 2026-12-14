using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class ValueCounter : MonoBehaviour
{
    [System.Serializable]
    public class IntEvent : UnityEvent<int> { }

    [Header("Values")]

    [Tooltip("Value assigned when the game starts or the counter is reset.")]
    [SerializeField] private int initialValue = 0;

    [Tooltip("Lower reference limit for this counter.")]
    [SerializeField] private int minimumValue = 0;

    [Tooltip("Upper reference limit for this counter.")]
    [SerializeField] private int maximumValue = 10;

    [Tooltip("Keep the value between Minimum Value and Maximum Value.")]
    [SerializeField] private bool clampValue = true;

    [Header("Events")]

    [Tooltip("Invoked whenever the value changes. Passes the new value.")]
    [SerializeField] private IntEvent onValueChanged = new IntEvent();

    [Tooltip("Invoked when the value reaches or crosses the minimum.")]
    [SerializeField] private UnityEvent onMinimumReached = new UnityEvent();

    [Tooltip("Invoked when the value reaches or crosses the maximum.")]
    [SerializeField] private UnityEvent onMaximumReached = new UnityEvent();

    private int currentValue;

    public int CurrentValue => currentValue;
    public IntEvent OnValueChanged => onValueChanged;
    public UnityEvent OnMinimumReached => onMinimumReached;
    public UnityEvent OnMaximumReached => onMaximumReached;

    private void Awake()
    {
        currentValue = ApplyClamp(initialValue);
    }

    /// <summary>
    /// Adds an amount to the current value.
    /// </summary>
    public void Add(int amount)
    {
        SetValue(currentValue + amount);
    }

    /// <summary>
    /// Subtracts an amount from the current value.
    /// </summary>
    public void Subtract(int amount)
    {
        SetValue(currentValue - amount);
    }

    /// <summary>
    /// Sets the counter to a specific value.
    /// </summary>
    public void SetValue(int value)
    {
        int previousValue = currentValue;
        int newValue = ApplyClamp(value);

        if (newValue == previousValue)
            return;

        currentValue = newValue;
        onValueChanged.Invoke(currentValue);

        // Fire threshold events only when the threshold is crossed.
        if (previousValue > minimumValue && currentValue <= minimumValue)
            onMinimumReached.Invoke();

        if (previousValue < maximumValue && currentValue >= maximumValue)
            onMaximumReached.Invoke();
    }

    /// <summary>
    /// Restores the initial value.
    /// </summary>
    public void ResetValue()
    {
        SetValue(initialValue);
    }

    private int ApplyClamp(int value)
    {
        if (!clampValue)
            return value;

        return Mathf.Clamp(value, minimumValue, maximumValue);
    }

    private void OnValidate()
    {
        // Keep the range valid in the Inspector.
        if (maximumValue < minimumValue)
            maximumValue = minimumValue;

        if (clampValue)
            initialValue = Mathf.Clamp(initialValue, minimumValue, maximumValue);
    }
}
