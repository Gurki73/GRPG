using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Planet", menuName = "Char/Planet")]
public class Planet : ScriptableObject
{
    public enum PlanetType
    {
        Sun, Moon, Mercury, Venus, Mars, Jupiter, Saturn, Uranus, Neptune, Pluto
    }

    public PlanetType planetType;
    public string planetName;
    public Sprite icon;
    public float baseSpeed;      // Degrees per day
    public float orbitRadius;    // Visual orbit radius
    public Color planetColor;

    // Which zodiac this planet rules
    public Zodiac ruledZodiac;

    // Which categories this planet influences
    public List<LuckCategory> influencedCategories;

    // Element affinity (Fire, Earth, Water, Air)
    public Zodiac.Element elementAffinity;
}

[System.Serializable]
public enum LuckCategory
{
    Love,       // Venus
    Travel,     // Mercury
    Combat,     // Mars
    Wealth,     // Jupiter
    Crafting,   // Mercury + Venus
    Health,     // Moon + Saturn
    Social,     // Sun + Venus
    Knowledge,  // Mercury + Jupiter
    Adventure,  // Mars + Jupiter
    Mystery     // Pluto + Neptune
}