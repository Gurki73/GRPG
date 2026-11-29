using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Zodiac", menuName = "Char/Zodiac")]
public class Zodiac : ScriptableObject
{
    public enum Zodiacs
    {
        Aquarius, Aries, Cancer, Capricorn, Gemini, Libra, Leo,
        Pisces, Sagittarius, Scorpio, Taurus, Virgo
    }

    public enum Element { None, Fire, Earth, Water, Air };

    public Sprite img;
    public Sprite sign;
    public Element element;
    public Zodiacs zodiacSign; // Added this field
    public Zodiacs strongAgainst;
    public Zodiacs weakAgainst;

    // Helper method to get zodiac sign name
    public string GetZodiacName()
    {
        return zodiacSign.ToString();
    }
}