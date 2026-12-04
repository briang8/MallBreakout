using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public static event System.Action OnChestOpened;

    [SerializeField] private string itemId = "First Aid Kit";
    [Tooltip("Health restored when the chest is opened. Set high to fully heal.")]
    [SerializeField] private int healAmount = 100;
    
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

        Debug.Log("Chest opened, received: " + itemId);
        
        PlayerInventory inv = Object.FindAnyObjectByType<PlayerInventory>();
        inv?.AddItem(itemId);

        PlayerHealth health = Object.FindAnyObjectByType<PlayerHealth>();
        int healed = health != null ? health.Heal(healAmount) : 0;
        HudMessages.Post(healed > 0 ? $"{itemId}: health restored (+{healed} HP)" : $"{itemId}: health already full");

        // Fire the Animator trigger set up in Chest Controller
        if (_animator != null)
        {
            _animator.SetTrigger("OpenTrigger");
        }

        OnChestOpened?.Invoke();
    }
}