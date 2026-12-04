using UnityEngine;

// Gentle up-and-down float for pickups so they stand out from the floor clutter.
// The optional shadow stays on the floor and shrinks a little as the pickup rises.
public class FloatBob : MonoBehaviour
{
    [SerializeField] private float height = 0.12f;
    [SerializeField] private float speed = 2.5f;
    [Tooltip("Optional child shadow that stays planted on the floor while the pickup floats.")]
    [SerializeField] private Transform shadow;
    [SerializeField, Range(0f, 0.5f)] private float shadowShrink = 0.2f;

    private Vector3 _start;
    private Vector3 _shadowStart;
    private Vector3 _shadowScale;
    private float _phase;

    private void Start()
    {
        _start = transform.position;
        _phase = Random.value * Mathf.PI * 2f; // so several pickups don't bob in sync
        if (shadow != null)
        {
            _shadowStart = shadow.position;
            _shadowScale = shadow.localScale;
        }
    }

    private void Update()
    {
        float s = Mathf.Sin(Time.time * speed + _phase);
        transform.position = _start + Vector3.up * (s * height);

        if (shadow != null)
        {
            shadow.position = _shadowStart;
            float k = 1f - shadowShrink * (0.5f + 0.5f * s); // smaller when the pickup is at the top
            shadow.localScale = new Vector3(_shadowScale.x * k, _shadowScale.y * k, 1f);
        }
    }
}
