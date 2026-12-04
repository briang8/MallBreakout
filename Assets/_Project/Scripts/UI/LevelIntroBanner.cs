using System.Collections;
using TMPro;
using UnityEngine;

// Level title that fades in at the centre of the screen when a level starts, holds for a
// moment, then fades away. The text for each level is set on this component in the scene.
public class LevelIntroBanner : MonoBehaviour
{
    [SerializeField] private string levelLabel = "LEVEL 1";
    [SerializeField] private string levelName = "SUPERMARKET";
    [SerializeField] private string hint = "Clear the floor. Find the exit.";

    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private RectTransform underline;
    [SerializeField] private CanvasGroup group;

    [SerializeField] private float startDelay = 0.3f;
    [SerializeField] private float fadeInSeconds = 0.45f;
    [SerializeField] private float holdSeconds = 2.2f;
    [SerializeField] private float fadeOutSeconds = 0.7f;

    private float _underlineWidth;

    private void Awake()
    {
        if (labelText != null) labelText.text = levelLabel;
        if (nameText != null) nameText.text = levelName;
        if (hintText != null) hintText.text = hint;
        if (underline != null) _underlineWidth = underline.sizeDelta.x;
        if (group != null)
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }
    }

    private void Start()
    {
        if (group != null) StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        yield return new WaitForSecondsRealtime(startDelay);

        RectTransform rt = (RectTransform)transform;
        for (float t = 0f; t < fadeInSeconds; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / fadeInSeconds);
            group.alpha = k;
            rt.localScale = Vector3.one * Mathf.Lerp(1.12f, 1f, k);
            SetUnderline(k);
            yield return null;
        }
        group.alpha = 1f;
        rt.localScale = Vector3.one;
        SetUnderline(1f);

        yield return new WaitForSecondsRealtime(holdSeconds);

        for (float t = 0f; t < fadeOutSeconds; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - t / fadeOutSeconds;
            yield return null;
        }
        group.alpha = 0f;
        gameObject.SetActive(false);
    }

    private void SetUnderline(float k)
    {
        if (underline == null) return;
        underline.sizeDelta = new Vector2(_underlineWidth * k, underline.sizeDelta.y);
    }
}
