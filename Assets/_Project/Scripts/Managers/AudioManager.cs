using UnityEngine;

// Central audio playback point for global sounds (music, UI, player hits, pickups). Sounds that
// belong to a place in the world, like zombie voices and footsteps, play from their own sources
// but read SfxVolume from here so the settings slider controls them too.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip playerHitClip;
    [Tooltip("Sword whoosh played on every swing.")]
    [SerializeField] private AudioClip swingClip;
    [SerializeField, Range(0f, 1f)] private float swingVolume = 0.6f;
    [SerializeField] private AudioClip itemPickupClip;
    [SerializeField] private AudioClip uiClickClip;
    [SerializeField] private AudioClip uiHoverClip;
    [SerializeField, Range(0f, 1f)] private float uiHoverVolume = 0.5f;
    [SerializeField] private AudioClip doorOpenClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        PlayMusic();
        ApplySavedVolumes();
    }
    private void ApplySavedVolumes()
    {
        if (SaveManager.Instance == null) return;
        SetMusicVolume(SaveManager.Instance.CurrentSave.settings.musicVolume);
        SetSfxVolume(SaveManager.Instance.CurrentSave.settings.sfxVolume);
 }

    private void OnEnable()
    {
        PlayerInventory.OnItemAdded += HandleItemAdded;
    }

    private void OnDisable()
    {
        PlayerInventory.OnItemAdded -= HandleItemAdded;
    }

    private void HandleItemAdded(string item) => PlaySfx(itemPickupClip);

    public void PlayMusic()
    {
        if (backgroundMusic == null || musicSource == null) return;
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayPlayerHit() => PlaySfx(playerHitClip);
    public void PlaySwing()
    {
        if (swingClip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(swingClip, swingVolume * Random.Range(0.85f, 1f));
    }

    // Zombie voices and footsteps play from their own sources; they scale by this so the SFX slider still works.
    public float SfxVolume => sfxSource != null ? sfxSource.volume : 1f;
    public void PlayUiClick() => PlaySfx(uiClickClip);
    public void PlayUiHover()
    {
        if (uiHoverClip != null && sfxSource != null) sfxSource.PlayOneShot(uiHoverClip, uiHoverVolume);
    }
    public void PlayDoorOpen() => PlaySfx(doorOpenClip);

    public void SetMusicVolume(float value)
    {
        if (musicSource != null) musicSource.volume = value;
    }

    public void SetSfxVolume(float value)
    {
        if (sfxSource != null) sfxSource.volume = value;
    }
}