using UnityEngine;

// Everything a zombie does to sell a hit: white flash, a spray of blood away from the player,
// the odd splat on the floor, knockback, a little camera shake, and on the killing blow a heavier
// shake, a hit-stop and a pool of blood left where it fell.
[RequireComponent(typeof(EnemyBase))]
public class EnemyFeedback : MonoBehaviour
{
    [SerializeField] private HitFlash hitFlash;

    [Header("Blood")]
    [SerializeField] private ParticleSystem bloodBurst;
    [SerializeField] private BloodDecal bloodSplat;
    [SerializeField] private BloodDecal bloodPool;
    [SerializeField, Range(0f, 1f)] private float splatChance = 0.6f;
    [Tooltip("Height of the chest above the feet pivot, where blood sprays from.")]
    [SerializeField] private float chestHeight = 0.55f;

    [Header("Knockback")]
    [SerializeField] private float knockbackDistance = 0.35f;
    [SerializeField] private float knockbackTime = 0.12f;

    [Header("Camera")]
    [SerializeField] private float hitShake = 0.18f;
    [SerializeField] private float killShake = 0.32f;
    [SerializeField] private float killHitStop = 0.06f;

    private EnemyBase _enemy;

    private void Awake()
    {
        _enemy = GetComponent<EnemyBase>();
        if (hitFlash == null) hitFlash = GetComponentInChildren<HitFlash>(true);
    }

    private void OnEnable()
    {
        _enemy.Damaged += OnDamaged;
        _enemy.Died += OnDied;
    }

    private void OnDisable()
    {
        _enemy.Damaged -= OnDamaged;
        _enemy.Died -= OnDied;
    }

    private Vector2 AwayFromPlayer()
    {
        if (_enemy.PlayerTarget == null) return Random.insideUnitCircle.normalized;
        Vector2 d = transform.position - _enemy.PlayerTarget.position;
        return d.sqrMagnitude > 0.0001f ? d.normalized : Vector2.up;
    }

    private void OnDamaged(EnemyBase enemy, int amount)
    {
        Vector2 away = AwayFromPlayer();
        if (hitFlash != null) hitFlash.Flash();
        SprayBlood(away, 1f);
        if (bloodSplat != null && Random.value < splatChance)
            SpawnDecal(bloodSplat, (Vector2)transform.position + away * Random.Range(0.3f, 0.8f) + Random.insideUnitCircle * 0.15f);
        if (!enemy.IsDead) enemy.Knockback(away * knockbackDistance, knockbackTime);
        CameraShake.Shake(hitShake);
    }

    private void OnDied(EnemyBase enemy)
    {
        SprayBlood(AwayFromPlayer(), 1.8f);
        if (bloodPool != null) SpawnDecal(bloodPool, (Vector2)transform.position + Vector2.up * 0.05f);
        CameraShake.Shake(killShake);
        CameraShake.HitStop(killHitStop);
    }

    private void SprayBlood(Vector2 dir, float amount)
    {
        if (bloodBurst == null) return;
        var pos = transform.position + Vector3.up * chestHeight;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        var ps = Instantiate(bloodBurst, pos, Quaternion.Euler(0f, 0f, angle));
        var emission = ps.emission;
        if (emission.burstCount > 0)
        {
            var b = emission.GetBurst(0);
            bool single = b.count.mode == ParticleSystemCurveMode.Constant;
            float lo = single ? b.count.constant : b.count.constantMin;
            float hi = single ? b.count.constant : b.count.constantMax;
            b.count = new ParticleSystem.MinMaxCurve(lo * amount, hi * amount);
            emission.SetBurst(0, b);
        }
        ps.Play();
    }

    private static void SpawnDecal(BloodDecal prefab, Vector2 pos) => Instantiate(prefab, pos, Quaternion.identity);
}
