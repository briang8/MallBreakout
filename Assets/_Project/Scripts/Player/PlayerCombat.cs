using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private static readonly int AttackTriggerHash = Animator.StringToHash("AttackTrigger");

    [Tooltip("Radius of the sword hit area.")]
    [SerializeField] private float attackRange = 1f;
    [Tooltip("How far in front of the player (in the facing direction) the hit area is centred.")]
    [SerializeField] private float attackReach = 0.6f;
    [Tooltip("Minimum time between swings. Matches the slash animation length.")]
    [SerializeField] private float attackCooldown = 0.4f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private LayerMask enemyLayer;

    protected Animator animator;
    private PlayerMovement _movement;
    private PlayerHealth _health;
    private float _cooldownTimer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        _movement = GetComponent<PlayerMovement>();
        _health = GetComponent<PlayerHealth>();
    }

    public void Attack()
    {
        if (_health != null && _health.IsDead) return;
        if (_cooldownTimer > 0f) return;
        _cooldownTimer = attackCooldown;

        // finds anything on the enemy layer inside the swing arc in front of the player and damages it
        Debug.Log("Attacking!");

        if (animator != null) animator.SetTrigger(AttackTriggerHash);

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

    private void OnDrawGizmosSelected()
    {
        // visual debug circle in Scene view, doesn't affect gameplay
        if (_movement == null) _movement = GetComponent<PlayerMovement>();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackCenter(), attackRange);
    }

    private void Update()
    {
        _cooldownTimer -= Time.deltaTime;

        if (Input.GetMouseButtonDown(0)) Attack();

        // temporary test
        if (Input.GetKeyDown(KeyCode.T))
        {
            EnemyBase nearest = NearestEnemyFinder.FindNearest(transform.position, EnemyBase.ActiveEnemies);
            if (nearest != null) Debug.Log("Nearest enemy: " + nearest.name);
        }
    }
}
