using UnityEngine;
using UnityEngine.Rendering.Universal;

// The EXIT sign above a level's exit door: dim while the exit is locked,
// then lit and gently pulsing once the objectives are done. Its green glow light follows along,
// so a lit-up exit is easy to spot across a dark store.
[RequireComponent(typeof(SpriteRenderer))]
public class ExitSignLight : MonoBehaviour
{
    [SerializeField] private Color lockedColor = new Color(0.45f, 0.45f, 0.45f, 1f);
    [SerializeField] private Color unlockedColor = Color.white;
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField, Range(0f, 1f)] private float pulseDepth = 0.25f;

    [Header("Glow")]
    [SerializeField] private Light2D glow;
    [SerializeField] private float lockedGlow = 0.2f;
    [SerializeField] private float unlockedGlow = 1.3f;

    private SpriteRenderer _sr;
    private bool _unlocked;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _sr.color = lockedColor;
        if (glow != null) glow.intensity = lockedGlow;
    }

    private void OnEnable() => LevelObjectiveTracker.OnObjectivesCompleted += Unlock;
    private void OnDisable() => LevelObjectiveTracker.OnObjectivesCompleted -= Unlock;

    private void Start()
    {
        if (LevelObjectiveTracker.Current != null && LevelObjectiveTracker.Current.IsComplete) _unlocked = true;
    }

    private void Unlock(LevelObjectiveTracker tracker) => _unlocked = true;

    private void Update()
    {
        if (!_unlocked) return;
        float k = 1f - pulseDepth * (0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed));
        _sr.color = unlockedColor * new Color(k, k, k, 1f);
        if (glow != null) glow.intensity = Mathf.MoveTowards(glow.intensity, unlockedGlow * k, 3f * Time.deltaTime);
    }
}
