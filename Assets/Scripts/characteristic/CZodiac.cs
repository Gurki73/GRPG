using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new chinese Zodiac", menuName = "Char/CZodiac")]
public class CZodiac : ScriptableObject
{
    public  enum Zodiacs {Rat , Ox, Tiger, Rabbit, Dragon, Snake, Horse,
                           Sheep, Monkey, Rooster, Dog, Pig}

    public enum  AddOn { None, Strength, Brain, Charm, Luck, Wealth, Health, Speed};

    public Sprite img;
    public Sprite sign;

    public AddOn element;

    public Zodiacs strongAgainst;
    public Zodiacs weakAgainst; 
}
