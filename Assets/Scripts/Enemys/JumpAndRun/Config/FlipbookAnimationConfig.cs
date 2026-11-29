using UnityEngine;

[CreateAssetMenu(menuName = "Hazards/Animation/Flipbook")]
public class FlipbookAnimationConfig : EnemyAnimationConfig
{
    public RuntimeAnimatorController controller;

    public override void Apply(GameObject target)
    {
        var animator = target.GetComponent<Animator>();
        if (animator != null)
            animator.runtimeAnimatorController = controller;
    }
}

