using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Skill_zzz_", menuName = "Skill")]
public partial class Skill : ScriptableObject
{
    public Sprite img;
    public enum Category { Action, activeBuff, passiveBuff, Talk, Greeting, Gift, Massage, Regroup };
    public enum Topic { None, SmallTalk, Fashion, Art, Sport, Tech, Travel, Health, Cooking, Eniviroment, Games };
    public enum EffecetedEmemies { None, Animal, Monster, Human, OppositeGender, Small, Ghost, Demon, Robot, LessPolite, LessRude, LessActive, LessPassive, EqualPolite, EqualActive, All, Self };
    public enum Impact { None, Low, Medium, High };
    public enum EffectOn { None, Rudness, Activeness, Mood, XP, Health, Money, Gifts, Loot, Karma, Physic, Communication, Mental, Groups, Info, Order }
    public enum Target { None, Self, Single, OneSide, All };
    public enum Methode { None, ShowInfo, Pull, Push, Deal, Effect, Heal, Meet, Vanish, startMinigame, Recive, Boost, AddToDelay, InstandFriend, overtakeTurn, Block, Counter, Automate }


    public int primaryValue;
    public int secondaryValue;
    // Add the Topic field

    public bool isRudenessAssigned;
    public bool isActivenessAssigned;
    public bool isIntelligenceAssigned;
    public Category Type;
    public Topic communicationTopic;
    public Topic familarTopic;
    public EffecetedEmemies[] enemies;
    public Impact impact;
    public EffectOn[] effectOn;
    public Target target;
    public Methode methode;

    [Range(-6, 6)]
    public int Rudeness = 0;
    [Range(-6, 6)]
    public int Agressivness = 0;
    [Range(-6, 6)]
    public int Intelligence = 0;
    [Range(-5, 6)]
    public int SubRudeness = 0;
    [Range(-5, 6)]
    public int SubAgressivness = 0;
    [Range(-5, 6)]
    public int SubIntelligence = 0;

    public bool wasExecuded;
    public bool wasSuccessfull;
}

public partial class Skill : ScriptableObject
{
    public void Execute(EncounterEntity user, List<EncounterEntity> targets, int effectValue)
    {
        foreach (var target in targets)
        {
            if (!target.CanBeTargetedBy(this))
                continue;

            foreach (var eff in effectOn)
            {
                switch (eff)
                {
                    case EffectOn.Health:
                        target.Health = Mathf.Clamp(target.Health + effectValue, 0, target.MaxHealth);
                        break;
                    case EffectOn.Rudness:
                        target.Rudeness += effectValue;
                        break;
                    case EffectOn.Activeness:
                        target.Activeness += effectValue;
                        break;
                    case EffectOn.Mental:
                        target.Intelligence += effectValue;
                        break;
                    case EffectOn.Communication:
                        if (target.Type == EntityType.Human)
                        {
                            // increase friendship logic
                            if (effectValue > 0) target.Befriend();
                        }
                        break;
                        // add more effects as needed
                }
            }
        }

        wasExecuded = true;
        wasSuccessfull = true; // optional: can be randomized
    }
}
