using UnityEngine;

public class DashAbility : MonoBehaviour, IAbility
{
    [SerializeField] private float dashForce = 10f;
    [Tooltip("How long the dash lasts in seconds. Distance travelled = dashForce x dashDuration.")]
    [SerializeField] private float dashDuration = 0.15f;
    public float Cooldown => 3f;

    public void Activate(GameObject user)
    {
        Debug.Log("Dashing!");
        Rigidbody2D rb = user.GetComponent<Rigidbody2D>();
        PlayerMovement movement = user.GetComponent<PlayerMovement>();

        // Dash the way the player is moving, or the way they're facing if standing still.
        Vector2 dashDirection = Vector2.zero;
        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.01f) dashDirection = rb.linearVelocity.normalized;
        else if (movement != null) dashDirection = movement.Facing;
        if (dashDirection == Vector2.zero) dashDirection = Vector2.down;

        if (movement != null)
        {
            movement.StartDash(dashDirection, dashForce, dashDuration);
        }
        else if (rb != null)
        {
            rb.linearVelocity = dashDirection * dashForce;
        }
    }
}
