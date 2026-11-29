using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ReactionType { Polite, Confused, Interested, Excited, Bored, Uncomfortable, Angry, Hearts }

public enum SocialState { Normal, Asleep, Frightened, Aggressive, Hungry, Sad, Cold, Bubbly, Shy, Flirty, Lonely, Hyper, Tired }

public enum ZodiacElement { Fire, Earth, Air, Water }

public class RoundBasedBattle : MonoBehaviour
{

    public AudioClip yawn;
    public AudioClip hurt;
    public AudioClip giggle;
    public AudioClip surprice;
    public AudioClip confusion;

    public struct Enemy
    {
        public Sprite Img { get; private set; }
        public EnemyType EnemyType { get; private set; }
        public int Health { get; private set; }

        public Enemy(EnemyType type, int hp, Sprite sprite)
        {
            EnemyType = type;
            Health = hp;
            Img = sprite;
        }
    }




    public GameObject[] EnemiesChars;
    public GameObject[] EnemyHealth;
    public GameObject PlayerHealth;

    private int enemyCount;
    private Enemy[] enemies;

    private List<int> executionOrder = new List<int>();

    public Sprite SpriteAttac;
    public Sprite SpriteCommunicate;
    public Sprite SpriteDefend;

    private int CurrentSubIndex = -1;
    public Sprite SpriteStone;
    public Sprite SpritePaper;
    public Sprite SpriteScissor;


    private List<Skill> AttackSkills;
    private List<Skill> DefendSkills;
    private List<Skill> SpellSkills;

    [Range(-12f, 12f)]
    public float PlayerRudness = 0f;
    [Range(-12f, 12f)]
    public float PlayerActivness = 0f;


    //      sssss  tttttt    aa     rrrrrr    tttttt
    //      s        tt     a  a    rr   rr     tt
    //      sssss    tt    aaaaaa   rrrrrr      tt
    //          s    tt    a    a   rr  rr      tt
    //      sssss    tt    a    a   rr   rr     tt
    void Start()
    {
        ActionPool.Instance.A_Flee += () => StartCoroutine(FleeRotateArrows());

        ActionPool.Instance.A_Talk0 += () => { ShowCommunication(0); };
        ActionPool.Instance.A_Talk1 += () => { ShowCommunication(1); };
        ActionPool.Instance.A_Talk2 += () => { ShowCommunication(2); };
        ActionPool.Instance.A_Talk3 += () => { ShowCommunication(3); };
        ActionPool.Instance.A_Talk4 += () => { ShowCommunication(4); };

        ActionPool.Instance.A_Buff0 += () => { ShowBuff(0); };
        ActionPool.Instance.A_Buff1 += () => { ShowBuff(1); };
        ActionPool.Instance.A_Buff2 += () => { ShowBuff(2); };
        ActionPool.Instance.A_Buff3 += () => { ShowBuff(3); };
        ActionPool.Instance.A_Buff4 += () => { ShowBuff(4); };

        ActionPool.Instance.A_Gift0 += () => { ShowGift(0); };
        ActionPool.Instance.A_Gift1 += () => { ShowGift(1); };
        ActionPool.Instance.A_Gift2 += () => { ShowGift(2); };
        ActionPool.Instance.A_Gift3 += () => { ShowGift(3); };
        ActionPool.Instance.A_Gift4 += () => { ShowGift(4); };

        ActionPool.Instance.A_Attack0 += () => { ShowAttack(0); };
        ActionPool.Instance.A_Attack1 += () => { ShowAttack(1); };
        ActionPool.Instance.A_Attack2 += () => { ShowAttack(2); };
        ActionPool.Instance.A_Attack3 += () => { ShowAttack(3); };
        ActionPool.Instance.A_Attack4 += () => { ShowAttack(4); };

        if (wheel == null)
        {
            Debug.LogError("Wheel GameObject is not assigned in the Inspector.");
            return;
        }

        if (Test) InitTest();
        PrepareBattle();
        StartCoroutine(StartBattle());
        // StartCoroutine(FleeRotateArrows());
    }

