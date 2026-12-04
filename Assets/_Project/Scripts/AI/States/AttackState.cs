using UnityEngine;

public class AttackState : IEnemyState
{
    private float _cooldown = 1f;
    private float _timer;

    public void Enter(EnemyBase enemy)
    {
        _timer = 0f;
        enemy.SetMoveSpeed(0f);
        enemy.FacePlayer();
    }

    public void Update(EnemyBase enemy)
    {
        if (enemy.PlayerTarget == null || enemy.PlayerIsDead)
        {
            enemy.ChangeState(new IdleState());
            return;
        }

        float distance = Vector2.Distance(enemy.transform.position, enemy.PlayerTarget.position);
        if (distance > enemy.AttackRange)
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        // Keep turning toward the player so swings always land in the right direction.
        enemy.FacePlayer();

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            IAttackable attacker = enemy as IAttackable;
            attacker?.PerformAttack(enemy.PlayerTarget.gameObject);
            _timer = _cooldown;
        }
    }

    public void Exit(EnemyBase enemy) { }
}
