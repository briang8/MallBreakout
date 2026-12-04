using UnityEngine;
using UnityEngine.EventSystems;

// One of the on-screen touch buttons. Fires the moment a finger lands on it (not when it lifts, like a
// normal Button) so combat feels responsive, and finds the player itself, so the Canvas prefab works in
// every scene without per-scene wiring. Holding Attack keeps swinging at the sword's own cooldown.
public class TouchActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum Action { Attack, Dash, Heal, Interact }

    [SerializeField] private Action action;
    [Tooltip("Keep firing while the finger stays down (the player's cooldowns still apply).")]
    [SerializeField] private bool repeatWhileHeld;

    private static PlayerCombat _combat;
    private static PlayerAbilities _abilities;
    private static PlayerInteraction _interaction;

    private bool _held;

    public void OnPointerDown(PointerEventData eventData)
    {
        _held = true;
        Fire();
    }

    public void OnPointerUp(PointerEventData eventData) => _held = false;
    public void OnPointerExit(PointerEventData eventData) => _held = false;
    private void OnDisable() => _held = false;

    private void Update()
    {
        if (_held && repeatWhileHeld && Time.timeScale > 0f) Fire();
    }

    private void Fire()
    {
        if (Time.timeScale <= 0f) return; // paused

        switch (action)
        {
            case Action.Attack:
                if (_combat == null) _combat = FindFirstObjectByType<PlayerCombat>();
                if (_combat != null) _combat.Attack();
                break;
            case Action.Dash:
                if (_abilities == null) _abilities = FindFirstObjectByType<PlayerAbilities>();
                if (_abilities != null) _abilities.UseAbility1();
                break;
            case Action.Heal:
                if (_abilities == null) _abilities = FindFirstObjectByType<PlayerAbilities>();
                if (_abilities != null) _abilities.UseAbility2();
                break;
            case Action.Interact:
                if (_interaction == null) _interaction = FindFirstObjectByType<PlayerInteraction>();
                if (_interaction != null) _interaction.OnInteractButtonPressed();
                break;
        }
    }
}