    private void Update()
    {
        ShowMindmap(LessActive, LessPassive, LessRude, LessPolite);
    }

    private void ResetBattle()
    {
        turn = 0;
        round = 0;
        maxRounds = 3;

        if (Test)
        {
            InitTestSkills();
        }

        executionOrder = new List<int>();
        for (int i = 0; i < MaxEntities; i++)
        {
            executionOrder.Add(i);
        }

        ClearArrows();
        ClearHighlights();
        ClearEnemies();
        StopMindMapAnimation();
        ClearNumbers();
        ClearMindMap();
    }




    //         PPPPPPP      RRRRRRRR     EEEEEEEE     RRRRRRRR     EEEEEEEEE     PPPPPPPP       AA      RRRRRRRR     EEEEEEEEE   
    //         PPP   PP     RRR    RR    EEE          RRR    RR    EEE           PPP    PP     A  A     RRR    RR    EEE         
    //         PPPPPPP      RRRRRRRR     EEEEEE       RRRRRRRR     EEEEEE        PPPPPPPP     AAAAAA    RRRRRRRR     EEEEEE      
    //         PPP          RRR   RR     EEE          RRR   RR     EEE           PPP          A    A    RRR   RR     EEE      
    //         PPP          RRR    RR    EEEEEEEE     RRR    RR    EEEEEEEEE     PPP          A    A    RRR    RR    EEEEEEEEE






    private bool actionChosen = false;
    private const int PlayerIndex = 0;
    private const int MaxEntities = 7;
    private void PrepareBattle()
    {
        AttackSkills = new List<Skill>();
        DefendSkills = new List<Skill>();
        SpellSkills = new List<Skill>();
        TestGifts = new List<ItemFoods>();
        AllPossibleSkills = Resources.LoadAll<Skill>("");
        ResetBattle();
        InitializeExecutionOrder();
        AssignExecutionOrderToPlatforms();

    }
    private void InitializeExecutionOrder()
    {
        executionOrder.Shuffle();

        int playerIndex = executionOrder.IndexOf(PlayerIndex);
        if (playerIndex >= enemyCount + 1)
        {
            executionOrder[enemyCount - 1] = PlayerIndex;
            executionOrder[playerIndex] = enemyCount - 1;
        }
    }

    private void AssignExecutionOrderToPlatforms()
    {
        int enemyCounter = 0;
        for (int i = 0; i < MaxEntities; i++)
        {
            bool show = (executionOrder[i] < enemyCount + 1);
            TurnOrder[i].GetComponent<SpriteRenderer>().sprite = Numbers[executionOrder[i]];
            TurnOrder[i].transform.parent.gameObject.SetActive(show);

            if (i == PlayerIndex) continue;

            EnemiesChars[i - 1].SetActive(show);
            EnemyHealth[i - 1].SetActive(show);
            MindMapPoints[i - 1].SetActive(show);
            if (show && enemyCounter < enemies.Length)
            {
                EnemiesChars[i - 1].GetComponent<SpriteRenderer>().sprite = enemies[enemyCounter].Img;
                enemyCounter++;
            }
        }
    }



    private void InitTestSkills()
    {
        AttackSkills.Clear();
        DefendSkills.Clear();
        SpellSkills.Clear();
        TestGifts.Clear();

        int range = AllPossibleSkills.Length;
        int randy = UnityEngine.Random.Range(TestSkillCount / 2, TestSkillCount); // Correct method call

        for (int i = 0; i < randy; i++)
        {
            int RandomSkillIndex = UnityEngine.Random.Range(0, range); // Correct method call

            Skill newSkill = AllPossibleSkills[RandomSkillIndex];

            switch (newSkill.Type)
            {
                case Skill.Category.Action:
                    AttackSkills.Add(newSkill);
                    break;
                case Skill.Category.activeBuff:
                    DefendSkills.Add(newSkill);
                    break;
                case Skill.Category.Talk:
                    SpellSkills.Add(newSkill);
                    break;
            }
        }

        int RandomInventoryCount = UnityEngine.Random.Range(2, 6); // Adjusted the range and correct method call

        for (int i = 0; i < RandomInventoryCount; i++)
        {
            int RandomGiftIndex = UnityEngine.Random.Range(0, Gifts.Length); // Correct method call

            TestGifts.Add(Gifts[RandomGiftIndex]);
        }
    }



