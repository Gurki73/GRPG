using UnityEngine;

public abstract class EnemyAnimationConfig : ScriptableObject
{
    public abstract void Apply(GameObject target);
}
