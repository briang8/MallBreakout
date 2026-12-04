using UnityEngine;

// One per level scene. Scales every enemy's base stats (set on the zombie prefabs) so later
// levels are harder without needing separate prefabs. Enemies read it when they spawn.
public class LevelDifficulty : MonoBehaviour
{
    [Tooltip("Enemy health is multiplied by this.")]
    [SerializeField, Min(0.1f)] private float healthMultiplier = 1f;
    [Tooltip("Enemy attack damage is multiplied by this.")]
    [SerializeField, Min(0.1f)] private float damageMultiplier = 1f;
    [Tooltip("Enemy move speed is multiplied by this.")]
    [SerializeField, Min(0.1f)] private float speedMultiplier = 1f;
    [Tooltip("Added to every enemy's detection range, in tiles.")]
    [SerializeField] private float detectionBonus = 0f;

    private static LevelDifficulty _current;

    public static LevelDifficulty Current
    {
        get
        {
            if (_current == null) _current = FindFirstObjectByType<LevelDifficulty>();
            return _current;
        }
    }

    public float HealthMultiplier => healthMultiplier;
    public float DamageMultiplier => damageMultiplier;
    public float SpeedMultiplier => speedMultiplier;
    public float DetectionBonus => detectionBonus;

    private void Awake() => _current = this;

    private void OnDestroy()
    {
        if (_current == this) _current = null;
    }
}