    //                 XXX          OOOOOOO        OOOOOOO      PPPPPP    
    //                 XXX         OO     OO      OO     OO     PP   PP 
    //                 XXX         OO     OO      OO     OO     PPPPPP   
    //                 XXX         OO     OO      OO     OO     PP     
    //                 XXXXXXX      OOOOOOO        OOOOOOO      PP               




    public GameObject[] TurnOrder;
    public Sprite[] Numbers;
    public GameObject[] Highlights;
    private Vector3 WheelPosition = new Vector3(10f, 5.5f, 0f);
    public GameObject wheel;
    public GameObject actionMenu;
    private int turn;
    private int round;
    private int maxRounds;
    private IEnumerator StartBattle()
    {
        for (round = 0; round < maxRounds; round++)
        {
            for (turn = 0; turn < enemyCount + 1; turn++)
            {
                int platform = executionOrder[turn];
                ClearHighlights();
                Highlights[platform].SetActive(true);

                if (platform == PlayerIndex)
                {
                    ShowPlayerChoice();
                    // Debug.Log($"PLAYER ==>  round: {round}   turn: {turn}   Platform: {platform}");
                    GameManager.Instance.SetModus(Modus.action);

                    // Wait until the player chooses an action
                    yield return WaitForPlayerInput();
                }
                else
                {
                    wheel.SetActive(false);
                    // Debug.Log($"ENEMY ==>  round: {round}   turn: {turn}   Platform: {platform}");
                }

                yield return new WaitForSeconds(3f); // Simulate action duration
            }
        }
        EndBattle();
    }

    private void ShowPlayerChoice()
    {
        wheel.SetActive(true);

        List<ActionOption> myActionList = new List<ActionOption>();

        if (enemyCount < 6)
        {
            System.Action fleeDelegate = ActionPool.Instance.A_Flee;
            System.Action[] actions = new System.Action[] { fleeDelegate };
            myActionList.Add(new ActionOption(SpriteFlee, null, actions));
        }
        if (SpellSkills.Count > 0)
        {
            System.Action[] actions = new System.Action[SpellSkills.Count];

            if (SpellSkills.Count > 0) actions[0] = ActionPool.Instance.A_Talk0;
            if (SpellSkills.Count > 1) actions[1] = ActionPool.Instance.A_Talk1;
            if (SpellSkills.Count > 2) actions[2] = ActionPool.Instance.A_Talk2;
            if (SpellSkills.Count > 3) actions[3] = ActionPool.Instance.A_Talk3;
            if (SpellSkills.Count > 4) actions[4] = ActionPool.Instance.A_Talk4;

            myActionList.Add(new ActionOption(SpriteCommunicate, SpellSkills.ToArray(), actions));
        }
        if (TestGifts.Count > 0)
        {
            myActionList.Add(new ActionOption(SpriteGift, null, null));
        }
        if (AttackSkills.Count > 0)
        {
            myActionList.Add(new ActionOption(SpriteAttac, AttackSkills.ToArray(), null));
        }
        if (DefendSkills.Count > 0)
        {
            myActionList.Add(new ActionOption(SpriteDefend, DefendSkills.ToArray(), null));
        }
        ActionOption[] myArray = myActionList.ToArray();
        DialController.Instance.Show(myArray);
    }


