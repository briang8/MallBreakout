using UnityEngine;

// Slow, very tough, hits hard and slowly. Stands guard until the player gets close.
// Stats are set on the prefab in the Inspector.
public class ZombieBrute : EnemyBase, IAttackable
{
    [Tooltip("The Brute guards its spot and only chases once the player comes this close.")]
    [SerializeField] private float engageRange = 3f;

    protected override void Start()
    {
        base.Start();
        ChangeState(new DefensiveState());
    }

    protected override void Update()
    {
        // Brute has custom logic: only starts chasing if player enters its short engage range,
        // otherwise it just stands guard (DefensiveState turns it to watch the player).
        if (!isDead && currentState is DefensiveState && playerTarget != null && !PlayerIsDead)
        {
            float distance = Vector2.Distance(transform.position, playerTarget.position);
            if (distance <= engageRange)
            {
                ChangeState(new ChaseState());
                return;
            }
        }

        base.Update();
    }

    public void PerformAttack(GameObject target)
    {
        Debug.Log(gameObject.name + " slams " + target.name);
        DealDamage(target);
    }
}