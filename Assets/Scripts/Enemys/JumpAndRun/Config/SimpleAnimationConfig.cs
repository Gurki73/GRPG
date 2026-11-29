using UnityEngine;

[CreateAssetMenu(menuName = "Hazards/Animation/Simple")]
public class SimpleAnimationConfig : EnemyAnimationConfig
{
    public Sprite sprite;

    public override void Apply(GameObject target)
    {
        var renderer = target.GetComponent<SpriteRenderer>();
        if (renderer != null)
            renderer.sprite = sprite;
    }
}

