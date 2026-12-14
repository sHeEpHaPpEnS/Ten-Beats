using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class MicrogameRound : MonoBehaviour
{
    [Tooltip("Optional UI panel shown at the end of the round. Put the Restart button inside it.")]
    [SerializeField] private GameObject endPanel;

    [SerializeField] private UnityEvent onRoundWon = new UnityEvent();
    [SerializeField] private UnityEvent onRoundLost = new UnityEvent();

    private bool finished;
    private bool restarting;
    private bool holdsPause;
    private float timeScaleBeforeFinish;

    private void Awake()
    {
        if (endPanel != null)
            endPanel.SetActive(false);
    }

    public void WinRound()
    {
        FinishRound(onRoundWon);
    }

    public void LoseRound()
    {
        FinishRound(onRoundLost);
    }

    private void FinishRound(UnityEvent outcome)
    {
        if (finished || restarting)
            return;

        finished = true;
        timeScaleBeforeFinish = Time.timeScale;
        holdsPause = true;
        Time.timeScale = 0f;

        if (endPanel != null)
            endPanel.SetActive(true);

        outcome.Invoke();
    }

    /// <summary>Reloads this scene to restore all of the starting objects and values.</summary>
    public void RestartRound()
    {
        if (restarting)
            return;

        int buildIndex = SceneUtility.GetBuildIndexByScenePath(gameObject.scene.path);

        if (buildIndex < 0 || !Application.CanStreamedLevelBeLoaded(buildIndex))
        {
            Debug.LogWarning("Add and enable this scene in File > Build Profiles > Scene List to restart the round.", this);
            return;
        }

        restarting = true;
        SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single);
    }

    private void OnDisable()
    {
        if (!holdsPause)
            return;

        Time.timeScale = timeScaleBeforeFinish;
        holdsPause = false;
    }
}
