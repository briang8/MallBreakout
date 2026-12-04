using UnityEngine;

// Slow drift for the main menu backdrop so the title screen doesn't sit perfectly still.
public class MenuBackdropDrift : MonoBehaviour
{
    [SerializeField] private float zoom = 1.08f;
    [SerializeField] private Vector2 panPixels = new Vector2(40f, 18f);
    [SerializeField] private float period = 28f; // seconds for one full loop

    private RectTransform _rt;
    private Vector2 _start;

    private void Awake()
    {
        _rt = (RectTransform)transform;
        _start = _rt.anchoredPosition;
        _rt.localScale = Vector3.one * zoom;
    }

    private void Update()
    {
        float a = Time.unscaledTime * Mathf.PI * 2f / period;
        _rt.anchoredPosition = _start + new Vector2(Mathf.Sin(a) * panPixels.x, Mathf.Sin(a * 0.5f) * panPixels.y);
    }
}
