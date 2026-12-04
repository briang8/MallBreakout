using UnityEngine;

using System;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    [SerializeField] private int maxHealth = 100;
    private int _currentHealth;
    private bool _isDead;
    private Animator _animator;

    public static event Action<int, int> OnHealthChanged; // (current, max)
    public static event Action OnPlayerDied;

    public bool IsDead => _isDead;
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => maxHealth;

    public int GetCurrentHealthForTesting() => _currentHealth;

    // Exposes initialization for unit tests
    public void InitializeForTesting()
    {
        _currentHealth = maxHealth;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);
    }

    private void Awake()
    {
        _currentHealth = maxHealth;
        _animator = GetComponent<Animator>();
    }

    public void TakeDamage(int amount)
    {
        if (_isDead || _currentHealth <= 0) return;

        _currentHealth -= amount;
        _currentHealth = Mathf.Max(_currentHealth, 0);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerHit();
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        _isDead = true;
        if (_animator != null) _animator.SetBool(IsDeadHash, true);

        OnPlayerDied?.Invoke();
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.CurrentSave.playerStats.totalDeaths++;
            SaveManager.Instance.Save();
        }
    }

    // Returns how much health was actually restored (0 if already full or dead).
    public int Heal(int amount)
    {
        if (_isDead) return 0;
        int before = _currentHealth;
        _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        return _currentHealth - before;
    }
}
