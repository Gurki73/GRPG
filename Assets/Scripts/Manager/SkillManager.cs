using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class SkillManager : MonoBehaviour
{
    private static SkillManager _instance;
    public static SkillManager Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<SkillManager>();
            return _instance;
        }
    }

    // Dictionary to store skill sets for each party member (keyed by party member ID)
    private Dictionary<int, PartySkillSet> partySkillSets = new Dictionary<int, PartySkillSet>();

    // Skill level thresholds
    private const int HIGH_SKILL_THRESHOLD = 9;
    private const int LOW_SKILL_THRESHOLD = -9;

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    // Get skill level for a specific party member and skill category
    public int GetSkillLevel(int partyMemberId, string skillCategory)
    {
        if (partySkillSets.TryGetValue(partyMemberId, out PartySkillSet skillSet))
        {
            return skillCategory switch
            {
                "Rudeness" => skillSet.rudenessLevel,
                "Activeness" => skillSet.activenessLevel,
                "Intelligence" => skillSet.intelligenceLevel,
                _ => 0
            };
        }
        return 0;
    }

    // Get skill level for a specific skill
    public int GetSkillLevel(Skill skill, int partyMemberId)
    {
        if (partySkillSets.TryGetValue(partyMemberId, out PartySkillSet skillSet))
        {
            // Calculate combined skill level from base stats
            return skillSet.rudenessLevel + skillSet.activenessLevel + skillSet.intelligenceLevel;
        }
        return 0;
    }

    // Check if a skill is considered "high level"
    public bool IsHighLevelSkill(Skill skill, int partyMemberId)
    {
        int skillLevel = GetSkillLevel(skill, partyMemberId);
        return skillLevel > HIGH_SKILL_THRESHOLD || skillLevel < LOW_SKILL_THRESHOLD;
    }

    // Disable high level skills (politeness/rudeness beyond threshold)
    public void DisableHighLevelSkills(int levelThreshold)
    {
        Debug.Log($"DisableHighLevelSkills({levelThreshold})");

        foreach (var partyMember in partySkillSets.Values)
        {
            // Check if any skill exceeds the threshold
            if (Mathf.Abs(partyMember.rudenessLevel) > levelThreshold ||
                Mathf.Abs(partyMember.activenessLevel) > levelThreshold ||
                Mathf.Abs(partyMember.intelligenceLevel) > levelThreshold)
            {
                partyMember.highLevelSkillsDisabled = true;
                Debug.Log($"High level skills disabled for party member {partyMember.partyMemberId}");
            }
        }
    }

    // Enable high level skills
    public void EnableHighLevelSkills()
    {
        Debug.Log("EnableHighLevelSkills()");

        foreach (var partyMember in partySkillSets.Values)
        {
            partyMember.highLevelSkillsDisabled = false;
        }
    }

    // Create a skill set based on zodiac sign
    public PartySkillSet CreateSkillSet(Zodiac zodiac, int partyMemberId)
    {
        PartySkillSet skillSet = new PartySkillSet(partyMemberId);

        // Base stats influenced by zodiac element
        switch (zodiac.element)
        {
            case Zodiac.Element.Fire:
                // Fire signs: Aggressive and active
                skillSet.activenessLevel = Random.Range(3, 8);
                skillSet.rudenessLevel = Random.Range(-3, 3);
                skillSet.intelligenceLevel = Random.Range(-2, 4);
                Debug.Log($"Fire sign {zodiac.name}: High activeness, moderate rudeness");
                break;

            case Zodiac.Element.Water:
                // Water signs: Moody and emotional
                skillSet.rudenessLevel = Random.Range(-3, 2);
                skillSet.activenessLevel = Random.Range(-3, 3);
                skillSet.intelligenceLevel = Random.Range(0, 5);
                Debug.Log($"Water sign {zodiac.name}: Moderate intelligence, variable mood");
                break;

            case Zodiac.Element.Earth:
                // Earth signs: Boring but stable
                skillSet.rudenessLevel = Random.Range(-2, 2);
                skillSet.activenessLevel = Random.Range(-3, 0);
                skillSet.intelligenceLevel = Random.Range(1, 5);
                Debug.Log($"Earth sign {zodiac.name}: Low activeness, stable intelligence");
                break;

            case Zodiac.Element.Air:
                // Air signs: Dreamy and intellectual
                skillSet.rudenessLevel = Random.Range(-4, 0);
                skillSet.activenessLevel = Random.Range(-2, 3);
                skillSet.intelligenceLevel = Random.Range(3, 8);
                Debug.Log($"Air sign {zodiac.name}: High intelligence, low rudeness");
                break;

            default:
                // Neutral
                skillSet.rudenessLevel = Random.Range(-2, 3);
                skillSet.activenessLevel = Random.Range(-2, 3);
                skillSet.intelligenceLevel = Random.Range(-2, 3);
                break;
        }

        // Specific zodiac sign bonuses
        switch (zodiac.zodiacSign)
        {
            case Zodiac.Zodiacs.Aries:
                skillSet.activenessLevel += 2;
                break;
            case Zodiac.Zodiacs.Taurus:
                skillSet.rudenessLevel -= 1;
                skillSet.intelligenceLevel += 1;
                break;
            case Zodiac.Zodiacs.Gemini:
                skillSet.intelligenceLevel += 2;
                break;
            case Zodiac.Zodiacs.Cancer:
                skillSet.rudenessLevel += 1;
                break;
            case Zodiac.Zodiacs.Leo:
                skillSet.activenessLevel += 2;
                skillSet.rudenessLevel += 1;
                break;
            case Zodiac.Zodiacs.Virgo:
                skillSet.intelligenceLevel += 2;
                skillSet.rudenessLevel -= 1;
                break;
            case Zodiac.Zodiacs.Libra:
                skillSet.rudenessLevel -= 2;
                break;
            case Zodiac.Zodiacs.Scorpio:
                skillSet.rudenessLevel += 2;
                skillSet.intelligenceLevel += 1;
                break;
            case Zodiac.Zodiacs.Sagittarius:
                skillSet.activenessLevel += 3;
                break;
            case Zodiac.Zodiacs.Capricorn:
                skillSet.rudenessLevel -= 1;
                skillSet.intelligenceLevel += 2;
                break;
            case Zodiac.Zodiacs.Aquarius:
                skillSet.intelligenceLevel += 3;
                skillSet.rudenessLevel -= 1;
                break;
            case Zodiac.Zodiacs.Pisces:
                skillSet.rudenessLevel += 2;
                skillSet.activenessLevel -= 1;
                break;
        }

        // Clamp values
        skillSet.rudenessLevel = Mathf.Clamp(skillSet.rudenessLevel, -10, 10);
        skillSet.activenessLevel = Mathf.Clamp(skillSet.activenessLevel, -10, 10);
        skillSet.intelligenceLevel = Mathf.Clamp(skillSet.intelligenceLevel, -10, 10);

        // Store in dictionary
        partySkillSets[partyMemberId] = skillSet;

        Debug.Log($"Created skill set for party member {partyMemberId} with zodiac {zodiac.name}");
        Debug.Log($"  Rudeness: {skillSet.rudenessLevel}, Activeness: {skillSet.activenessLevel}, Intelligence: {skillSet.intelligenceLevel}");

        return skillSet;
    }

    // Add skill set for party member
    public void AddPartyMemberSkillSet(int partyMemberId, PartySkillSet skillSet)
    {
        partySkillSets[partyMemberId] = skillSet;
    }

    // Get skill set for party member
    public PartySkillSet GetPartyMemberSkillSet(int partyMemberId)
    {
        partySkillSets.TryGetValue(partyMemberId, out PartySkillSet skillSet);
        return skillSet;
    }

    // Check if any high level skills are currently disabled
    public bool AreHighLevelSkillsDisabled()
    {
        foreach (var skillSet in partySkillSets.Values)
        {
            if (skillSet.highLevelSkillsDisabled)
                return true;
        }
        return false;
    }
}

