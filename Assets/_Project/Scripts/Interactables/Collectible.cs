using UnityEngine;

public class Collectible : MonoBehaviour, ICollectable
{
    // Fired only for level pickups (not chest rewards), so objectives can count them separately.
    public static event System.Action<string> OnCollected;

    [SerializeField] private string itemId = "Health Pack";
    [Tooltip("Health restored on pickup.")]
    [SerializeField] private int healAmount = 25;

    // collectibles auto-pick-up on touch rather than needing E, using a trigger collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Collect(other.gameObject);
        }
    }

    public void Collect(GameObject collector)
    {
        Debug.Log(itemId + " collected");
        PlayerInventory inv = collector.GetComponent<PlayerInventory>();
        inv?.AddItem(itemId);
        OnCollected?.Invoke(itemId);

        PlayerHealth health = collector.GetComponent<PlayerHealth>();
        int healed = health != null ? health.Heal(healAmount) : 0;
        HudMessages.Post(healed > 0 ? $"{itemId}  +{healed} HP" : $"{itemId} (health already full)");

        gameObject.SetActive(false);
    }
}