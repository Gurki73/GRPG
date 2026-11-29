using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemCloth
{
    public bool showSkin;
    public bool isTinted;
    public Color fabricColor;
    public string Gender;
    public string Weather;
    public int Charm;
    public Sprite applied;
    // General 
    public Sprite representation;
    public string name;
    public string spritesheet;
    public int index;
    public string category;
    public string sub;
    public string type;
    public int count;
    public int volume_cm3;
    public int prize_cent;
    public int weight_g;
    public int duration_d;

    public ItemCloth(ItemCloth d)
    {
        showSkin = d.showSkin;
        isTinted = d.isTinted;
        fabricColor = d.fabricColor;
        Gender = d.Gender;
        Weather = d.Weather;
        Charm = d.Charm;
        applied = d.applied;
        //  General 
        representation = d.representation;
        name = d.name;
        spritesheet = d.spritesheet;
        index = d.index;
        category = d.category;
        sub = d.sub;
        type = d.type;
        count = d.count;
        volume_cm3 = d.volume_cm3;
        prize_cent = d.prize_cent;
        weight_g = d.weight_g;
        duration_d = d.duration_d;
    }

    public Color GetColor()
    {
        if (!isTinted) return Color.white;
        fabricColor.a = 1f; // Directly modify the alpha of the color
        return fabricColor;
    }
}
