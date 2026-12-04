using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Top-left health bar. The slider jumps to the new value straight away; a pale "trail" bar behind it
// drains a moment later so the player can see how much a hit took. Below 30% the heart and fill pulse.
public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [Tooltip("Optional bar behind the fill that catches up after a short delay.")]
    [SerializeField] private RectTransform trail;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image heartIcon;

    [Header("Feel")]
    [SerializeField] private float trailDelay = 0.35f;
    [SerializeField] private float trailSpeed = 0.9f;
    [SerializeField, Range(0f, 1f)] private float lowHealthThreshold = 0.3f;
    [SerializeField] private Color fillColor = new Color(1f, 0.25f, 0.42f);
    [SerializeField] private Color lowColor = new Color(1f, 0.1f, 0.15f);

    private float _target = 1f;
    private float _trailValue = 1f;
    private float _trailWait;
    private Vector3 _heartScale = Vector3.one;

    private void Awake()
    {
        if (heartIcon != null) _heartScale = heartIcon.rectTransform.localScale;
    }

    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += UpdateHealthBar;
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= UpdateHealthBar;
    }

    private void UpdateHealthBar(int current, int max)
    {
        healthSlider.maxValue = max;
        healthSlider.value = current;
        float frac = max > 0 ? (float)current / max : 0f;

        if (frac < _target) _trailWait = trailDelay; // took damage: hold the trail, then drain it
        else _trailValue = Mathf.Max(_trailValue, frac); // healed: trail jumps up with the bar
        _target = frac;

        if (valueText != null) valueText.text = $"{current}<color=#7f8aa3>/{max}</color>";
    }

    private void Update()
    {
        if (trail != null)
        {
            if (_trailWait > 0f) _trailWait -= Time.unscaledDeltaTime;
            else _trailValue = Mathf.MoveTowards(_trailValue, _target, trailSpeed * Time.unscaledDeltaTime);
            trail.anchorMax = new Vector2(_trailValue, trail.anchorMax.y);
        }

        bool low = _target > 0f && _target <= lowHealthThreshold;
        float pulse = low ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f) : 0f;
        if (fillImage != null) fillImage.color = low ? Color.Lerp(fillColor, lowColor, pulse) : fillColor;
        if (heartIcon != null) heartIcon.rectTransform.localScale = _heartScale * (1f + 0.12f * pulse);
    }
}
