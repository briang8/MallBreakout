using UnityEngine;
using UnityEngine.SceneManagement;

// A store entrance in the mall corridor. Walking up shows a prompt; pressing interact
// fades into that store's level if it's unlocked. The icon beside the door shows
// whether the store is locked, the next one to clear, or already cleared.
[RequireComponent(typeof(Collider2D))]
public class HubDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private int levelIndex = 1;

    [Header("Status icon")]
    [SerializeField] private SpriteRenderer statusIcon;
    [SerializeField] private Sprite lockedIcon;
    [SerializeField] private Sprite availableIcon;
    [SerializeField] private Sprite clearedIcon;
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 3f;

    private bool _unlocked;
    private bool _completed;
    private Vector3 _iconRest;

    public int LevelIndex => levelIndex;

    private void Start()
    {
        LevelManager lm = LevelManager.Instance;
        // Without the Bootstrap managers (scene opened directly in the editor) every store is open.
        _unlocked = lm == null || lm.IsUnlocked(levelIndex);
        _completed = lm != null && lm.IsCompleted(levelIndex);

        if (statusIcon != null)
        {
            _iconRest = statusIcon.transform.localPosition;
            statusIcon.sprite = !_unlocked ? lockedIcon : _completed ? clearedIcon : availableIcon;
        }
    }

    private void Update()
    {
        // Only the store to do next bobs, so it catches the eye.
        if (statusIcon == null || !_unlocked || _completed) return;
        statusIcon.transform.localPosition = _iconRest + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    private string StoreName => LevelManager.StoreName(levelIndex).ToUpperInvariant();

    private string PromptText()
    {
        if (!_unlocked) return $"LOCKED  -  CLEAR THE {LevelManager.StoreName(levelIndex - 1).ToUpperInvariant()} FIRST";
        return _completed ? $"[E]  REPLAY {StoreName}" : $"[E]  ENTER {StoreName}";
    }

    public void Interact()
    {
        if (!_unlocked)
        {
            HudMessages.Post($"The {LevelManager.StoreName(levelIndex)} is locked. Clear the {LevelManager.StoreName(levelIndex - 1)} first.");
            return;
        }

        InteractPrompt.Hide(this);
        if (LevelManager.Instance != null) LevelManager.Instance.LoadLevel(levelIndex);
        else SceneManager.LoadScene(LevelManager.SceneName(levelIndex));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) InteractPrompt.Show(this, PromptText());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) InteractPrompt.Hide(this);
    }
}
