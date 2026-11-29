using System;
using UnityEngine;

public enum ItemEffects
{
    None,
    Sleep,  // enables Accommodation option sleep
    Tent,   // enables Accommodation option tent camping

    Freeze, // enables cooking/crafting option freeze
    Dress,  // enables cooking/crafting option dress
    Wisk,   // enables cooking/crafting option wisk
    Water,  // enables cooking/crafting option water
    Cut,    // enables cooking/crafting option cutting
    Grind,  // enables cooking/crafting option grinding/milling
    Blend,  // enables cooking/crafting option blending/mixing
    Smoke,  // enables cooking/crafting option smoking
    Cook,   // enables cooking/crafting option cooking
    PanFry, // enables cooking/crafting option pan frying
    Bake,   // enables cooking/crafting option baking
    Grill,  // enables cooking/crafting option grilling/bbq
    DeepFry,// enables cooking/crafting option deep frying

    HealTiered, // food item heals sleepiness
    Alkohol,    // food item may cause drunkenness
    Poisson,    // food item causes poisoning if overdue

    Trash,      // item adds trash to inventory after use
    Convert,    // item transforms into another item when used first time

    GiftActivness,   // item can be gifted to NPC/Enemy an increase activness
    GiftInactivness, // item can be gifted to NPC/Enemy and decreases activeness
    GiftRudeness,    // item can be gifted to NPC/Enemy and increases rudeness
    GiftPolitness,   // item can be gifted to NPC/Enemy and decreases rudeness
    GiftFood,        // item can be gifted to npc/Enemy and healths state effect hungry
    GiftEnergy,      // item can be gifted to npc/Enemy and healths state effect tyered/ sleepy
    GiftCalm,        // item can be gifted to npc/Enemy and healths state effect angry
    GiftFun,         // item can be gifted to npc/Enemy and healths state effect depressed/ lonly

    Secondory,       // player can carry more than just one of this Item category (washbag/purse as container inside a container)

    WeatherCold,     // protects against weather effect cold
    WeatherHot,      // protects against weather effect hot
    WeatherRain,     // protects against weather effect Rain
    ProtectPhysical, // lawers impact of pysical damage
    ProtectMental,   // lawers impact of mental attacks
    DealPysical,     // increase impact of physical damage to enemys/Npc
    DealMental,      // increase impact of mental damage to npc/enemy

    Hygine, // enables morning routine Hygiene
    Laundry, // enables cloth option Laundry
}
