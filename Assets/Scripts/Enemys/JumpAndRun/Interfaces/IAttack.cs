using UnityEngine;

public interface IAttack
{
    bool CanUse(AttackConfig config);
    void Run(Vector2 enemyPosition, Vector2 playerPosition);

    void Configure(AttackConfig config);
}

