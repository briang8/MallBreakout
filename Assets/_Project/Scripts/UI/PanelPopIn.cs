using UnityEngine;

// Small pop-in for menus and overlays: fades the CanvasGroup in and settles the panel
// from slightly larger to its normal size. Uses unscaled time so it works while paused.
[RequireComponent(typeof(CanvasGroup))]
public class PanelPopIn : MonoBehaviour
{
    [Tooltip("The part that scales (usually the centre panel). Leave empty to scale this object.")]
    [SerializeField] private RectTransform target;
    [SerializeField] private float duration = 0.22f;
    [SerializeField] private float startScale = 1.06f;

    private CanvasGroup _group;
    private float _t;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        if (target == null) target = (RectTransform)transform;
    }

    private void OnEnable()
    {
        _t = 0f;
        Apply(0f);
    }

    private void Update()
    {
        if (_t >= duration) return;
        _t += Time.unscaledDeltaTime;
        Apply(Mathf.Clamp01(_t / duration));
    }

    private void Apply(float k)
    {
        float e = 1f - (1f - k) * (1f - k); // ease out
        _group.alpha = e;
        target.localScale = Vector3.one * Mathf.Lerp(startScale, 1f, e);
    }
}
