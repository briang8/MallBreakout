using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private FacingAnimator _facing;
    private PlayerHealth _health;

    private Vector2 _dashVelocity;
    private float _dashTimeLeft;

    // The direction the player is facing (up/down/left/right), even when standing still.
    public Vector2 Facing => _facing != null ? _facing.Facing : Vector2.down;
    public bool IsDashing => _dashTimeLeft > 0f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _facing = GetComponent<FacingAnimator>();
        _health = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (_health != null && _health.IsDead)
        {
            _moveInput = Vector2.zero;
            _dashTimeLeft = 0f;
            if (_facing != null) _facing.SetSpeed(0f);
            return;
        }

        float x, y;

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        x = MobileInputProvider.Instance != null ? MobileInputProvider.Instance.Horizontal : 0f;
        y = MobileInputProvider.Instance != null ? MobileInputProvider.Instance.Vertical : 0f;
#else
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
#endif

        _moveInput = new Vector2(x, y);
        if (_moveInput.sqrMagnitude > 1f) _moveInput.Normalize();

        if (_facing == null) return;

        if (IsDashing)
        {
            _facing.Face(_dashVelocity);
            _facing.SetSpeed(_dashVelocity.magnitude);
        }
        else
        {
            _facing.Face(_moveInput);
            _facing.SetSpeed(_moveInput.magnitude * moveSpeed);
        }
    }

    private void FixedUpdate()
    {
        if (_health != null && _health.IsDead)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        if (_dashTimeLeft > 0f)
        {
            _rb.linearVelocity = _dashVelocity;
            _dashTimeLeft -= Time.fixedDeltaTime;
            return;
        }

        _rb.linearVelocity = _moveInput * moveSpeed;
    }

    // Short burst of movement that normal input can't override until it ends.
    public void StartDash(Vector2 direction, float speed, float duration)
    {
        if (direction.sqrMagnitude < 0.0001f) direction = Facing;
        _dashVelocity = direction.normalized * speed;
        _dashTimeLeft = duration;
    }
}
