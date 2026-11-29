using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new enemy", menuName = "Item/Enemy")]
public class Enemy : ScriptableObject
{ 
    // | Emotion/State     | Description                                            | Indicators/Actions                                           |
    // |-------------------|--------------------------------------------------------|--------------------------------------------------------------|
    // | Friendly          | Open to interaction, may offer gifts.                  | Gift-giving, positive dialogue, cooperative behavior.        |
    // | Aggressive        | Ready for combat, likely to initiate attacks.          | Hostile body language, immediate aggressive actions.         |
    // | Afraid            | Scared, likely to flee.                                | Shivering, attempts to escape, avoids confrontation.         |
    // | Hungry            | In need of food, can turn friendly with gifts.         | Stomach gnarls, interest in food items.                      |
    // | Lonely/Sad        | Seeking companionship, may refuse interactions.        | Whining sounds, tears, reluctance to engage.                 |
    // | Curious/Excited   | Eager for interaction, energetic behavior.             | Active movement, interest in the player's actions.           |
    // | Inquisitive       | Eager to learn, positive response to communication.    | Engages in conversation, interest in player's knowledge.     |
    // | Confused          | Disoriented, unpredictable behavior.                   | Random actions, may attack own team, throws items away.      |
    // | Stubborn          | Resistant to change, not likely to befriend.           | Ignores persuasion, does not change behavior easily.         |
    // | Proud             | Reacts to player's status, may act arrogantly.         | Responds positively to high player status, may act arrogant. |
    // | Protective        | Guards something or someone, may attack if threatened. | Protects others, aggressive when threatened.                 |
    // | Injured           | Hurt, may seek healing or become vulnerable.           | Blood indicators, may accept healing items.                  |
    // | Resting/Sleepy    | Resting, likely to be unresponsive.                    | Snoring sounds, lack of engagement in conversation/actions.  |
    // | Cautious          | Wary, may avoid confrontation.                         | Avoids player, watches from a distance before engagement.    |
    // | Arrogant (Magic)  | Arrogant behavior specifically for magic interactions. | Dislikes magical communication, difficult to befriend.       |
    // | Arrogant (Physical)| Arrogant behavior specifically for physical attacks.  | Dislikes physical combat, difficult to befriend.             |
    public enum EmotionState
    {
        none,
        Friendly,
        Aggressive,
        Afraid,
        Hungry,
        LonelySad,
        CuriousExcited,
        Inquisitive,
        Confused,
        Stubborn,
        Proud,
        Protective,
        Injured,
        RestingSleepy,
        Cautious,
        Blabbermouth,
        Sportmanship
    } 

    public bool moveUP;
    public bool moveDown;
    public bool moveRight;
    public bool moveLeft;
    public bool moveToPlayer;
    public bool moveAwayFromPlayer;
    

    // | Movement            | Description                                                          | Example Usage/Implementation                                    |
    // |---------------------|----------------------------------------------------------------------|-----------------------------------------------------------------|
    // | Stay/Sit            | Character remains stationary or in a sitting position.               | Default state for non-moving characters.                        |
    // | Run                 | Rapid movement with an emphasis on speed.                            | Standard running behavior.                                      |
    // | Walk                | Relaxed movement at a moderate pace.                                 | Basic character locomotion.                                     |
    // | Attack/Slash/Snap   | Melee attacks using a weapon or physical force.                      | Engaging enemies at close range.                                |
    // | Shoot               | Ranged attacks using firearms or projectiles.                        | Firing projectiles from a distance.                             |
    // | Fly                 | Full-fledged flying through the air.                                 | Birds, winged creatures, or characters with flight abilities.   |
    // | Swim                | Movement through water surfaces.                                     | Characters swimming on the water surface.                       |
    // | Dive                | Submerging below the water surface.                                  | Transition from swimming to diving.                             |
    // | Teleport            | Instantaneous movement from one location to another.                 | Aliens, ghosts, or certain robotic characters.                  |
    // | Jump                | Vertical leap off the ground.                                        | Basic jumping ability for platforming.                          |
    // | Double Jump         | A second jump performed in mid-air.                                  | Adds an extra jump for increased mobility.                      |
    // | Climb               | Ascending vertical surfaces.                                         | Characters climbing ladders or walls.                           |
    // | Glide               | Controlled descent or movement through the air without falling.      | Characters with wings or gliding abilities.                     |
    // | Phase/Intangibility | Ability to move through obstacles or become temporarily invulnerable.| Ghosts or characters with phase-shifting abilities.             |
    // | Burrow/Underground  | Moving beneath the ground surface.                                   | Creatures like worms or burrowing animals.                      |
    // | Mimicry/Disguise    | Blend in with the environment or mimic other objects.                | Provides stealth or puzzle-solving opportunities.               |
    // | Wall-Crawling       | Ability to walk on vertical surfaces such as walls and ceilings.     | Geckos, snails, spiders, or characters with adhesive abilities. |


    public EmotionState[] availableStates;
    private EmotionState currentState;
    private Zodiac enemyZodiac; // <== Scribtable Object
    private CZodiac enemyCZodiac; // <== Scriptable Object

    public void Start()
    {
        SetRandomZodiac();
        SetRandomState();
    }

    private void SetRandomZodiac()
    {
        Zodiac[] availableZodiacs = Resources.LoadAll<Zodiac>("Zodiacs");
        CZodiac[] availableCZodiacs = Resources.LoadAll<CZodiac>("CZodiacs");

        int western = Random.Range(0, 12);
        int chinese = Random.Range(0, 12);

        if (western < availableZodiacs.Length && chinese < availableCZodiacs.Length)
        {
            enemyZodiac = availableZodiacs[western];
            enemyCZodiac = availableCZodiacs[chinese];    
        }
        else
        {
            Debug.LogError("Not enough available Zodiac assets. Check your Resources folder.");
        }
    }
    private void SetRandomState()
    {
        int randy = Random.Range(0, availableStates.Length);
        currentState = availableStates[randy];
    }
}
