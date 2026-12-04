using UnityEngine;

public class DefensiveState : IEnemyState
{
    public void Enter(EnemyBase enemy)
    {
        enemy.SetMoveSpeed(0f);
        Debug.Log(enemy.name + " is guarding");
    }

    public void Update(EnemyBase enemy)
    {
        // Brute holds position (ZombieBrute decides when to engage), but turns
        // to watch the player once they come within detection range.
        if (enemy.PlayerTarget == null || enemy.PlayerIsDead) return;

        float distance = Vector2.Distance(enemy.transform.position, enemy.PlayerTarget.position);
        if (distance <= enemy.DetectionRange)
        {
            enemy.FacePlayer();
        }
    }

    public void Exit(EnemyBase enemy) { }
}
