using UnityEngine;
using UnityEngine.Rendering.Universal;

// The player's torch. Swings smoothly toward the way the player is walking (or facing, when standing
// still), sits a little in front of the body, sputters briefly every so often like a tired battery,
// and fades out when the player dies.
[RequireComponent(typeof(Light2D))]
public class PlayerFlashlight : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerHealth health;

    [Header("Aim")]
    [Tooltip("Degrees per second the beam can turn.")]
    [SerializeField] private float turnSpeed = 540f;
    [Tooltip("How far in front of the player's centre the beam starts.")]
    [SerializeField] private float holdDistance = 0.25f;
    [Tooltip("Height of the hands above the player's feet pivot.")]
    [SerializeField] private float handHeight = 0.45f;

    [Header("Battery flicker")]
    [SerializeField] private Vector2 flickerGap = new Vector2(18f, 40f);
    [SerializeField] private float deathFadeSeconds = 1.2f;

    private Light2D _light;
    private float _base;
    private float _angle;
    private Vector2 _lastDir = Vector2.down;
    private float _nextFlicker;
    private float _flickerEnd;
    private float _alive = 1f;

    private void Awake()
    {
        _light = GetComponent<Light2D>();
        _base = _light.intensity;
        if (movement == null) movement = GetComponentInParent<PlayerMovement>();
        if (health == null) health = GetComponentInParent<PlayerHealth>();
        _nextFlicker = Time.time + Random.Range(flickerGap.x, flickerGap.y);
    }

    private void Start()
    {
        if (movement != null) _lastDir = movement.Facing;
        _angle = DirToAngle(_lastDir);
        Apply();
    }

    private void LateUpdate()
    {
        if (movement != null)
        {
            Vector2 move = movement.MoveInput;
            _lastDir = move.sqrMagnitude > 0.04f ? move.normalized : movement.Facing;
        }
        _angle = Mathf.MoveTowardsAngle(_angle, DirToAngle(_lastDir), turnSpeed * Time.deltaTime);
        Apply();

        float k = 1f;
        if (Time.time >= _nextFlicker)
        {
            _flickerEnd = Time.time + Random.Range(0.2f, 0.45f);
            _nextFlicker = _flickerEnd + Random.Range(flickerGap.x, flickerGap.y);
        }
        if (Time.time < _flickerEnd) k = Mathf.PerlinNoise(Time.time * 40f, 0.3f) > 0.45f ? 1f : 0.2f;

        if (health != null && health.IsDead) _alive = Mathf.MoveTowards(_alive, 0f, Time.deltaTime / Mathf.Max(0.01f, deathFadeSeconds));
        _light.intensity = _base * k * _alive;
    }

    private void Apply()
    {
        // Light2D spot cones point along local +Y.
        transform.localRotation = Quaternion.Euler(0f, 0f, _angle);
        float rad = (_angle + 90f) * Mathf.Deg2Rad;
        transform.localPosition = new Vector3(Mathf.Cos(rad) * holdDistance, handHeight + Mathf.Sin(rad) * holdDistance, 0f);
    }

    private static float DirToAngle(Vector2 d) => Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
}
