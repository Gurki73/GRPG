using UnityEngine;
public class NoAnimation : IAnimation
{
    public Sprite hazardSprite;
    public float width = 1f;
    public float height = 1f;
    public bool mirrorX;
    public bool mirrorY;
    public int angleZ;

    public void Configure(AnimationConfig config)
    {
        // Apply sprite, scale, rotation only
    }
}

