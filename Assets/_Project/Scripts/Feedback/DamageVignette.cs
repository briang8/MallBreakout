using UnityEngine;
using UnityEngine.UI;

// Red glow around the screen edges: a sharp flash whenever the player is hurt, and a slow
// heartbeat pulse while health is low.
[RequireComponent(typeof(Image))]
public class DamageVignette : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float hitAlpha = 0.65f;
    [SerializeField] private float hitFade = 0.6f;
    [SerializeField, Range(0f, 1f)] private float lowHealthThreshold = 0.3f;
    [SerializeField, Range(0f, 1f)] private float lowPulseAlpha = 0.28f;
    [SerializeField] private float heartbeatSpeed = 4.5f;

    private Image _image;
    private float _flash;
    private int _lastHealth = -1;
    private float _fraction = 1f;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _image.raycastTarget = false;
        SetAlpha(0f);
    }

    private void OnEnable() => PlayerHealth.OnHealthChanged += OnHealthChanged;
    private void OnDisable() => PlayerHealth.OnHealthChanged -= OnHealthChanged;

    private void OnHealthChanged(int current, int max)
    {
        if (_lastHealth >= 0 && current < _lastHealth)
        {
            float hurt = Mathf.Clamp01((_lastHealth - current) / (float)Mathf.Max(1, max) * 5f);
            _flash = Mathf.Max(_flash, Mathf.Lerp(0.5f, 1f, hurt));
        }
        _lastHealth = current;
        _fraction = max > 0 ? (float)current / max : 0f;
    }

    private void Update()
    {
        _flash = Mathf.MoveTowards(_flash, 0f, Time.unscaledDeltaTime / Mathf.Max(0.01f, hitFade));
        float pulse = 0f;
        if (_fraction > 0f && _fraction <= lowHealthThreshold)
        {
            // Two quick beats then a rest, like a heartbeat.
            float t = Mathf.Repeat(Time.unscaledTime * heartbeatSpeed / 4f, 1f);
            float beat = Mathf.Max(Mathf.Exp(-60f * (t - 0.05f) * (t - 0.05f)), 0.7f * Mathf.Exp(-60f * (t - 0.25f) * (t - 0.25f)));
            float severity = 1f - _fraction / lowHealthThreshold;
            pulse = lowPulseAlpha * (0.45f + 0.55f * beat) * Mathf.Lerp(0.6f, 1f, severity);
        }
        SetAlpha(Mathf.Max(pulse, hitAlpha * _flash * _flash));
    }

    private void SetAlpha(float a)
    {
        var c = _image.color; c.a = a;
        _image.color = c;
    }
}
