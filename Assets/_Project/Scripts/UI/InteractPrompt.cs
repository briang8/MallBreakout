using TMPro;
using UnityEngine;

// Small "[E] Enter Supermarket" prompt at the bottom of the screen. Whatever the player is standing
// next to calls Show() with itself as the owner and Hide() when the player walks away.
public class InteractPrompt : MonoBehaviour
{
    private static InteractPrompt _instance;

    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private float fadeSpeed = 10f;

    private object _owner;

    private void Awake()
    {
        _instance = this;
        if (group != null) group.alpha = 0f;
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    public static void Show(object owner, string text)
    {
        if (_instance == null) return;
        _instance._owner = owner;
        if (_instance.label != null) _instance.label.text = text;
    }

    public static void Hide(object owner)
    {
        if (_instance != null && _instance._owner == owner) _instance._owner = null;
    }

    private void Update()
    {
        if (group == null) return;
        float target = _owner != null ? 1f : 0f;
        group.alpha = Mathf.MoveTowards(group.alpha, target, fadeSpeed * Time.unscaledDeltaTime);
    }
}
