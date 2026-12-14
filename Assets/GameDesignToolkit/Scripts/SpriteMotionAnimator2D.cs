using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public sealed class SpriteMotionAnimator2D : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");

    [Tooltip("Horizontal speed in units per second below which the sprite stays idle.")]
    [Min(0f)]
    [SerializeField] private float minimumMoveSpeed = 0.05f;

    [Tooltip("Set the Sprite Renderer to face right before Play. The script mirrors it when moving left.")]
    [SerializeField] private bool flipSprite = true;

    private Rigidbody2D body;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool flipWhenFacingRight;
    private bool ready;
    private float previousX;
    private int samplesToSkip;

    private void Awake()
    {
        body = GetComponentInParent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        flipWhenFacingRight = spriteRenderer.flipX;
    }

    private void OnEnable()
    {
        if (body == null || !HasMovingParameter())
        {
            Debug.LogWarning(
                "SpriteMotionAnimator2D needs a Rigidbody2D here or on a parent, and an Animator Bool named IsMoving.",
                this
            );
            enabled = false;
            return;
        }

        ready = true;
        previousX = body.position.x;
        samplesToSkip = 0;
        animator.SetBool(IsMoving, false);
    }

    private void FixedUpdate()
    {
        float currentX = body.position.x;
        float horizontalSpeed = (currentX - previousX) / Time.fixedDeltaTime;
        previousX = currentX;

        if (samplesToSkip > 0)
        {
            samplesToSkip--;
            return;
        }

        bool moving = Mathf.Abs(horizontalSpeed) > minimumMoveSpeed;
        animator.SetBool(IsMoving, moving);

        if (moving && flipSprite)
            spriteRenderer.flipX = horizontalSpeed < 0f ? !flipWhenFacingRight : flipWhenFacingRight;
    }

    /// <summary>Clears the movement sample after teleporting. Can be connected to On Respawn.</summary>
    public void ResetMotionSample()
    {
        // Let the next physics step sync a respawn that changed the Transform.
        samplesToSkip = 2;
        if (ready)
            animator.SetBool(IsMoving, false);
    }

    private void OnDisable()
    {
        if (ready && animator != null)
            animator.SetBool(IsMoving, false);

        ready = false;
    }

    private bool HasMovingParameter()
    {
        if (animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.nameHash == IsMoving && parameter.type == AnimatorControllerParameterType.Bool)
                return true;
        }

        return false;
    }
}
