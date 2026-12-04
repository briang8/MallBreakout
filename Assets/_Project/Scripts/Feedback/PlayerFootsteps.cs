using UnityEngine;

// Plays a footstep every stride while the player walks, using the floor type the scene's
// FootstepSurface reports (tile, wood or concrete). Never repeats the same clip twice in a row.
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private PlayerMovement movement;

    [Header("Clips")]
    [SerializeField] private AudioClip[] tile;
    [SerializeField] private AudioClip[] wood;
    [SerializeField] private AudioClip[] concrete;

    [Header("Feel")]
    [Tooltip("World units walked between steps.")]
    [SerializeField] private float stride = 1.25f;
    [SerializeField, Range(0f, 1f)] private float tileVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float woodVolume = 0.3f;
    [SerializeField, Range(0f, 1f)] private float concreteVolume = 0.45f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);

    private Vector3 _lastPos;
    private float _walked;
    private int _lastIndex = -1;

    private void Awake()
    {
        if (movement == null) movement = GetComponentInParent<PlayerMovement>();
        if (source == null) source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _lastPos = transform.position;
        _walked = stride * 0.6f; // first step comes quickly after starting to move
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        float moved = Vector2.Distance(pos, _lastPos);
        _lastPos = pos;

        bool walking = movement != null && movement.MoveInput.sqrMagnitude > 0.01f && !movement.IsDashing;
        if (!walking || moved > 2f) { _walked = stride * 0.6f; return; } // a teleport (door) isn't a step

        _walked += moved;
        if (_walked < stride) return;
        _walked = 0f;
        Step();
    }

    private void Step()
    {
        AudioClip[] set; float vol;
        switch (FootstepSurface.Current)
        {
            case FootstepSurface.Surface.Wood: set = wood; vol = woodVolume; break;
            case FootstepSurface.Surface.Concrete: set = concrete; vol = concreteVolume; break;
            default: set = tile; vol = tileVolume; break;
        }
        if (source == null || set == null || set.Length == 0) return;

        int i = Random.Range(0, set.Length);
        if (set.Length > 1 && i == _lastIndex) i = (i + 1) % set.Length;
        _lastIndex = i;

        float master = AudioManager.Instance != null ? AudioManager.Instance.SfxVolume : 1f;
        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.PlayOneShot(set[i], vol * master * Random.Range(0.85f, 1f));
    }
}
