using UnityEngine;

// Seeks the player with simple obstacle-avoiding steering.
// If the straight line is blocked, it tries directions rotated away from it in widening
// angles and takes the first clear one. Once it picks a side (left or right) it sticks
// with that side for a moment, so it slides around a shelf instead of jittering at it.
public class ChaseState : IEnemyState
{
    private static readonly float[] ProbeAngles = { 0f, 25f, 50f, 75f, 100f, 130f };
    private const float LookAhead = 0.35f;      // how far ahead to check, so turns start before contact
    private const float SideCommitTime = 0.6f;  // seconds to keep steering around the same side

    private int _side;          // +1 = steer left (counter-clockwise), -1 = steer right, 0 = undecided
    private float _sideTimer;

    public void Enter(EnemyBase enemy)
    {
        // Start undecided; ChooseDirection picks a side the first time the path is blocked.
        _side = 0;
        _sideTimer = 0f;
    }

    public void Update(EnemyBase enemy)
    {
        if (enemy.PlayerTarget == null || enemy.PlayerIsDead)
        {
            enemy.ChangeState(new IdleState());
            return;
        }

        Vector2 position = enemy.transform.position;
        Vector2 toPlayer = (Vector2)enemy.PlayerTarget.position - position;
        float distance = toPlayer.magnitude;

        if (distance <= enemy.AttackRange)
        {
            enemy.ChangeState(new AttackState());
            return;
        }

        if (distance > enemy.DetectionRange)
        {
            enemy.ChangeState(new IdleState());
            return;
        }

        Vector2 desired = toPlayer / distance;
        float step = enemy.MoveSpeed * Time.deltaTime;
        Vector2 moveDir = ChooseDirection(enemy, position, desired, step);

        bool moved = moveDir != Vector2.zero;
        if (moved)
        {
            enemy.transform.position = position + moveDir * step;
        }

        // Face where it's walking; if completely stuck, face the player.
        enemy.Face(moved ? moveDir : desired);
        enemy.SetMoveSpeed(moved ? enemy.MoveSpeed : 0f);

        if (_sideTimer > 0f)
        {
            _sideTimer -= Time.deltaTime;
            if (_sideTimer <= 0f) _side = 0;
        }
    }

    private Vector2 ChooseDirection(EnemyBase enemy, Vector2 position, Vector2 desired, float step)
    {
        int firstSide = _side != 0 ? _side : ((enemy.GetInstanceID() & 1) == 0 ? 1 : -1);

        foreach (float angle in ProbeAngles)
        {
            if (angle == 0f)
            {
                if (IsClear(enemy, position, desired, step)) return desired;
                continue;
            }

            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? firstSide : -firstSide;
                Vector2 dir = Rotate(desired, angle * side);
                if (!IsClear(enemy, position, dir, step)) continue;

                _side = side;
                _sideTimer = SideCommitTime;
                return dir;
            }
        }

        return Vector2.zero;
    }

    private static bool IsClear(EnemyBase enemy, Vector2 position, Vector2 dir, float step)
    {
        return !enemy.IsBlocked(position + dir * step) && !enemy.IsBlocked(position + dir * LookAhead);
    }

    private static Vector2 Rotate(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    public void Exit(EnemyBase enemy) { }
}
