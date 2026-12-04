using UnityEngine;

// A zombie's sounds: idle groans every few seconds while the player is within earshot, plus pain,
// bite and death sounds. Volume falls off with distance and the sound pans left/right with the
// zombie's position on screen, so you can hear one shambling up behind a shelf before you see it.
[RequireComponent(typeof(EnemyBase))]
public class ZombieVoice : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    [Header("Clips")]
    [SerializeField] private AudioClip[] groans;
    [SerializeField] private AudioClip[] hurt;
    [SerializeField] private AudioClip[] attack;
    [SerializeField] private AudioClip[] death;

    [Header("Voice")]
    [Tooltip("Lower for big zombies, higher for fast ones.")]
    [SerializeField] private float basePitch = 1f;
    [SerializeField] private float pitchJitter = 0.08f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.8f;

    [Header("Groans")]
    [SerializeField] private Vector2 groanGap = new Vector2(4f, 9f);
    [Tooltip("Beyond this distance from the player the zombie can't be heard.")]
    [SerializeField] private float hearingRange = 12f;
    [SerializeField] private float panWidth = 8f;

    private EnemyBase _enemy;
    private float _nextGroan;

    private void Awake()
    {
        _enemy = GetComponent<EnemyBase>();
        if (source == null) source = GetComponentInChildren<AudioSource>();
        _nextGroan = Time.time + Random.Range(1f, groanGap.y);
    }

    private void OnEnable()
    {
        _enemy.Damaged += OnDamaged;
        _enemy.Died += OnDied;
        _enemy.Attacked += OnAttacked;
    }

    private void OnDisable()
    {
        _enemy.Damaged -= OnDamaged;
        _enemy.Died -= OnDied;
        _enemy.Attacked -= OnAttacked;
    }

    private void Update()
    {
        if (_enemy.IsDead || Time.time < _nextGroan) return;
        _nextGroan = Time.time + Random.Range(groanGap.x, groanGap.y);
        if (source != null && !source.isPlaying) Play(groans, 0.75f);
    }

    private void OnDamaged(EnemyBase e, int amount)
    {
        if (!e.IsDead) Play(hurt, 1f, interrupt: true);
    }

    private void OnAttacked(EnemyBase e) => Play(attack, 0.9f, interrupt: true);
    private void OnDied(EnemyBase e) => Play(death, 1f, interrupt: true);

    private void Play(AudioClip[] clips, float gain, bool interrupt = false)
    {
        if (source == null || clips == null || clips.Length == 0) return;
        Transform listener = _enemy.PlayerTarget;
        float dist = listener != null ? Vector2.Distance(listener.position, transform.position) : 0f;
        if (dist > hearingRange) return;
        if (source.isPlaying && !interrupt) return;

        float fall = 1f - dist / hearingRange;
        float master = AudioManager.Instance != null ? AudioManager.Instance.SfxVolume : 1f;
        source.Stop();
        source.clip = clips[Random.Range(0, clips.Length)];
        source.pitch = basePitch + Random.Range(-pitchJitter, pitchJitter);
        source.volume = volume * gain * fall * fall * master;
        source.panStereo = listener != null ? Mathf.Clamp((transform.position.x - listener.position.x) / panWidth, -0.8f, 0.8f) : 0f;
        source.Play();
    }
}
