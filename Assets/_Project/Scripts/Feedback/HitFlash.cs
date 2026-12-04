using UnityEngine;

// Lives on a child "Flash" renderer that mirrors the character's sprite every frame, drawn with the
// SpriteFlash material as a flat silhouette. Flash() lights it up for a moment, so hits read
// clearly even in the darkest corner of a store.
[RequireComponent(typeof(SpriteRenderer))]
public class HitFlash : MonoBehaviour
{
    [Tooltip("The character's main sprite renderer to copy.")]
    [SerializeField] private SpriteRenderer source;
    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private float defaultDuration = 0.1f;

    private SpriteRenderer _flash;
    private Color _color;
    private float _duration;
    private float _timer;

    private void Awake()
    {
        _flash = GetComponent<SpriteRenderer>();
        if (source == null && transform.parent != null) source = transform.parent.GetComponent<SpriteRenderer>();
        _flash.enabled = false;
    }

    public void Flash() => Flash(defaultColor, defaultDuration);

    public void Flash(Color color, float duration)
    {
        _color = color;
        _duration = Mathf.Max(0.01f, duration);
        _timer = _duration;
        _flash.enabled = true;
        Sync();
    }

    private void LateUpdate()
    {
        if (_timer <= 0f) return;
        _timer -= Time.unscaledDeltaTime; // keeps fading during hit-stop
        if (_timer <= 0f) { _flash.enabled = false; return; }
        Sync();
    }

    private void Sync()
    {
        if (source == null) return;
        _flash.sprite = source.sprite;
        _flash.flipX = source.flipX;
        _flash.flipY = source.flipY;
        _flash.sortingLayerID = source.sortingLayerID;
        _flash.sortingOrder = source.sortingOrder + 1;
        float k = _timer / _duration;
        var c = _color;
        c.a *= Mathf.Clamp01(k * 1.5f) * source.color.a;
        _flash.color = c;
    }
}
