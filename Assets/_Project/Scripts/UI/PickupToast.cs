using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Short message in the corner ("Health Pack +25 HP") that fades out on its own.
// Messages that arrive together queue up and show one after another.
public class PickupToast : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private float showSeconds = 1.8f;
    [SerializeField] private float fadeSeconds = 0.4f;

    private readonly Queue<string> _queue = new Queue<string>();
    private Coroutine _running;

    private void OnEnable()
    {
        HudMessages.OnMessage += Show;
        Door.OnLockedInteract += OnLockedDoor;
        if (group != null) group.alpha = 0f;
    }

    private void OnDisable()
    {
        HudMessages.OnMessage -= Show;
        Door.OnLockedInteract -= OnLockedDoor;
        _queue.Clear();
        _running = null;
    }

    private void OnLockedDoor(Door door) => Show(door.IsLevelExit ? "Exit locked. Finish your objectives first." : "It's locked.");

    public void Show(string message)
    {
        _queue.Enqueue(message);
        if (_running == null) _running = StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        while (_queue.Count > 0)
        {
            messageText.text = _queue.Dequeue();
            yield return Fade(0f, 1f, 0.15f);
            yield return new WaitForSecondsRealtime(showSeconds);
            yield return Fade(1f, 0f, fadeSeconds);
        }
        _running = null;
    }

    private IEnumerator Fade(float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }
        group.alpha = to;
    }
}
