using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Full-screen black overlay that fades out, loads the next scene, then fades back in.
// Lives in the Bootstrap scene next to the other managers and survives scene loads.
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] private CanvasGroup group;
    [SerializeField] private float fadeOutSeconds = 0.35f;
    [SerializeField] private float fadeInSeconds = 0.5f;

    private bool _busy;

    public bool IsFading => _busy;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SetAlpha(0f);
    }

    public void FadeToScene(string sceneName)
    {
        if (_busy) return;
        StartCoroutine(FadeRoutine(sceneName));
    }

    private IEnumerator FadeRoutine(string sceneName)
    {
        _busy = true;
        group.blocksRaycasts = true;

        yield return Fade(0f, 1f, fadeOutSeconds);

        Time.timeScale = 1f;
        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
        while (!load.isDone) yield return null;
        yield return null; // let the new scene run its first frame behind the black screen

        yield return Fade(1f, 0f, fadeInSeconds);

        group.blocksRaycasts = false;
        _busy = false;
    }

    private IEnumerator Fade(float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            SetAlpha(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)));
            yield return null;
        }
        SetAlpha(to);
    }

    private void SetAlpha(float a)
    {
        if (group != null) group.alpha = a;
    }
}
