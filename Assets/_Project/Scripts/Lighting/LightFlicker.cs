using UnityEngine;
using UnityEngine.Rendering.Universal;

// Makes a 2D light feel like a real fixture in a mall that has lost most of its power.
//  Steady : a barely visible mains hum.
//  Faulty : works most of the time, then stutters off and on in short bursts.
//  Dying  : mostly dark, sputtering back to life now and then.
//  Screen : the restless brightness of a TV or monitor showing static.
// Every light picks its own random timing, so a row of them never flickers in step.
[RequireComponent(typeof(Light2D))]
public class LightFlicker : MonoBehaviour
{
    public enum Mode { Steady, Faulty, Dying, Screen }

    [SerializeField] private Mode mode = Mode.Steady;
    [Tooltip("How far the hum or screen noise moves the brightness (0 = none).")]
    [SerializeField, Range(0f, 0.5f)] private float noiseAmount = 0.04f;
    [Tooltip("Seconds between stutters for Faulty, or between sputters for Dying.")]
    [SerializeField] private Vector2 eventGap = new Vector2(2.5f, 7f);

    private Light2D _light;
    private float _base;
    private float _seed;
    private float _nextEvent;
    private float _eventEnd;
    private float _stepTimer;
    private bool _stepOn = true;

    public Mode CurrentMode { get => mode; set => mode = value; }

    private void Awake()
    {
        _light = GetComponent<Light2D>();
        _base = _light.intensity;
        _seed = Random.value * 100f;
        _nextEvent = Time.time + Random.Range(eventGap.x, eventGap.y);
    }

    private void Update()
    {
        float t = Time.time;
        float hum = 1f + (Mathf.PerlinNoise(_seed, t * 6f) - 0.5f) * 2f * noiseAmount;

        switch (mode)
        {
            case Mode.Steady:
                _light.intensity = _base * hum;
                break;

            case Mode.Faulty:
                if (t >= _nextEvent)
                {
                    _eventEnd = t + Random.Range(0.25f, 0.9f);
                    _nextEvent = _eventEnd + Random.Range(eventGap.x, eventGap.y);
                }
                _light.intensity = _base * hum * (t < _eventEnd ? Stutter(0.05f) : 1f);
                break;

            case Mode.Dying:
                if (t >= _nextEvent)
                {
                    _eventEnd = t + Random.Range(0.4f, 1.6f);
                    _nextEvent = _eventEnd + Random.Range(eventGap.x, eventGap.y);
                }
                _light.intensity = _base * (t < _eventEnd ? hum * Stutter(0.15f) : 0.06f);
                break;

            case Mode.Screen:
                float n = Mathf.PerlinNoise(_seed, t * 11f);
                float scene = Mathf.PerlinNoise(_seed + 7f, t * 0.6f); // slow "scene changes"
                _light.intensity = _base * (0.75f + 0.35f * scene + (n - 0.5f) * 2f * Mathf.Max(noiseAmount, 0.12f));
                break;
        }
    }

    // Random on/off steps of uneven length, the way a failing tube catches and drops.
    private float Stutter(float offLevel)
    {
        _stepTimer -= Time.deltaTime;
        if (_stepTimer <= 0f)
        {
            _stepOn = !_stepOn;
            _stepTimer = _stepOn ? Random.Range(0.03f, 0.14f) : Random.Range(0.02f, 0.09f);
        }
        return _stepOn ? 1f : offLevel;
    }
}
