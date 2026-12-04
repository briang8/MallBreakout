using UnityEngine;
using System;
using System.Collections.Generic;

public class EnemyBase : MonoBehaviour, IDamageable
{
    private static readonly int HurtTriggerHash = Animator.StringToHash("HurtTrigger");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    [SerializeField] protected int maxHealth = 50;
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected float detectionRange = 5f;
    [SerializeField] protected float attackRange = 1f;
    [SerializeField] protected int attackDamage = 10;
    [Tooltip("Seconds between attacks once in range.")]
    [SerializeField] protected float attackCooldown = 1.2f;
    [Tooltip("Delay before the first swing after reaching the player, so contact isn't instant damage.")]
    [SerializeField] protected float attackWindup = 0.35f;
    [SerializeField] protected LayerMask obstacleLayer;
    [Tooltip("Seconds between the killing blow and the body being removed. Should cover the Death animation (fall + fade).")]
    [SerializeField] protected float deathCleanupDelay = 1.6f;

    protected int currentHealth;
    protected IEnemyState currentState;
    protected Transform playerTarget;
    protected PlayerHealth playerHealth;
    protected Animator animator;
    protected FacingAnimator facing;
    protected bool isDead;

    public static event Action<EnemyBase> OnEnemyDefeated;
    public static readonly List<EnemyBase> ActiveEnemies = new List<EnemyBase>();

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        ActiveEnemies.Add(this);
        animator = GetComponent<Animator>();
        facing = GetComponent<FacingAnimator>();
    }

    protected virtual void OnDisable()
    {
        ActiveEnemies.Remove(this);
    }

    protected virtual void Start()
    {
        ApplyLevelDifficulty();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    protected virtual void Update()
    {
        if (isDead) return;
        currentState?.Update(this);
    }

    // Scales this enemy's base stats by the level's LevelDifficulty settings (if the scene has one).
    private void ApplyLevelDifficulty()
    {
        LevelDifficulty difficulty = LevelDifficulty.Current;
        if (difficulty == null) return;

        maxHealth = Mathf.Max(1, Mathf.RoundToInt(maxHealth * difficulty.HealthMultiplier));
        currentHealth = maxHealth;
        attackDamage = Mathf.Max(1, Mathf.RoundToInt(attackDamage * difficulty.DamageMultiplier));
        moveSpeed *= difficulty.SpeedMultiplier;
        detectionRange += difficulty.DetectionBonus;
    }

    // Shared by every zombie type's attack: plays the swing and damages the target.
    protected void DealDamage(GameObject target)
    {
        if (animator != null) animator.SetTrigger("AttackTrigger");
        IDamageable damageable = target.GetComponent<IDamageable>();
        damageable?.TakeDamage(attackDamage);
    }

    public bool IsBlocked(Vector2 targetPosition)
    {
        Collider2D hit = Physics2D.OverlapCircle(targetPosition, 0.2f, obstacleLayer);
        return hit != null;
    }

    // Turn to face a direction (snapped to up/down/left/right by FacingAnimator).
    public void Face(Vector2 direction)
    {
        if (facing != null) facing.Face(direction);
    }

    // Turn to face the player, if there is one.
    public void FacePlayer()
    {
        if (playerTarget != null) Face(playerTarget.position - transform.position);
    }

    // Actual speed this frame (0 when standing or blocked) so the walk animation matches movement.
    public void SetMoveSpeed(float worldSpeed)
    {
        if (facing != null) facing.SetSpeed(worldSpeed);
    }

    public void ChangeState(IEnemyState newState)
    {
        if (isDead) return;
        currentState?.Exit(this);
        currentState = newState;
        currentState.Enter(this);
        Debug.Log(gameObject.name + " entered state: " + newState.GetType().Name);
    }

    public void TakeDamage(int amount)
    {
        // A body that is already falling can't be killed (or counted) twice.
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log(gameObject.name + " took " + amount + " damage, health now: " + currentHealth);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayEnemyHit();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (animator != null) animator.SetTrigger(HurtTriggerHash);
    }

    protected virtual void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " defeated");

        SetMoveSpeed(0f);
        if (animator != null) animator.SetBool(IsDeadHash, true);

        // The corpse shouldn't block the player or soak up sword hits.
        foreach (Collider2D col in GetComponents<Collider2D>()) col.enabled = false;
        ActiveEnemies.Remove(this);

        OnEnemyDefeated?.Invoke(this);
        if (SaveManager.Instance != null) SaveManager.Instance.CurrentSave.playerStats.totalEnemiesDefeated++;
        Invoke(nameof(DeactivateAfterDeath), deathCleanupDelay);
    }

    private void DeactivateAfterDeath()
    {
        gameObject.SetActive(false);
    }

    public Transform PlayerTarget => playerTarget;
    public bool PlayerIsDead => playerHealth != null && playerHealth.IsDead;
    public bool IsDead => isDead;
    public float MoveSpeed => moveSpeed;
    public float DetectionRange => detectionRange;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
    public float AttackWindup => attackWindup;
    public int AttackDamage => attackDamage;
}
