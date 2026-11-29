using System;
using UnityEngine;

[System.Serializable]
public class BodyPart
{
    public enum PartType
    {
        Head,
        Torso,
        Arms,
        Legs
    }

    public PartType type;
    public string partName;
    public int maxHealth = 5;
    public int currentHealth = 5;
    public bool isDestroyed = false;
    public Sprite healthySprite;
    public Sprite damagedSprite;
    public Sprite destroyedSprite;
    public GameObject visualGameObject;
    public GameObject statusEffectIcon;

    // Events
    public Action<BodyPart> OnPartDamaged;
    public Action<BodyPart> OnPartDestroyed;
    public Action<BodyPart> OnPartHealed;

    public BodyPart(PartType type, string name, int maxHp = 5)
    {
        this.type = type;
        this.partName = name;
        this.maxHealth = maxHp;
        this.currentHealth = maxHp;
        this.isDestroyed = false;
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (currentHealth <= 0)
        {
            isDestroyed = true;
            OnPartDestroyed?.Invoke(this);
        }
        else
        {
            OnPartDamaged?.Invoke(this);
        }
    }

    public void Heal(int amount)
    {
        if (isDestroyed) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnPartHealed?.Invoke(this);
    }

    public float GetHealthPercent()
    {
        return (float)currentHealth / maxHealth;
    }

    public bool IsCritical()
    {
        return currentHealth <= 1;
    }

    public bool IsInDanger()
    {
        return currentHealth <= 2;
    }

    public string GetStatusText()
    {
        if (isDestroyed) return "DESTROYED";
        if (IsCritical()) return "CRITICAL";
        if (IsInDanger()) return "INJURED";
        return "HEALTHY";
    }

    public Color GetStatusColor()
    {
        if (isDestroyed) return Color.black;
        if (IsCritical()) return Color.red;
        if (IsInDanger()) return new Color(1f, 0.5f, 0f); // Orange
        return Color.green;
    }
}