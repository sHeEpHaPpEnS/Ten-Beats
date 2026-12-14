using TMPro;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public sealed class CountdownTimer : MonoBehaviour
{
    [Tooltip("Length of a new countdown in seconds.")]
    [Min(0f)]
    [SerializeField] private float duration = 35f;

    [SerializeField] private bool startOnAwake = true;

    [Tooltip("Optional TextMeshPro text for the remaining seconds.")]
    [SerializeField] private TMP_Text timeText;

    [SerializeField] private UnityEvent onTimeExpired = new UnityEvent();

    public float RemainingSeconds { get; private set; }

    private bool running;
    private int displayedSeconds = -1;

    private void Awake()
    {
        RemainingSeconds = Mathf.Max(0f, duration);
        running = startOnAwake;
        UpdateLabel();
    }

    private void Update()
    {
        if (!running || Time.timeScale <= 0f)
            return;

        RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
        UpdateLabel();

        if (RemainingSeconds > 0f)
            return;

        running = false;
        onTimeExpired.Invoke();
    }

    /// <summary>Starts a fresh countdown at Duration.</summary>
    public void StartTimer()
    {
        RemainingSeconds = Mathf.Max(0f, duration);
        running = true;
        UpdateLabel();
    }

    /// <summary>Stops the countdown and keeps the current display.</summary>
    public void StopTimer()
    {
        running = false;
    }

    private void UpdateLabel()
    {
        int wholeSeconds = Mathf.CeilToInt(RemainingSeconds);

        if (timeText != null && wholeSeconds != displayedSeconds)
        {
            timeText.text = wholeSeconds.ToString();
            displayedSeconds = wholeSeconds;
        }
    }
}
