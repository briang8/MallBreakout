using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Chest : MonoBehaviour, IInteractable
{
    public static event System.Action OnChestOpened;

    [SerializeField] private string itemId = "First Aid Kit";
    [Tooltip("Health restored when the chest is opened. Set high to fully heal.")]
    [SerializeField] private int healAmount = 100;

    [Header("Adrenaline")]
    [Tooltip("How many times faster the player swings after opening the chest.")]
    [SerializeField] private float swingBoostMultiplier = 1.6f;
    [SerializeField] private float swingBoostSeconds = 12f;

    [Header("Glow")]
    [Tooltip("Soft light that marks an unopened crate in the dark; fades out once it's looted.")]
    [SerializeField] private Light2D glow;
    [SerializeField] private float glowFadeSeconds = 0.8f;

    private bool _isOpened = false;
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void Interact()
    {
        if (_isOpened) return;
        _isOpened = true;

        if (glow != null) StartCoroutine(FadeGlow());

        PlayerInventory inv = Object.FindAnyObjectByType<PlayerInventory>();
        inv?.AddItem(itemId);

        PlayerHealth health = Object.FindAnyObjectByType<PlayerHealth>();
        int healed = health != null ? health.Heal(healAmount) : 0;
        HudMessages.Post(healed > 0 ? $"{itemId}: health restored (+{healed} HP)" : $"{itemId}: health already full");

        PlayerCombat combat = Object.FindAnyObjectByType<PlayerCombat>();
        if (combat != null && swingBoostSeconds > 0f)
        {
            combat.ApplySwingBoost(swingBoostMultiplier, swingBoostSeconds);
            HudMessages.Post($"Adrenaline! Faster swings for {swingBoostSeconds:0}s");
        }

        // Fire the Animator trigger set up in Chest Controller
        if (_animator != null)
        {
            _animator.SetTrigger("OpenTrigger");
        }

        OnChestOpened?.Invoke();
    }

    private IEnumerator FadeGlow()
    {
        float start = glow.intensity;
        for (float t = 0f; t < glowFadeSeconds; t += Time.deltaTime)
        {
            glow.intensity = Mathf.Lerp(start, 0f, t / glowFadeSeconds);
            yield return null;
        }
        glow.enabled = false;
    }
}
