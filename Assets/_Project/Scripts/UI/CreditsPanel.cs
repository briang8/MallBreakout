using UnityEngine;
using UnityEngine.UI;

// Credits screen. The list scrolls itself slowly from the top; as soon as the player drags
// or uses the mouse wheel it stops and leaves the scrolling to them.
public class CreditsPanel : MonoBehaviour
{
    [SerializeField] private ScrollRect scroll;
    [SerializeField] private float autoScrollSpeed = 40f; // pixels per second
    [SerializeField] private float startDelay = 1.2f;

    private float _wait;
    private bool _manual;
    private float _expected = 1f;

    private void Awake()
    {
        if (scroll != null) scroll.onValueChanged.AddListener(OnScrolled);
    }

    private void OnEnable()
    {
        _wait = startDelay;
        _manual = false;
        _expected = 1f;
        if (scroll != null) scroll.verticalNormalizedPosition = 1f;
    }

    // Any change we didn't make ourselves means the player is scrolling.
    private void OnScrolled(Vector2 pos)
    {
        if (Mathf.Abs(pos.y - _expected) > 0.002f) _manual = true;
    }

    private void Update()
    {
        if (_manual || scroll == null) return;
        if (_wait > 0f) { _wait -= Time.unscaledDeltaTime; return; }

        float overflow = scroll.content.rect.height - scroll.viewport.rect.height;
        if (overflow <= 0f) return;
        _expected = Mathf.Max(0f, scroll.verticalNormalizedPosition - autoScrollSpeed * Time.unscaledDeltaTime / overflow);
        scroll.verticalNormalizedPosition = _expected;
    }

    public void OnCloseClicked() => gameObject.SetActive(false);
}
