using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EntityType { Player, Human, Animal, Monster }

public class EncounterEntity
{
    public string Name;
    public GameObject Character;

    public bool HasChosenAction { get; private set; }
    private Skill chosenSkill;

    public int Health;
    public int MaxHealth;

    public int Rudeness;
    public int Activeness;
    public int Intelligence;
    public bool IsPlayerControlled;

    public bool IsDefeated = false;

    public EntityType Type;

    public bool IsDead => Health <= 0;
    public bool HasFled = false;

    private bool Befriended = false; // only meaningful for Humans

    public List<Skill> EquippedSkills = new List<Skill>();

    public EncounterEntity(string name, GameObject character, int health, int rudeness, int activeness, int intelligence, EntityType type, bool isPlayerControlled)
    {
        Name = name;
        Character = character;
        MaxHealth = health;
        Health = health;
        Rudeness = rudeness;
        Activeness = activeness;
        Intelligence = intelligence;
        Type = type;
        IsPlayerControlled = isPlayerControlled;
    }

    public bool CanBeTargetedBy(Skill skill)
    {
        foreach (var eff in skill.enemies)
        {
            switch (eff)
            {
                case Skill.EffecetedEmemies.Animal: if (Type == EntityType.Animal) return true; break;
                case Skill.EffecetedEmemies.Human: if (Type == EntityType.Human) return true; break;
                case Skill.EffecetedEmemies.Monster: if (Type == EntityType.Monster) return true; break;
                case Skill.EffecetedEmemies.OppositeGender:
                case Skill.EffecetedEmemies.All:
                case Skill.EffecetedEmemies.Self:
                case Skill.EffecetedEmemies.None:
                    return true;
            }
        }
        return false;
    }

    public void Befriend()
    {
        if (Type == EntityType.Human)
            Befriended = true;
    }

    public void ChooseSkill(Skill skill)
    {
        chosenSkill = skill;
        HasChosenAction = true;
    }

    public void ResetChoice()
    {
        chosenSkill = null;
        HasChosenAction = false;
    }

    public void ExecuteChosenAction(List<EncounterEntity> allEntities)
    {
        if (chosenSkill == null) return;

        ExecuteSkill(chosenSkill, allEntities);
        ResetChoice();
    }

    public void ExecuteRandomSkill(List<EncounterEntity> allEntities)
    {
        if (EquippedSkills.Count == 0) return;

        Skill randomSkill = EquippedSkills[UnityEngine.Random.Range(0, EquippedSkills.Count)];
        ExecuteSkill(randomSkill, allEntities);
    }

    private void ExecuteSkill(Skill skill, List<EncounterEntity> allEntities)
    {
        foreach (var entity in allEntities)
        {
            if (entity.CanBeTargetedBy(skill))
            {
                // Apply effect, e.g., reduce health, increase mood, etc.
                // For now just log
                Debug.Log($"{Name} uses {skill.name} on {entity.Name}");
            }
        }
    }


    public bool IsBefriendable() => Type == EntityType.Human && !Befriended;
}

