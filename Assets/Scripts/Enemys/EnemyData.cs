using UnityEngine;
using System;
using System.Collections.Generic;

public enum PossibleEnemyCombatStates { Hungry, Bored, Excited, Happy, Sad, Tired, Lonely, Depressed, Angry, 
    Alert, Confused, Playful, InLove, Inspired, Arrogant }

public enum EnemyType { Human, Animal, Monster }

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Char/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Tooltip("Reference to the prefab")]
    public GameObject prefab_class;

    [Tooltip("Type of the enemy")]
    public EnemyType enemyType;

    [Tooltip("Default sprite for the enemy")]
    public Sprite defaultSprite;

    [Tooltip("Indicates if the enemy is for combat only")]
    public bool combatOnly;

    [Tooltip("Level of the enemy (1 to 6)")]
    [Range(1, 6)]
    public int level;

    [Tooltip("Possible movements for the enemy")]
    public PossibleEnemyMovements[] possibleMovements;

    [Tooltip("Possible states for the enemy")]
    public PossibleEnemyCombatStates[] possibleStates;
}
 