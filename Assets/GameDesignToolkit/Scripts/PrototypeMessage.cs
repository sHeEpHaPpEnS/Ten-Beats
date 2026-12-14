using System.Collections;
using TMPro;
using UnityEngine;

public class PrototypeMessage : MonoBehaviour
{
    [Header("Message")]

    [Tooltip("Text object used to display prototype feedback.")]
    [SerializeField] private TMP_Text messageText;

    [Tooltip("How long the message remains visible. Use 0 to keep it visible.")]
    [Min(0f)]
    [SerializeField] private float duration = 2f;

    private Coroutine hideCoroutine;

    private void Awake()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Displays a message on screen. Can be called directly from a UnityEvent.
    /// </summary>
    public void Show(string message)
    {
        if (messageText == null)
        {
            Debug.LogWarning("PrototypeMessage has no TMP_Text assigned.", this);
            return;
        }

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        messageText.text = message;
        messageText.gameObject.SetActive(true);

        if (duration > 0f)
            hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    /// <summary>
    /// Immediately hides the current message.
    /// </summary>
    public void Hide()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(duration);

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        hideCoroutine = null;
    }
}
