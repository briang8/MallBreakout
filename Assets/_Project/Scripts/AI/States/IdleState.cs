using UnityEngine;

public class IdleState : IEnemyState
{
    public void Enter(EnemyBase enemy)
    {
        // Stand still, keeping whatever direction the zombie last faced.
        enemy.SetMoveSpeed(0f);
    }

    public void Update(EnemyBase enemy)
    {
        if (enemy.PlayerTarget == null || enemy.PlayerIsDead) return;

        float distance = Vector2.Distance(enemy.transform.position, enemy.PlayerTarget.position);
        if (distance <= enemy.DetectionRange)
        {
            enemy.ChangeState(new ChaseState());
        }
    }

    public void Exit(EnemyBase enemy) { }
}
