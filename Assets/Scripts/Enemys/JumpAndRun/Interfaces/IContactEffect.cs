using UnityEngine;

public enum ContactEffectType
{
    Damage,
    Dirty,
    Slow,
    Interaction,
    StartBattle
}

public interface IContactEffect
{
    // void ApplyEffect(PlayerState player);
}

