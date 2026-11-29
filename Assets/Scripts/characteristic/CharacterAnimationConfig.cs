using UnityEngine;

[CreateAssetMenu(fileName = "CharacterAnimationConfig", menuName = "Animation/CharacterAnimationConfig")]
public class CharacterAnimationConfig : ScriptableObject
{
    public bool areHandsSynchronous;
    public bool areFeetSynchronous;
    public float handSpeed;
    public float footSpeed;

    public float minHandRotationZ;
    public float maxHandRotationZ;
    public Vector2 minHandPositionLimits;
    public Vector2 maxHandPositionLimits;

    public float minFootRotationZ;
    public float maxFootRotationZ;
    public Vector2 minFootPositionLimits;
    public Vector2 maxFootPositionLimits;
}

