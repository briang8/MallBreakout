using UnityEngine;

// Drives a 4-direction (LPC style) Animator for any character.
// Movement code tells it which way the character is heading; it snaps that to
// up/down/left/right and writes FaceX/FaceY for the Animator's blend trees.
// A small bias stops diagonal movement from flickering between two facings.
[DisallowMultipleComponent]
public class FacingAnimator : MonoBehaviour
{
    private static readonly int FaceXHash = Animator.StringToHash("FaceX");
    private static readonly int FaceYHash = Animator.StringToHash("FaceY");
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AnimSpeedHash = Animator.StringToHash("AnimSpeed");

    [SerializeField] private Animator animator;
    [SerializeField] private Vector2 startFacing = Vector2.down;

    [Tooltip("Movement speed (units per second) at which the walk cycle plays at its normal rate. Faster movement plays it faster, so feet don't slide.")]
    [SerializeField] private float walkAnimReferenceSpeed = 2f;
    [SerializeField] private float minWalkAnimRate = 0.5f;
    [SerializeField] private float maxWalkAnimRate = 2.5f;

    [Tooltip("How much stronger the other axis must be before facing switches between horizontal and vertical. Higher = steadier facing on diagonals.")]
    [SerializeField, Range(0f, 0.5f)] private float axisSwitchBias = 0.15f;

    public Vector2 Facing { get; private set; } = Vector2.down;

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        SetFacingImmediate(startFacing);
    }

    // Turn toward a direction (any length, any angle). Zero is ignored so the
    // character keeps its last facing when it stops.
    public void Face(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) return;
        Apply(Snap(direction, axisSwitchBias));
    }

    // Snap straight to a facing with no hysteresis (spawning, respawning).
    public void SetFacingImmediate(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) direction = Vector2.down;
        Facing = Vector2.zero;
        Apply(Snap(direction, 0f));
    }

    // Actual movement speed in units per second. Drives Idle/Walk switching and walk playback rate.
    public void SetSpeed(float worldSpeed)
    {
        if (!HasController()) return;

        animator.SetFloat(SpeedHash, worldSpeed);

        float rate = 1f;
        if (worldSpeed > 0.01f)
        {
            rate = Mathf.Clamp(worldSpeed / Mathf.Max(0.01f, walkAnimReferenceSpeed), minWalkAnimRate, maxWalkAnimRate);
        }
        animator.SetFloat(AnimSpeedHash, rate);
    }

    private Vector2 Snap(Vector2 direction, float bias)
    {
        float ax = Mathf.Abs(direction.x);
        float ay = Mathf.Abs(direction.y);
        bool currentlyHorizontal = Mathf.Abs(Facing.x) > 0.5f;

        // Stay on the current axis unless the other one clearly wins.
        bool horizontal = currentlyHorizontal
            ? ax * (1f + bias) >= ay
            : ax > ay * (1f + bias);

        return horizontal
            ? new Vector2(Mathf.Sign(direction.x), 0f)
            : new Vector2(0f, Mathf.Sign(direction.y));
    }

    private void Apply(Vector2 facing)
    {
        Facing = facing;
        if (!HasController()) return;
        animator.SetFloat(FaceXHash, facing.x);
        animator.SetFloat(FaceYHash, facing.y);
    }

    private bool HasController()
    {
        return animator != null && animator.runtimeAnimatorController != null;
    }
}
