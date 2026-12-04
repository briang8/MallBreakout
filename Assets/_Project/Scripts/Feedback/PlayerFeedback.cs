using UnityEngine;

// What getting hit feels like for the player: a red flash on the character, a hard camera shake
// and a short hit-stop. The red screen edges come from DamageVignette in the HUD.
public class PlayerFeedback : MonoBehaviour
{
    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private Color hurtColor = new Color(1f, 0.22f, 0.22f, 0.9f);
    [SerializeField] private float flashTime = 0.16f;
    [SerializeField] private float hurtShake = 0.45f;
    [SerializeField] private float hurtHitStop = 0.05f;
    [SerializeField] private float deathShake = 0.7f;

    private int _last = -1;

    private void Awake()
    {
        if (hitFlash == null) hitFlash = GetComponentInChildren<HitFlash>(true);
    }

    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += OnHealthChanged;
        PlayerHealth.OnPlayerDied += OnDied;
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= OnHealthChanged;
        PlayerHealth.OnPlayerDied -= OnDied;
    }

    private void OnHealthChanged(int current, int max)
    {
        if (_last >= 0 && current < _last)
        {
            if (hitFlash != null) hitFlash.Flash(hurtColor, flashTime);
            CameraShake.Shake(hurtShake);
            if (current > 0) CameraShake.HitStop(hurtHitStop);
        }
        _last = current;
    }

    private void OnDied() => CameraShake.Shake(deathShake);
}
