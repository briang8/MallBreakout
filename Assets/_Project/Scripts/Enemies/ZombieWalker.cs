using UnityEngine;

// The baseline zombie: average health and damage, slow shamble, chases on sight.
// Stats are set on the prefab in the Inspector.
public class ZombieWalker : EnemyBase, IAttackable
{
    protected override void Start()
    {
        base.Start();
        ChangeState(new IdleState());
    }

    public void PerformAttack(GameObject target)
    {
        Debug.Log(gameObject.name + " attacks " + target.name);
        DealDamage(target);
    }
}
