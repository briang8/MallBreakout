using UnityEngine;

// Fast and fragile: low health, light but rapid hits, spots the player from further away.
// Stats are set on the prefab in the Inspector.
public class ZombieRunner : EnemyBase, IAttackable
{
    protected override void Start()
    {
        base.Start();
        ChangeState(new IdleState());
    }

    public void PerformAttack(GameObject target)
    {
        Debug.Log(gameObject.name + " lunges at " + target.name);
        DealDamage(target);
    }
}
