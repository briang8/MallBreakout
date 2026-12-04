using TMPro;
using UnityEngine;

// Small HUD panel under the health bar that shows while the Adrenaline swing boost is active,
// with a bar that drains as the boost runs out.
public class BuffIndicatorUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [Tooltip("Bar that shrinks from the right as the boost runs out (anchored to the left of its parent).")]
    [SerializeField] private RectTransform fill;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private float fadeSpeed = 8f;

    private PlayerCombat _combat;

    private void Awake()
    {
        if (group != null) group.alpha = 0f;
    }

    private void Update()
    {
        if (_combat == null)
        {
            _combat = FindAnyObjectByType<PlayerCombat>();
            if (_combat == null) return;
        }

        bool active = _combat.IsBoosted;
        if (group != null) group.alpha = Mathf.MoveTowards(group.alpha, active ? 1f : 0f, fadeSpeed * Time.unscaledDeltaTime);
        if (!active) return;

        if (fill != null) fill.anchorMax = new Vector2(_combat.BoostFraction, 1f);
        if (timeText != null) timeText.text = Mathf.CeilToInt(_combat.BoostRemaining) + "s";
    }
}
