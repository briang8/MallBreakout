using System.Collections.Generic;
using UnityEngine;

// A blood pool or splat left on the floor. Picks one of its sprites at random, spreads out quickly
// when it lands, stays for a while, then fades. Only the newest few dozen are kept so a long fight
// can't pile up hundreds of them.
[RequireComponent(typeof(SpriteRenderer))]
public class BloodDecal : MonoBehaviour
{
    private static readonly Queue<BloodDecal> Live = new Queue<BloodDecal>();
    private const int MaxLive = 40;

    [SerializeField] private Sprite[] variants;
    [SerializeField] private float spreadSeconds = 0.35f;
    [SerializeField] private float lifetime = 40f;
    [SerializeField] private float fadeSeconds = 3f;
    [SerializeField] private Vector2 scaleRange = new Vector2(0.85f, 1.15f);

    private SpriteRenderer _sr;
    private float _age;
    private float _targetScale;
    private Color _baseColor;
    private bool _fadingEarly;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _baseColor = _sr.color;
        if (variants != null && variants.Length > 0) _sr.sprite = variants[Random.Range(0, variants.Length)];
        _sr.flipX = Random.value < 0.5f;
        _targetScale = Random.Range(scaleRange.x, scaleRange.y);
        transform.localScale = Vector3.one * (_targetScale * 0.3f);

        Live.Enqueue(this);
        while (Live.Count > MaxLive)
        {
            var oldest = Live.Dequeue();
            if (oldest != null) oldest.FadeNow();
        }
    }

    private void FadeNow()
    {
        if (_fadingEarly) return;
        _fadingEarly = true;
        _age = Mathf.Max(_age, lifetime - fadeSeconds);
    }

    private void Update()
    {
        _age += Time.deltaTime;
        float grow = Mathf.Clamp01(_age / spreadSeconds);
        grow = 1f - (1f - grow) * (1f - grow) * (1f - grow);
        transform.localScale = Vector3.one * (_targetScale * Mathf.Lerp(0.3f, 1f, grow));

        float fadeStart = lifetime - fadeSeconds;
        if (_age > fadeStart)
        {
            float k = 1f - Mathf.Clamp01((_age - fadeStart) / fadeSeconds);
            var c = _baseColor; c.a *= k;
            _sr.color = c;
            if (k <= 0f) Destroy(gameObject);
        }
    }
}
