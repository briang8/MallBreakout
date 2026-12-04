using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

// Sits on the scene's follow camera. Shake() adds "trauma" that drives the camera's Perlin noise and
// eases off on its own; HitStop() freezes the game for a few frames so heavy hits land with weight.
// Both are static so any script can call CameraShake.Shake(0.3f) without needing a reference.
public class CameraShake : MonoBehaviour
{
    private static CameraShake _instance;

    [SerializeField] private CinemachineBasicMultiChannelPerlin noise;
    [Tooltip("Noise amplitude at full trauma.")]
    [SerializeField] private float maxAmplitude = 1.4f;
    [SerializeField] private float maxFrequency = 3.5f;
    [Tooltip("Trauma lost per second.")]
    [SerializeField] private float recovery = 2.2f;

    private float _trauma;
    private bool _stopping;
    private const float StopScale = 0.02f;

    private void Awake()
    {
        _instance = this;
        if (noise == null) noise = GetComponent<CinemachineBasicMultiChannelPerlin>();
        Apply();
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
        if (_stopping && Mathf.Approximately(Time.timeScale, StopScale)) Time.timeScale = 1f;
    }

    public static void Shake(float trauma)
    {
        if (_instance == null) return;
        _instance._trauma = Mathf.Clamp01(_instance._trauma + trauma);
    }

    public static void HitStop(float seconds)
    {
        if (_instance == null || _instance._stopping) return;
        if (!Mathf.Approximately(Time.timeScale, 1f)) return; // paused or in slow-mo: leave it alone
        _instance.StartCoroutine(_instance.Stop(seconds));
    }

    private IEnumerator Stop(float seconds)
    {
        _stopping = true;
        Time.timeScale = StopScale;
        yield return new WaitForSecondsRealtime(seconds);
        // Only undo our own freeze; if the game was paused meanwhile, the pause owns timeScale now.
        if (Mathf.Approximately(Time.timeScale, StopScale)) Time.timeScale = 1f;
        _stopping = false;
    }

    private void Update()
    {
        if (_trauma <= 0f) return;
        _trauma = Mathf.Max(0f, _trauma - recovery * Time.unscaledDeltaTime);
        Apply();
    }

    private void Apply()
    {
        if (noise == null) return;
        float s = _trauma * _trauma; // squared feels punchy at the top and settles smoothly
        noise.AmplitudeGain = maxAmplitude * s;
        noise.FrequencyGain = Mathf.Lerp(1f, maxFrequency, s);
    }
}