// Class to store skill set for a party member
[System.Serializable]
public class PartySkillSet
{
    public int partyMemberId;
    public int rudenessLevel;
    public int activenessLevel;
    public int intelligenceLevel;
    public bool highLevelSkillsDisabled;

    public PartySkillSet(int id)
    {
        partyMemberId = id;
        rudenessLevel = 0;
        activenessLevel = 0;
        intelligenceLevel = 0;
        highLevelSkillsDisabled = false;
    }

    // Check if this skill set has any high level skills
    public bool HasHighLevelSkills(int threshold = 9)
    {
        return Mathf.Abs(rudenessLevel) > threshold ||
               Mathf.Abs(activenessLevel) > threshold ||
               Mathf.Abs(intelligenceLevel) > threshold;
    }

    // Get the highest skill value
    public int GetHighestSkillValue()
    {
        return Mathf.Max(Mathf.Abs(rudenessLevel),
                        Mathf.Abs(activenessLevel),
                        Mathf.Abs(intelligenceLevel));
    }

    // Get the skill type with the highest value
    public string GetHighestSkillType()
    {
        int maxRudeness = Mathf.Abs(rudenessLevel);
        int maxActiveness = Mathf.Abs(activenessLevel);
        int maxIntelligence = Mathf.Abs(intelligenceLevel);

        if (maxRudeness >= maxActiveness && maxRudeness >= maxIntelligence)
            return "Rudeness";
        else if (maxActiveness >= maxRudeness && maxActiveness >= maxIntelligence)
            return "Activeness";
        else
            return "Intelligence";
    }
}