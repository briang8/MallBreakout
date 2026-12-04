using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerCombat : MonoBehaviour
{
    private static readonly int AttackTriggerHash = Animator.StringToHash("AttackTrigger");
    private static readonly int AttackSpeedHash = Animator.StringToHash("AttackSpeed");

    [Tooltip("Radius of the sword hit area.")]
    [SerializeField] private float attackRange = 1f;
    [Tooltip("How far in front of the player (in the facing direction) the hit area is centred.")]
    [SerializeField] private float attackReach = 0.6f;
    [Tooltip("Minimum time between swings.")]
    [SerializeField] private float attackCooldown = 0.32f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Slash animation")]
    [Tooltip("Length of the slash clip in seconds. The clip is sped up whenever swings come faster than this.")]
    [SerializeField] private float slashAnimLength = 0.4167f;

    [Header("Adrenaline (swing boost from chests)")]
    [SerializeField] private Color boostTint = new Color(1f, 0.8f, 0.4f, 1f);
    [SerializeField] private float boostPulseSpeed = 8f;

    protected Animator animator;
    private PlayerMovement _movement;
    private PlayerHealth _health;
    private SpriteRenderer _sprite;
    private float _cooldownTimer;

    private float _boostMultiplier = 1f;
    private float _boostTimer;
    private float _boostDuration;

    public bool IsBoosted => _boostTimer > 0f;
    public float BoostRemaining => Mathf.Max(0f, _boostTimer);
    public float BoostFraction => _boostDuration > 0f ? BoostRemaining / _boostDuration : 0f;
    private float CurrentCooldown => attackCooldown / (IsBoosted ? _boostMultiplier : 1f);

    private void Awake()
    {
        animator = GetComponent<Animator>();
        _movement = GetComponent<PlayerMovement>();
        _health = GetComponent<PlayerHealth>();
        _sprite = GetComponent<SpriteRenderer>();
    }

    // Swings come `multiplier` times faster for `seconds`. Opening a chest calls this.
    public void ApplySwingBoost(float multiplier, float seconds)
    {
        _boostMultiplier = Mathf.Max(1f, multiplier);
        _boostTimer = _boostDuration = seconds;
    }

    public void Attack()
    {
        if (_health != null && _health.IsDead) return;
        if (_cooldownTimer > 0f) return;
        _cooldownTimer = CurrentCooldown;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySwing();

        // finds anything on the enemy layer inside the swing arc in front of the player and damages it
        if (animator != null)
        {
            animator.SetFloat(AttackSpeedHash, Mathf.Max(1f, slashAnimLength / CurrentCooldown));
            animator.SetTrigger(AttackTriggerHash);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(AttackCenter(), attackRange, enemyLayer);

        foreach (var hit in hits)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(attackDamage);
            }
        }
    }

    private Vector2 AttackCenter()
    {
        Vector2 facing = _movement != null ? _movement.Facing : Vector2.down;
        return (Vector2)transform.position + facing * attackReach;
    }

    // Counts the boost down and pulses the player gold while it lasts.
    private void UpdateBoost()
    {
        if (_boostTimer <= 0f) return;
        _boostTimer -= Time.deltaTime;
        if (_sprite == null) return;

        if (_boostTimer > 0f)
        {
            float k = 0.5f + 0.5f * Mathf.Sin(Time.time * boostPulseSpeed);
            _sprite.color = Color.Lerp(Color.white, boostTint, 0.3f + 0.4f * k);
        }
        else
        {
            _sprite.color = Color.white;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // visual debug circle in Scene view, doesn't affect gameplay
        if (_movement == null) _movement = GetComponent<PlayerMovement>();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackCenter(), attackRange);
    }

    // A click on a HUD button (pause, settings...) shouldn't also swing the sword. On phones the
    // engine turns every tap into a fake mouse click, so taps are ignored there and the on-screen
    // Attack button calls Attack() directly instead.
    private static bool ClickIsForUi()
    {
        if (UnityEngine.Device.Application.isMobilePlatform) return true;
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    private void Update()
    {
        _cooldownTimer -= Time.deltaTime;
        UpdateBoost();

        if (Input.GetMouseButtonDown(0) && !ClickIsForUi()) Attack();

        // temporary test
        if (Input.GetKeyDown(KeyCode.T))
        {
            EnemyBase nearest = NearestEnemyFinder.FindNearest(transform.position, EnemyBase.ActiveEnemies);
            if (nearest != null) Debug.Log("Nearest enemy: " + nearest.name);
        }
    }
}
