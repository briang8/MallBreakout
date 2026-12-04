using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One square ability slot in the HUD (dash on Q, heal on F). A radial overlay drains as the
// cooldown runs out, the seconds left show in the middle, and the frame flashes when it's ready again.
public class AbilitySlotUI : MonoBehaviour
{
    [Tooltip("1 = ability1 on the player (Q), 2 = ability2 (F).")]
    [SerializeField] private int slot = 1;
    [SerializeField] private Image cooldownOverlay;   // Image Type: Filled, Radial 360
    [SerializeField] private TextMeshProUGUI secondsText;
    [SerializeField] private Image frame;
    [SerializeField] private Image icon;
    [SerializeField] private Color readyColor = new Color(0.25f, 0.94f, 1f);
    [SerializeField] private Color coolingColor = new Color(0.35f, 0.4f, 0.48f);
    [SerializeField] private float flashTime = 0.35f;

    private PlayerAbilities _abilities;
    private bool _wasCooling;
    private float _flash;

    private void Update()
    {
        if (_abilities == null)
        {
            _abilities = FindAnyObjectByType<PlayerAbilities>();
            if (_abilities == null) return;
        }

        float f = _abilities.CooldownFraction(slot);
        bool cooling = f > 0f;
        if (cooldownOverlay != null) cooldownOverlay.fillAmount = f;
        if (secondsText != null)
        {
            secondsText.gameObject.SetActive(cooling);
            if (cooling) secondsText.text = Mathf.CeilToInt(_abilities.CooldownRemaining(slot)).ToString();
        }
        if (icon != null) icon.color = cooling ? new Color(1f, 1f, 1f, 0.28f) : Color.white;

        if (_wasCooling && !cooling) _flash = flashTime;
        _wasCooling = cooling;

        if (frame != null)
        {
            _flash = Mathf.Max(0f, _flash - Time.unscaledDeltaTime);
            Color c = cooling ? coolingColor : readyColor;
            if (_flash > 0f) c = Color.Lerp(c, Color.white, _flash / flashTime);
            frame.color = c;
        }
    }
}