    private IEnumerator WaitForPlayerInput()
    {
        actionChosen = false;
        while (!actionChosen)
        {
            // Check for player input
            if (Input.GetKeyDown(KeyCode.Alpha1)) // Example: Choose action 1 with key 1
            {
                // Handle action 1
                actionChosen = true;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2)) // Example: Choose action 2 with key 2
            {
                // Handle action 2
                actionChosen = true;
            }
            // Add more input checks for other actions if needed

            yield return null; // Wait for the next frame
        }
    }




    //                   AAA       TTTTTTTTT       AAA       CCCCC    KKK   KK
    //                 AA   AA        TTT        AA   AA    CCC       KKK  KK
    //                AAAAAAAAA       TTT       AAAAAAAAA   CCC       KKKKK
    //                AAA   AAA       TTT       AAA   AAA   CCC       KKK  KK
    //                AAA   AAA       TTT       AAA   AAA    CCCCC    KKK   KK

    private void ShowAttack(int subIndex)
    {
        Debug.Log(" Show Attack ==>  " + subIndex);
    }



    //                  BBBBBBBB     UUU    UUU    FFFFFFF    FFFFFFF
    //                  BBB   BBB    UUU    UUU    FFF        FFF 
    //                  BBBBBBBB     UUU    UUU    FFFFFF     FFFFFF 
    //                  BBB   BBB    UUU    UUU    FFF        FFF 
    //                  BBBBBBBB      UUUUUUUU     FFF        FFF 




    private void ShowBuff(int Subindex)
    {
        Debug.Log(" show gift ==> " + Subindex);
    }


    //                   TTTTTTTTT      AA        LLL       KKK   KK
    //                      TTT       AA   AA     LLL       KKK  KK
    //                      TTT      AAAAAAaAA    LLL       KKKKKK
    //                      TTT      AA     AA    LLL       KKK  KK
    //                      TTT      AA     AA    LLLLLLL   KKK   KK

    private void ShowCommunication(int i)
    {


    }




    //                   GGGGGGGG     III     FFFFFFFFF    TTTTTTTTT
    //                  GG                    FFF             TTT
    //                  GG    GGG     III     FFFFFF          TTT
    //                  GG     GG     III     FFF             TTT
    //                  GGGGGGGG      III     FFF             TTT






    public Sprite SpriteGift;
    public ItemFoods[] Gifts;
    private List<ItemFoods> TestGifts;

    private void ShowGift(int subIndex)
    {
        Debug.Log(" showw gift ==> " + subIndex);
    }




    //                   FFFFFFF    XX       EEEEEEE    EEEEEEE
    //                   FF         XX       EE         EE
    //                   FFFFF      XX       EEEEE      EEEEE
    //                   FF         XX       EE         EE
    //                   FF         XXXXX    EEEEEEE    EEEEEEE




    public Sprite SpriteFlee;
    public GameObject[] FleeArrows;
    private bool stopArrow = false;
    private IEnumerator FleeRotateArrows()
    {
        int direction = 0;
        float timeLimit = 30f; // Adjusted time limit for slower rotation
        float runtime = 0f;

        while (!stopArrow && runtime < timeLimit) // Added runtime check for timeout
        {
            runtime += Time.deltaTime; // Corrected deltaTime to Time.deltaTime

            for (int i = 0; i < FleeArrows.Length; i++)
            {
                FleeArrows[i].SetActive(i == direction);
            }

            direction++;
            if (direction >= FleeArrows.Length)
                direction = 0; // Corrected resetting direction to 0

            yield return new WaitForSeconds(0.3f); // Added yield return to allow other operations during rotation
        }

        // Check if the targeted platform is occupied
        if (runtime >= timeLimit)
        {
            // Timeout occurred
            Debug.Log("Flight failed: Timeout reached.");
        }
        else if (IsPlatformOccupied(TurnOrder[direction]))
        {
            // Flight failed
            Debug.Log("Flight failed: Platform occupied by enemy.");
        }
        else
        {
            // Animate flight
            AnimateFlight(direction);
        }
    }


    private bool IsPlatformOccupied(GameObject platform)
    {
        // Implement logic to check if the platform is occupied by an enemy
        // Return true if occupied, false otherwise
        // For now, returning a UnityEngine.Random value
        return UnityEngine.Random.Range(0, 2) == 1; // 50% chance of being occupied (for testing)
    }

    private void AnimateFlight(int direction)
    {
        // Implement animation logic for successful flight
        // For now, simply ending the battle
        EndBattle();
    }






    //            RRRRRRRR        AAAA        DDDDDD         AAAAAA      RRRRRRRR
    //            RRR   RRR     AA    AA      DD   DDD      AA    AA     RRR   RRR
    //            RRRRRRR      AAAAAAAAAA     DD    DD     AAAAAAAAAA    RRRRRRR 
    //            RRR  RR      AAA    AAA     DD   DDD     AAA    AAA    RRR  RR
    //            RRR   RR     AAA    AAA     DDDDDD       AAA    AAA    RRR   RRR

    public GameObject[] MindMapPoints;
    public GameObject MindMapPlayer;
    public bool LessPolite;
    public bool LessActive;
    public bool LessRude;
    public bool LessPassive;
    public GameObject Radar_Top_Left_Corner;
    public GameObject Radar_Top_Right_Corner;
    public GameObject Radar_Bottom_Left_Corner;
    public GameObject Radar_Bottom_Right_Corner;

    public GameObject Radar_Top;
    public GameObject Radar_Bottom;
    public GameObject Radar_Left;
    public GameObject Radar_Right;

    public GameObject Radar_Politness_top_left;
    public GameObject Radar_Politness_top_right;
    public GameObject Radar_Politness_bottom_left;
    public GameObject Radar_Politness_bottom_right;

    public GameObject Radar_Activeness_top_left;
    public GameObject Radar_Activeness_top_right;
    public GameObject Radar_Activeness_bottom_left;
    public GameObject Radar_Activeness_bottom_right;

    private Vector3 ScaleTopBottom = new Vector3(3.8f, 2.65f, 1f);
    private Vector3 ScaleLeftRight = new Vector3(1.67f, 5.85f, 1f);
    private Vector3 ScaleActiveness = new Vector3(0.7f, 1f, 1f);
    private Vector3 ScalePolitness = new Vector3(0.35f, 2.3f, 1f);


    private void ShowMindmap(bool lessActive, bool lessPassive, bool lessRude, bool lessPolite)
    {
        float ShadowWidth = 1f;
        float ShadowHeight = 1f;

        MindMapPlayer.transform.localPosition = new Vector3(0.25f * PlayerRudness, 0.11f * PlayerActivness, 0f);
        // Debug.Log(lessActive + " " + lessPassive + " " + lessRude + " " + lessPolite);

        ClearMindMap();

        // single Limit
        if (!lessActive && lessPassive && !lessRude && !lessPolite)
        {
            // Debug.Log(" less active only ");
            Radar_Bottom_Left_Corner.SetActive(true);
            Radar_Bottom.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);

            Radar_Activeness_bottom_left.SetActive(true);
            Radar_Activeness_bottom_right.SetActive(true);
        }
        if (lessActive && !lessPassive && !lessRude && !lessPolite)
        {
            // Debug.Log(" less passive only ");
            Radar_Top_Left_Corner.SetActive(true);
            Radar_Top.SetActive(true);
            Radar_Top_Right_Corner.SetActive(true);

            Radar_Activeness_top_left.SetActive(true);
            Radar_Activeness_top_right.SetActive(true);
        }
        if (!lessActive && !lessPassive && lessRude && !lessPolite)
        {
            // Debug.Log(" less rude only ");
            Radar_Top_Left_Corner.SetActive(true);
            Radar_Left.SetActive(true);
            Radar_Bottom_Left_Corner.SetActive(true);
            Radar_Politness_top_left.SetActive(true);
            Radar_Politness_bottom_left.SetActive(true);
        }
        if (!lessActive && !lessPassive && !lessRude && lessPolite)
        {
            // Debug.Log(" less polite only ");
            Radar_Top_Right_Corner.SetActive(true);
            Radar_Right.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);

            Radar_Politness_bottom_right.SetActive(true);
            Radar_Politness_top_right.SetActive(true);
        }


        // dounle Limit
        if (lessActive && lessPassive && !lessRude && !lessPolite)
        {
            // Debug.Log(" same activeness ");

            ShadowHeight = 0.6f;

            Radar_Bottom_Left_Corner.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);
            Radar_Top_Left_Corner.SetActive(true);
            Radar_Top_Right_Corner.SetActive(true);

            Radar_Top.SetActive(true);
            Radar_Bottom.SetActive(true);

            Radar_Activeness_bottom_left.SetActive(true);
            Radar_Activeness_bottom_right.SetActive(true);
            Radar_Activeness_top_left.SetActive(true);
            Radar_Activeness_top_right.SetActive(true);
        }
        if (!lessActive && !lessPassive && lessRude && lessPolite)
        {
            // Debug.Log(" same politness ");

            ShadowWidth = 0.75f;

            Radar_Bottom_Left_Corner.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);
            Radar_Top_Left_Corner.SetActive(true);
            Radar_Top_Right_Corner.SetActive(true);

            Radar_Left.SetActive(true);
            Radar_Right.SetActive(true);

            Radar_Politness_bottom_left.SetActive(true);
            Radar_Politness_bottom_right.SetActive(true);
            Radar_Politness_top_left.SetActive(true);
            Radar_Politness_top_right.SetActive(true);
        }


        // tribble Limit
        if (!lessActive && lessPassive && !lessRude && lessPolite) // bottom right quardrant
        {
            // Debug.Log(" bottom right quadrant ");

            Radar_Top_Right_Corner.SetActive(true);
            Radar_Top_Left_Corner.SetActive(true);
            Radar_Bottom_Left_Corner.SetActive(true);

            Radar_Top.SetActive(true);
            Radar_Left.SetActive(true);

            Radar_Activeness_top_right.SetActive(true);
            Radar_Politness_bottom_left.SetActive(true);
        }
        if (!lessActive && lessPassive && lessRude && !lessPolite) // bottom left quadrant
        {
            // Debug.Log(" bottom left quadrant ");

            Radar_Top_Right_Corner.SetActive(true);
            Radar_Top_Left_Corner.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);

            Radar_Top.SetActive(true);
            Radar_Right.SetActive(true);

            Radar_Activeness_top_left.SetActive(true);
            Radar_Politness_bottom_right.SetActive(true);
        }
        if (lessActive && !lessPassive && !lessRude && lessPolite) // top right quadrant
        {
            // Debug.Log(" top right quadrant ");

            Radar_Top_Left_Corner.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);
            Radar_Bottom_Left_Corner.SetActive(true);

            Radar_Bottom.SetActive(true);
            Radar_Left.SetActive(true);

            Radar_Activeness_bottom_right.SetActive(true);
            Radar_Politness_top_left.SetActive(true);
        }
        if (lessActive && !lessPassive && lessRude && !lessPolite) // top left quadrant
        {
            // Debug.Log(" top left quadrant ");
            Radar_Top_Right_Corner.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);
            Radar_Bottom_Left_Corner.SetActive(true);

            Radar_Bottom.SetActive(true);
            Radar_Right.SetActive(true);

            Radar_Activeness_bottom_left.SetActive(true);
            Radar_Politness_top_right.SetActive(true);
        }

        // alll Limits
        if (!lessActive && !lessPassive && !lessRude && !lessPolite)
        {
            ShadowHeight = 0.6f;
            ShadowWidth = 0.75f;

            // Debug.Log(" same activeness && same politness ");
            Radar_Bottom_Left_Corner.SetActive(true);
            Radar_Bottom_Right_Corner.SetActive(true);
            Radar_Top_Left_Corner.SetActive(true);
            Radar_Top_Right_Corner.SetActive(true);

            Radar_Bottom.SetActive(true);
            Radar_Left.SetActive(true);
            Radar_Top.SetActive(true);
            Radar_Right.SetActive(true);
        }

        float multiplierTop = Mathf.Lerp(1.75f, 0.25f, (PlayerActivness + 12f) / 25f);
        float multiplierBottom = Mathf.Lerp(0.25f, 1.75f, (PlayerActivness + 12f) / 25f);
        float multiplierRight = Mathf.Lerp(1.75f, 0.25f, (PlayerRudness + 12f) / 25f);
        float multiplierLeft = Mathf.Lerp(0.25f, 1.75f, (PlayerRudness + 12f) / 25f);

        // Debug.Log( " top: " + multiplierTop + "    bottom: " + multiplierBottom + "    left: " + multiplierLeft + "     right: " + multiplierRight);

        Radar_Top.transform.localScale = new Vector3(ScaleTopBottom.x, ShadowHeight * multiplierTop * ScaleTopBottom.y, 1f);
        Radar_Bottom.transform.localScale = new Vector3(ScaleTopBottom.x, ShadowHeight * multiplierBottom * ScaleTopBottom.y, 1f);
        Radar_Left.transform.localScale = new Vector3(ScaleLeftRight.x, ShadowWidth * multiplierLeft * ScaleLeftRight.y, 1f);
        Radar_Right.transform.localScale = new Vector3(ScaleLeftRight.x, ShadowWidth * multiplierRight * ScaleLeftRight.y, 1f);

        Radar_Activeness_bottom_left.transform.localScale = new Vector3(ScaleActiveness.x, ShadowHeight * multiplierBottom * ScaleActiveness.y, 1f);
        Radar_Activeness_bottom_right.transform.localScale = new Vector3(ScaleActiveness.x, ShadowHeight * multiplierBottom * ScaleActiveness.y, 1f);
        Radar_Activeness_top_left.transform.localScale = new Vector3(ScaleActiveness.x, ShadowHeight * multiplierTop * ScaleActiveness.y, 1f);
        Radar_Activeness_top_right.transform.localScale = new Vector3(ScaleActiveness.x, ShadowHeight * multiplierTop * ScaleActiveness.y, 1f);

        Radar_Politness_bottom_left.transform.localScale = new Vector3(ScalePolitness.x, ShadowWidth * multiplierLeft * ScalePolitness.y, 1f);
        Radar_Politness_bottom_right.transform.localScale = new Vector3(ScalePolitness.x, ShadowWidth * multiplierRight * ScalePolitness.y, 1f);
        Radar_Politness_top_left.transform.localScale = new Vector3(ScalePolitness.x, ShadowWidth * multiplierLeft * ScalePolitness.y, 1f);
        Radar_Politness_top_right.transform.localScale = new Vector3(ScalePolitness.x, ShadowWidth * multiplierRight * ScalePolitness.y, 1f);
    }



    //             EEEEEE    NN    NN    DDDDDD  
    //             EE        NNN   NN    DD   DD 
    //             EEEEE     NNNN  NN    DD   DD
    //             EE        NN  NNNN    DD   DD
    //             EEEEEE    NN    NN    DDDDDD



    private void EndBattle()
    {
        Debug.Log("Battle Ended");
        // Implement end of battle logic here
    }


    //              CCCC   ll     eeeeee     aa     rrrrrr    
    //             CC      ll     ee        a  a    rr   rr
    //             CC      ll     eeeee    aaaaaa   rrrrrr
    //             CC      ll     ee       a    a   rr  rr
    //              CCCC   lllll  eeeeee   a    a   rr   rr


    private void ClearMindMap()
    {
        Radar_Bottom_Left_Corner.SetActive(false);
        Radar_Bottom_Right_Corner.SetActive(false);
        Radar_Top_Left_Corner.SetActive(false);
        Radar_Top_Right_Corner.SetActive(false);

        Radar_Top.SetActive(false);
        Radar_Bottom.SetActive(false);
        Radar_Left.SetActive(false);
        Radar_Right.SetActive(false);

        Radar_Activeness_bottom_left.SetActive(false);
        Radar_Activeness_bottom_right.SetActive(false);
        Radar_Activeness_top_left.SetActive(false);
        Radar_Activeness_top_right.SetActive(false);

        Radar_Politness_bottom_left.SetActive(false);
        Radar_Politness_bottom_right.SetActive(false);
        Radar_Politness_top_left.SetActive(false);
        Radar_Politness_top_right.SetActive(false);

        // set to default scale: rudeness = 0 && activeness = 0
        // Radar_Top.transform.localScale = ScaleTopBottom;
        // Radar_Bottom.transform.localScale = ScaleTopBottom;
        // Radar_Left.transform.localScale = ScaleLeftRight;
        // Radar_Right.transform.localScale = ScaleLeftRight;
        // Radar_Activeness_bottom_left.transform.localScale = ScaleActiveness;
        // Radar_Activeness_bottom_right.transform.localScale = ScaleActiveness;
        // Radar_Activeness_top_left.transform.localScale = ScaleActiveness;
        // Radar_Activeness_top_right.transform.localScale = ScaleActiveness;
        // Radar_Politness_bottom_left.transform.localScale = ScalePolitness;
        // Radar_Politness_bottom_right.transform.localScale = ScalePolitness;
        // Radar_Politness_top_left.transform.localScale = ScalePolitness;
        // Radar_Politness_top_right.transform.localScale = ScalePolitness;
    }

    private void StopMindMapAnimation()
    {
        foreach (GameObject dot in MindMapPoints)
        {
            BlinkingCursor cursor = dot.GetComponentInChildren<BlinkingCursor>();
            if (cursor != null)
            {
                cursor.setState(false);
            }
        }
    }
    private void ClearNumbers()
    {
        foreach (GameObject number in TurnOrder)
        {
            number.transform.parent.gameObject.SetActive(false);
        }
    }

    private void ClearArrows()
    {
        foreach (GameObject arrow in FleeArrows)
        {
            arrow.SetActive(false);
        }
    }

    private void ClearHighlights()
    {
        foreach (GameObject highlight in Highlights)
        {
            highlight.SetActive(false);
        }
    }

    private void ClearEnemies()
    {
        foreach (GameObject enemy in EnemiesChars)
        {
            enemy.SetActive(false);
        }
        foreach (GameObject health in EnemyHealth)
        {
            health.SetActive(false);
        }
    }



    //            TTTTTTTTT    EEEEEEEE    SSSSSSS    TTTTTTTTT     
    //               TTT       EEE        SS             TTT 
    //               TTT       EEEEEE      SSSSSSS       TTT   
    //               TTT       EEE               SS      TTT
    //               TTT       EEEEEEEE    SSSSSSS       TTT     




    public Sprite[] Monsters;
    public Sprite[] Animals;
    public Sprite[] Humans;
    private bool Test = true;
    private int TestSkillCount = 12;
    private Skill[] AllPossibleSkills;
    private void InitTest()
    {
        enemyCount = UnityEngine.Random.Range(1, MaxEntities);
        enemies = new Enemy[enemyCount];

        for (int i = 0; i < enemyCount; i++)
        {
            EnemyType myType = (EnemyType)UnityEngine.Random.Range(0, 3);
            Sprite mySprite = myType switch
            {
                EnemyType.Animal => Animals[UnityEngine.Random.Range(0, Animals.Length)],
                EnemyType.Monster => Monsters[UnityEngine.Random.Range(0, Monsters.Length)],
                _ => Humans[UnityEngine.Random.Range(0, Humans.Length)]
            };
            enemies[i] = new Enemy(myType, UnityEngine.Random.Range(50, 101), mySprite);
        }
    }
}

public static class ListExtensions
{
    private static System.Random rng = new System.Random();

    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}
