using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    // Fired when the player tries a locked door, so the HUD can explain why it won't open.
    public static event System.Action<Door> OnLockedInteract;

    [SerializeField] private bool requiresKey = false;
    [SerializeField] private string requiredKeyId = "";
    [SerializeField] private bool isLevelExit = false; 
    private bool _isOpen = false;

    public void Interact()
    {
        if (_isOpen) return;

        if (requiresKey && !InventoryHasKey())
        {
            Debug.Log("Door is locked, requires: " + requiredKeyId);
            OnLockedInteract?.Invoke(this);
            return;
        }

        Open();
    }

    private bool InventoryHasKey()
    {
        PlayerInventory inv = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>();
        return inv != null && inv.HasItem(requiredKeyId);
    }

    private void Open()
    {
        _isOpen = true;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayDoorOpen();

        if (isLevelExit)
        {
            if (LevelManager.Instance != null) LevelManager.Instance.CompleteCurrentLevel();
            else
            {
                // Level opened directly in the Editor (no Bootstrap managers): still show the end panel.
                GameStateUI ui = Object.FindFirstObjectByType<GameStateUI>();
                if (ui != null) ui.ShowLevelComplete();
            }
        }
    }

    public bool IsLevelExit => isLevelExit;
    public bool IsLocked => requiresKey && !_isOpen;

    public void SetLocked(bool locked)
    {
        requiresKey = locked;
    }
}