using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/GameplaySettings")]
public class GameplaySettings : ScriptableObject
{
    [Range(0, 4)] public int inGameTimeProgression = 1;
    public bool isPausable = true;
    public bool isSkipAble = false;
    public bool isExitable = false;
    public bool hasInventar = true;
    public bool hasMainMenu = true;

    public TaskbarLayout taskbarLayout = TaskbarLayout.Travel;



    public enum TaskbarLayout
    {
        None,
        Travel,        // healthbar, minimap, state effects, daytimer, stopWatch/timertext
        City,          // healthbar, state effects, visa timer, day timer, money
        Combat,        // healthbar, state effects only
        Dungeon,       // healthbar, minimap, state effects, daytimer, stopWatch/timertext
        Shop,          // money only
        Restaurant,    // money only
        Accommodation  // money only
    }
}

