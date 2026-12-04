using UnityEngine;

public class PlayerAbilities : MonoBehaviour
{
    [SerializeField] private MonoBehaviour ability1; // must implement IAbility (Q, dash)
    [SerializeField] private MonoBehaviour ability2; // must implement IAbility (F, heal)

    private float _cooldown1;
    private float _cooldown2;
    private float _cooldownMax1 = 1f;
    private float _cooldownMax2 = 1f;

    public void UseAbility1() => TryUseAbility1();
    public void UseAbility2() => TryUseAbility2();

    // 0 when the ability is ready, 1 right after it was used. Read by the HUD ability slots.
    public float CooldownFraction(int slot)
    {
        float left = slot == 1 ? _cooldown1 : _cooldown2;
        float max = slot == 1 ? _cooldownMax1 : _cooldownMax2;
        return left > 0f ? Mathf.Clamp01(left / max) : 0f;
    }

    public float CooldownRemaining(int slot) => Mathf.Max(0f, slot == 1 ? _cooldown1 : _cooldown2);

    private void Update()
    {
        _cooldown1 -= Time.deltaTime;
        _cooldown2 -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Q)) TryUseAbility1();
        if (Input.GetKeyDown(KeyCode.F)) TryUseAbility2();
    }

    private void TryUseAbility1()
    {
        if (_cooldown1 > 0f) return;
        IAbility a = ability1 as IAbility;
        if (a == null) return;
        a.Activate(gameObject);
        _cooldown1 = _cooldownMax1 = Mathf.Max(0.01f, a.Cooldown);
    }

    private void TryUseAbility2()
    {
        if (_cooldown2 > 0f) return;
        IAbility a = ability2 as IAbility;
        if (a == null) return;
        a.Activate(gameObject);
        _cooldown2 = _cooldownMax2 = Mathf.Max(0.01f, a.Cooldown);
    }
}
