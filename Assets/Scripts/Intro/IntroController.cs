using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroController : MonoBehaviour
{
    [Header("Character")]
    public GameObject player;
    public GameObject apron;
    public GameObject chefHat;

    [Header("Kitchen")]
    public GameObject stove;
    public GameObject pot;
    public GameObject steamWhite;
    public GameObject steamDark;
    public GameObject poisonSmoke;
    public GameObject boss;
    public GameObject bossSpeakBubble;
    public GameObject doorClosed;
    public GameObject doorOpen;
    public GameObject boot;

    [Header("Hints")]
    public GameObject hintSkip;
    public GameObject hintJump;
    public GameObject hintWalk;
    public GameObject hintJumpBtn;
    public GameObject hintJumpKey;
    public GameObject hintWalkBtnLeft;
    public GameObject hintWalkKeyLeft;
    public GameObject hintWalkBtnRight;
    public GameObject hintWalkKeyRight;

    [Header("Apartment")]
    public GameObject apartmentHouse;
    public GameObject landlord;
    public GameObject landlordSpeakBubble;

    [Header("Inventory Choice Items")]
    public GameObject cheese;
    public GameObject knife;
    public GameObject passport;
    public GameObject mat;
    public GameObject toothbrush;
    public GameObject hoodie;
    public GameObject piggybank;

    [Header("Backpack")]
    public GameObject backpack;

    [Header("Settings")]
    public float playerSpeed = 3f;
    public float kickForce = 15f;

    // State tracking
    private List<IntroStep> steps = new List<IntroStep>();
    private bool isJumping = false;
    private float originalGravity;
    private string selectedItem1 = null;
    private string selectedItem2 = null;
    private int choiceStep = 1; // 1=cheese/knife, 2=mat/toothbrush, 3=hoodie/piggybank
    private bool waitingForChoice = false;
    private bool waitingForJump = false;
    private bool waitingForWalkToBackpack = false;
    private GameObject currentTargetItem = null;
    private Rigidbody2D playerRb;

    void Start()
    {
        playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb == null) playerRb = player.AddComponent<Rigidbody2D>();
        originalGravity = playerRb.gravityScale;
        playerRb.gravityScale = 0; // No gravity during cutscene movement

        BuildSequence();
        StartCoroutine(RunIntro());
    }

    void BuildSequence()
    {
        // Step 1: Initial position
        steps.Add(new IntroStep
        {
            OnStart = () => player.transform.position = new Vector3(-5, 0, 0),
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 2: Walk to stove
        steps.Add(new IntroStep
        {
            OnStart = () => StartCoroutine(MovePlayer(new Vector3(2, 0, 0), 2f)),
            Condition = () => Vector3.Distance(player.transform.position, new Vector3(2, 0, 0)) < 0.1f,
            DelayAfter = 0.5f
        });

        // Step 3: Pot appears
        steps.Add(new IntroStep
        {
            OnStart = () => pot.SetActive(true),
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 4: White steam
        steps.Add(new IntroStep
        {
            OnStart = () => steamWhite.SetActive(true),
            Condition = () => true,
            DelayAfter = 2f
        });

        // Step 5: Dark steam
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                steamWhite.SetActive(false);
                steamDark.SetActive(true);
            },
            Condition = () => true,
            DelayAfter = 2f
        });

        // Step 6: Poison smoke
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                steamDark.SetActive(false);
                poisonSmoke.SetActive(true);
            },
            Condition = () => true,
            DelayAfter = 2f
        });

        // Step 7: Clean up kitchen disaster
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                stove.SetActive(false);
                pot.SetActive(false);
                poisonSmoke.SetActive(false);
            },
            Condition = () => true,
            DelayAfter = 1f
        });

        // Step 8: Boss appears angry
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                boss.SetActive(true);
                bossSpeakBubble.SetActive(true);
                // Play angry SFX here
            },
            Condition = () => true,
            DelayAfter = 2f
        });

        // Step 9: Remove apron and hat
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                apron.SetActive(false);
                chefHat.SetActive(false);
            },
            Condition = () => true,
            DelayAfter = 1f
        });

        // Step 10: Boss disappears
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                boss.SetActive(false);
                bossSpeakBubble.SetActive(false);
            },
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 11: Door appears closed
        steps.Add(new IntroStep
        {
            OnStart = () => doorClosed.SetActive(true),
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 12: Door opens
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                doorClosed.SetActive(false);
                doorOpen.SetActive(true);
            },
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 13: Boot kicks player
        steps.Add(new IntroStep
        {
            OnStart = () => StartCoroutine(KickPlayer()),
            Condition = () => player.transform.position.x > 4f,
            DelayAfter = 0.5f
        });

        // Step 14: Door disappears
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                doorOpen.SetActive(false);
                boot.SetActive(false);
            },
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 15: Apartment building appears
        steps.Add(new IntroStep
        {
            OnStart = () => apartmentHouse.SetActive(true),
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 16: Player walks to building
        steps.Add(new IntroStep
        {
            OnStart = () => StartCoroutine(MovePlayer(new Vector3(-3, 0, 0), 1.5f)),
            Condition = () => Vector3.Distance(player.transform.position, new Vector3(-3, 0, 0)) < 0.1f,
            DelayAfter = 0.5f
        });

        // Step 17: Landlord appears
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                landlord.SetActive(true);
                landlordSpeakBubble.SetActive(true);
            },
            Condition = () => true,
            DelayAfter = 2f
        });

        // Step 18: Landlord disappears
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                landlord.SetActive(false);
                landlordSpeakBubble.SetActive(false);
            },
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 19: Closed door appears again
        steps.Add(new IntroStep
        {
            OnStart = () => doorClosed.SetActive(true),
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 20: Door opens
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                doorClosed.SetActive(false);
                doorOpen.SetActive(true);
            },
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 21: Second kick
        steps.Add(new IntroStep
        {
            OnStart = () => StartCoroutine(KickPlayer()),
            Condition = () => player.transform.position.x < -5f,
            DelayAfter = 0.5f
        });

        // Step 22: Cleanup after second kick
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                doorOpen.SetActive(false);
                boot.SetActive(false);
                apartmentHouse.SetActive(false);
                hintSkip.SetActive(false);
            },
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 23: Passport appears
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                passport.SetActive(true);
                hintJump.SetActive(true);
                waitingForJump = true;
            },
            Condition = () => !waitingForJump,
            DelayAfter = 0f
        });

        // Step 24: Jump complete, passport collected
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                hintJump.SetActive(false);
                // Passport moves to player's hand (or just disable)
                passport.SetActive(false);
                backpack.SetActive(true);
            },
            Condition = () => true,
            DelayAfter = 0.5f
        });

        // Step 25: Walk to backpack
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                waitingForWalkToBackpack = true;
                hintWalk.SetActive(true);
            },
            Condition = () => !waitingForWalkToBackpack,
            DelayAfter = 0f
        });

        // Step 26: Backpack disappears, start first choice
        steps.Add(new IntroStep
        {
            OnStart = () =>
            {
                backpack.SetActive(false);
                StartChoiceSequence();
            },
            Condition = () => true,
            DelayAfter = 0f
        });
    }

    void StartChoiceSequence()
    {
        choiceStep = 1;
        ShowChoiceItems();
    }

    void ShowChoiceItems()
    {
        waitingForChoice = true;

        // Hide all first
        cheese.SetActive(false);
        knife.SetActive(false);
        mat.SetActive(false);
        toothbrush.SetActive(false);
        hoodie.SetActive(false);
        piggybank.SetActive(false);

        switch (choiceStep)
        {
            case 1:
                cheese.SetActive(true);
                knife.SetActive(true);
                break;
            case 2:
                mat.SetActive(true);
                toothbrush.SetActive(true);
                break;
            case 3:
                hoodie.SetActive(true);
                piggybank.SetActive(true);
                break;
        }
    }

    void Update()
    {
        // Handle jump input
        if (waitingForJump && (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space)))
        {
            waitingForJump = false;
            StartCoroutine(PerformJump());
        }

        // Handle walking to backpack
        if (waitingForWalkToBackpack && Vector3.Distance(player.transform.position, backpack.transform.position) < 0.5f)
        {
            waitingForWalkToBackpack = false;
            hintWalk.SetActive(false);
        }

        // Handle choice selection
        if (waitingForChoice)
        {
            if (choiceStep == 1)
            {
                if (Vector3.Distance(player.transform.position, cheese.transform.position) < 1f)
                {
                    SelectItem("cheese");
                    cheese.SetActive(false);
                }
                else if (Vector3.Distance(player.transform.position, knife.transform.position) < 1f)
                {
                    SelectItem("knife");
                    knife.SetActive(false);
                }
            }
            else if (choiceStep == 2)
            {
                if (Vector3.Distance(player.transform.position, mat.transform.position) < 1f)
                {
                    SelectItem("mat");
                    mat.SetActive(false);
                }
                else if (Vector3.Distance(player.transform.position, toothbrush.transform.position) < 1f)
                {
                    SelectItem("toothbrush");
                    toothbrush.SetActive(false);
                }
            }
            else if (choiceStep == 3)
            {
                if (Vector3.Distance(player.transform.position, hoodie.transform.position) < 1f)
                {
                    SelectItem("hoodie");
                    hoodie.SetActive(false);
                }
                else if (Vector3.Distance(player.transform.position, piggybank.transform.position) < 1f)
                {
                    SelectItem("piggybank");
                    piggybank.SetActive(false);
                }
            }
        }
    }

    void SelectItem(string item)
    {
        if (choiceStep == 1) selectedItem1 = item;
        else if (choiceStep == 2) selectedItem2 = item;

        waitingForChoice = false;
        choiceStep++;

        if (choiceStep <= 3)
        {
            ShowChoiceItems();
        }
        else
        {
            // Tutorial complete!
            Debug.Log($"Player chose: {selectedItem1}, {selectedItem2}");
            // Save to PlayerPrefs or GameManager here
            StartCoroutine(EndIntro());
        }
    }

    IEnumerator PerformJump()
    {
        playerRb.gravityScale = originalGravity;
        playerRb.AddForce(Vector2.up * 8f, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.5f);
        playerRb.gravityScale = 0;
        playerRb.velocity = Vector2.zero;
    }

    IEnumerator KickPlayer()
    {
        boot.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        float direction = player.transform.position.x > 0 ? -1f : 1f;
        StartCoroutine(MovePlayer(new Vector3(player.transform.position.x + (direction * 3f), 0, 0), 0.3f));
        yield return new WaitForSeconds(0.5f);
        boot.SetActive(false);
    }

    IEnumerator MovePlayer(Vector3 target, float duration)
    {
        Vector3 start = player.transform.position;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / duration;
            player.transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }
        player.transform.position = target;
    }

    IEnumerator RunIntro()
    {
        foreach (var step in steps)
        {
            step.OnStart?.Invoke();
            yield return new WaitUntil(() => step.Condition());
            yield return new WaitForSeconds(step.DelayAfter);
        }
    }

    IEnumerator EndIntro()
    {
        hintWalk.SetActive(false);
        hintJump.SetActive(false);
        // Load next scene or enable gameplay
        yield return new WaitForSeconds(1f);
        Debug.Log("Intro complete! Starting game...");
    }

    [System.Serializable]
    public class IntroStep
    {
        public System.Action OnStart;
        public System.Func<bool> Condition;
        public float DelayAfter;
    }
}