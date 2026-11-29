/*
Game Architecture: Rules Draft
Draft from our interview, 27 November 2026. Nothing here changes your code. It is a set of rules to agree on first.
1. Core concepts
• One Unity scene. Everything is switched on and off with SetActive. (Decided)
• Root: the main place the active member is in: dungeon/sidescroller, city, plane voyage, ship voyage. Only one exists at a time. Switching roots destroys the old one and builds the new one; nothing of the old root is kept. (Decided)
• Overlay: stacks on top of the live root and returns to the exact spot when closed: turn-based battle, campfire, shop, crafting, accommodation, services, phone menu, pause. (Decided) Beach and fishing trip also count as overlays, because you return to the same city or harbour. (Decided)
• Member avatar: the city, combat and world player (IPlayerController) are only views. The member's data lives elsewhere. (Decided)
2. Party and swapping
• The phone is the main menu. You can swap members at any time by calling them, except during battle and crafting. (Decided)
• Swapping drops the old member's overlays and root and builds the new member's root. (Decided in principle)
• Per member: gold, inventory, visa days, location record. Shared: recipes, journal entries, homes, calendar (global). (Decided)
• Each mode declares whether the phone is allowed. If a shop is open when you call, it closes. (Decided)
• Member data is a plain data object per member, with one static pointer to the active member (is the index of party array ). Avatars and the inventory point to it. The inventory must not sit on a root-specific avatar. (decided)
• Perishable items need a per-item entry with the time acquired, because a shared item asset cannot remember it. (Decided)
3. Catch-up when you return to an absent member
• Absent members are not simulated. When you switch back, one catch-up step runs. (Decided)
• Same day: same place, roughly; no exact cell needed. Later: he left the dungeon or the campfire and is in the next city, at a home (homes are shared) or in a hotel. Very long: his trip ended and he is at home in his home town. Food spoils by elapsed time. (Decided)
• Locked places (prison, hospital) keep him there. (Decided that he cannot be teleported out; the release rule is open)
• A dungeon's destination follows from its two city names. (Decided)
• Visa days count down only for nights the member sleeps as the active player, so they are frozen while he is away. Home town needs no visa. (Decided)
• Stored per absent member: place type and id, time he was left (absolute), arrival time if travelling, locked-until, home town. (decided)
• Rules are checked in this order: locked, in transit, then elapsed time. Any random choice derives from a hash of member plus time, so switching back twice gives the same result. (decided)
• If catch-up moves him over a border, he gets a fresh visa. (Decided)
• Open: the actual thresholds (every pass of morning routine = one day passed).
4. Time
• The active member's clock is the global clock. The calendar is global. The player can speed up or slow down the day/night cycle. (Decided)
Situation
Clock
Status
Pause
stopped
Decided
Menus and phone
very slow
Decided
Turn-based battle
very slow
Decided
City
medium (a little FOMO because of the visa)
Decided
Dungeon
faster than city (cross it before night)
Decided
Crafting, shop, restaurant
fixed jump, e.g. crafting 120 min
Decided
Plane
arrives within a day
Decided
Sleep, campfire rest
jump to next morning ( campfire = cooking option and or sleepg)

• Every mode declares its rate. The top of the overlay stack decides. Effective rate = mode rate times the player's speed setting. (decided))
• A jump is Advance(minutes) and must fire the time events it passes. Sleep and forced-sleep checks must not rely on landing on an exact hour (today a jump past 21:00 or 04:00 skips them). (decided)
• Add one ever-growing absolute time counter next to the calendar (needed for left-at and arrival times) and a unit finer than hours. (decided)
• TimeManager should not depend on StateManager. (Decided)
• Open: the actual rate numbers. ( will need play testing, ballance and fine tuning)
5. Travel
• Plane and ship are playable roots. The fisher boat is the exception: a fishing minigame that returns to the same harbour (an overlay on the city). (Decided)
• Travel time is a chance to switch members. Skipping is only allowed when no other member is available (dead, prison and so on). A popup appears on landing or arrival. (Decided)
• Boats: free if you work as a chef (at least one 2-star dish before switching or skipping), cruise ship expensive and without crafting, tiny boat controlled by yourself. Plane: a cabin screen or a flappy-bird-like level. (Decided)
• A travelling member is a member state with an arrival time. Skipping is a clock jump to the arrival time. The arrival popup is a clock event. The 2-star dish and the prison/hospital release are the same mechanism: an exit condition on the root. (decided)
• Open: what happens if you swap back to a member mid-trip before arrival; how long boat trips last.
a swap back to a transit blocked state will show , hospital room/ prison cell ( or graveyard? ), plane/ ship cabin  
6. Rebuilding and randomness
• A city is rebuilt from its seed. Small differences are acceptable; a swapped building counts as the city changing over time. (Decided)
• Three seeded styles exist: the shared stream (SeededRandom)(dynamic random = monsterspawn , unique once events) and the coordinate hash (as in BiomeTileProvider). Prefer the coordinate hash where possible, because it does not depend on call order. (decided)
• Known risks of the shared stream: using DynamicRandom by mistake (same method names), extra draws between SetSeed and the end of generation, Resources.LoadAll order and asset changes, and the culture-sensitive string.Compare in the dungeon seed. (Noted)
• BiomeTileProvider does not mix the city seed into its hash, so cities of the same biome share the same ground pattern per coordinate. Fine if intended. (Noted)
• Optional: an editor script that builds a city twice, compares a fingerprint and logs the generation time. It is a new file and touches nothing existing. (already exists)
• Open: generation time (decides whether a swap needs a loading screen). a city generation takes abou 40ns to 70ns on my weak machine, loading transition screen arent for hide generation only, but also for nostaliga and early rpg feeling
7. Data storage
• ScriptableObject assets hold definitions that never change at runtime (like BiomeTileProvider). Changing values (gold, inventory, visa days, location) live in plain runtime objects that can be saved. (decided)
• Open: are the member ScriptableObjects asset files or created at runtime, and is there a save system today?
we will have 3 starting party mambers hardcoded , every other new member will be a befriended npc, all npc are procedual generated and every npc can be turned into party member
8. Rules for AI tools (adapt to your CityBuilder README)
• Additive changes only: no refactors, no renames, no merging classes; move code instead of rewriting it.
• Keep RNG calls and their order unchanged.
• One concept per change, with small diffs to review. Ask before changing public methods of StateManager or TimeManager.
• Keep the existing static style; per-member data goes through the active-member pointer.
(decided)
9. Open decisions
1.  Thresholds for same day, a few days, a long time. ( just wake up time = 1 day passed , not 24 hours )
2.  Swapping back to a member who is mid-trip. ( we will actual return to blocked transition screen , like cell or cabin)
3.  Boat trip durations.( plane trip duration ) for plane trips we have a world map and measure distance for prize , we want something singular for boat trips ( plane ) duration
4.  Member ScriptableObjects: asset or runtime, and saving. ( for strting mebers copy of hardcoded everything else procedual generated and runtime only, we will have a save system for runtime members)
5.  Fresh visa when catch-up crosses a border. ( we have a system were we decide visa days , default 3 day +/- malus/bonus for element of zodiac = burocratic city = earth, and taurus = earth +1 day , + luck from zodiac )
6.  Phone during shop: close the shop on swap? ( shopping mini games are fast about 1-2 minutes, so no phone in shop )
7.  Are members in prison reachable by phone, and dead members not? ( yes members in prison are reachable by phone ) just know we only have 1 reason for prison ( unpaid depth in buerocratic
' ( opressive ) cities only, we may add more crimes later, like murder or violance , maybe selling bad(poisend ) food, stealing) 
8.  Generation time of a city. a city generation is about 40ns to 90 ns

*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class StateManager : MonoBehaviour
{
    private Vector3 position = Vector3.zero;

    // Add this enum for camera focus types
    public enum CameraFocusType
    {
        FollowPlayer,    // Camera follows a moving player
        FixedAnchor,     // Camera stays at a fixed position/anchor
        NoFollow         // Camera doesn't follow anything (manual control only)
    }

    [System.Serializable]
    public class CameraAnchor
    {
        public string anchorId;      // e.g., "city_center", "shop_counter"
        public Vector3 position;
        public bool isStatic;        // If true, camera stays here; if false, camera can pan from here
    }

    [System.Serializable]
    public class GameState
    {
        public StateDefinition stateDefinition;
        public SceneSettings sceneSettings;
        public PlayerSettings playerSettings;
        public GameplaySettings gameplaySettings;
        public CameraHandler.CameraModeType cameraMode; // Now uses simplified enum

        public CameraFocusType cameraFocusType = CameraFocusType.FollowPlayer;
        public string cameraAnchorId = "";
    }

    public enum StateKind
    {
        Gameplay,   // world / city / dungeon / combat — a "root" you can be in
        Overlay,    // inventory, shop, dialog, crafting, phone, pause-as-overlay?
        MainMenu,   // title / party-call screen
        Blocked     // prison cell, hospital, plane cabin — nothing to cancel into
    }

    [System.Serializable]
    public class StateDefinition
    {
        public string stateId;

        public StateKind kind;
        // TIME
        public int timeScale;
        public bool pausesWorldTime;

        // CAMERA
        public CameraHandler.CameraModeType cameraMode;

        // INPUT
        public bool allowsMovement;
        public bool allowsCameraControl;

        // WORLD BEHAVIOR
        public bool blocksEnemyAI;
    }

    [System.Serializable]
    public class AudioProfile
    {
        public float ambienceVolume;
        public float musicVolume;
        public float sfxVolume;
    }



    public AudioProfile silentAudioProfile;
    public AudioProfile discoveryAudioProfile;
    public AudioProfile intenseAudioProfile;
    public StateDefinition worldState;
    public StateDefinition menuState;
    public StateDefinition cityState;
    public StateDefinition combatState;

    public StateDefinition shopState;
    public StateDefinition inventoryState;
    public StateDefinition restaurantState;

    [FormerlySerializedAs("akkomandationState")]
    public StateDefinition accommodationState;

    public StateDefinition travelState;

    public static StateManager Instance { get; private set; }

    public GameObject PauseMenu;
    private bool isPaused;
    public static bool IsPaused => Instance != null && Instance.isPaused;

    private CameraHandler cam;

    public GameObject mainCamera;
    public GameObject sky;
    public GameObject blur;
    public GameObject Taskbar;

    private GameObject oldPlayer;

    // NEW: Reference to city player for camera focusing
    public GameObject worldPlayer;
    public GameObject cityPlayer;

    // NEW: Camera anchors list
    public List<CameraAnchor> cameraAnchors = new List<CameraAnchor>();
    private Dictionary<string, CameraAnchor> anchorDictionary;

    public GameState defaultGameState;

    private GameState currentGameState;
    private Stack<GameState> stateStack = new Stack<GameState>();

    [Header("Taskbar Integration")]
    [SerializeField]
    private TaskbarController taskbarController;

    public void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        // Build anchor dictionary
        anchorDictionary = new Dictionary<string, CameraAnchor>();
        foreach (var anchor in cameraAnchors)
        {
            if (!string.IsNullOrEmpty(anchor.anchorId))
                anchorDictionary[anchor.anchorId] = anchor;
        }

        // Create default state if not assigned in inspector
        if (defaultGameState == null)
        {
            CreateDefaultGameState();
        }
    }

    public void Start()
    {
        if (Instance != this) return;

        cam = mainCamera.GetComponent<CameraHandler>();

        if (IsStateComplete(defaultGameState))
        {
            ApplyState(defaultGameState, pushCurrent: false);
        }
        else
        {
            Debug.LogError("No default game state available!");
        }
    }

    private void CreateDefaultGameState()
    {
        defaultGameState = new GameState();

        // Create StateDefinition
        defaultGameState.stateDefinition = new StateDefinition
        {
            stateId = "Default",
            timeScale = 1,
            pausesWorldTime = false,
            cameraMode = CameraHandler.CameraModeType.World, // Use simplified enum
            allowsMovement = true,
            allowsCameraControl = true,
            blocksEnemyAI = false
        };

        // Create SceneSettings (you need to define this class)
        defaultGameState.sceneSettings = new SceneSettings
        {
            sceneTag = "DefaultScene",
            isZoom = true,
            isPan = true,
            showSky = true,
            isBackgroundBlured = false
        };

        // Create PlayerSettings (you need to define this class)
        defaultGameState.playerSettings = new PlayerSettings
        {
            playerTag = "DefaultPlayer",
            isPlayerVisible = true
        };

        // Create GameplaySettings (you need to define this class)
        defaultGameState.gameplaySettings = new GameplaySettings
        {
            inGameTimeProgression = 1,
            isPausable = true,
            isSkipAble = false,
            isExitable = false,
            hasInventar = true,
            hasMainMenu = true,
            taskbarLayout = GameplaySettings.TaskbarLayout.Travel
        };

        defaultGameState.cameraMode = CameraHandler.CameraModeType.World; // Use simplified enum
        defaultGameState.cameraFocusType = CameraFocusType.FollowPlayer;
        defaultGameState.cameraAnchorId = "";

        Debug.Log("Created default game state");
    }

    // ─────────────────────────────────────────────
    // PUBLIC API
    // ─────────────────────────────────────────────

    public void PushState(GameState newState)
    {
        if (currentGameState != null)
            stateStack.Push(currentGameState);

        ApplyState(newState, pushCurrent: false);
    }

    public void PopState()
    {
        if (stateStack.Count == 0)
        {
            Debug.LogWarning("State stack empty!");
            return;
        }

        GameState previous = stateStack.Pop();
        ApplyState(previous, pushCurrent: false);
    }

    public void ClearStack()
    {
        stateStack.Clear();
    }

    public void ChangeState(GameState newState)
    {
        // Root switch: replaces the current state and drops all overlays.
        ClearStack();
        ApplyState(newState, pushCurrent: false);
    }

    // ─────────────────────────────────────────────
    // CORE APPLY LOGIC (ONLY PLACE THAT CHANGES GAME)
    // ─────────────────────────────────────────────

    private static bool IsStateComplete(GameState s)
    {
        return s != null
            && s.stateDefinition != null
            && s.sceneSettings != null
            && s.playerSettings != null
            && s.gameplaySettings != null
            && !string.IsNullOrEmpty(s.sceneSettings.sceneTag)
            && !string.IsNullOrEmpty(s.playerSettings.playerTag);
    }

    private void ApplyState(GameState newState, bool pushCurrent)
    {
        Debug.Log($"Applying state: {newState?.stateDefinition?.stateId ?? "NULL"}");

        if (newState == null)
        {
            Debug.LogError("newState is NULL");
            return;
        }
        // Validate first, change nothing if the state is incomplete.
        if (newState.stateDefinition == null ||
            newState.sceneSettings == null ||
            newState.playerSettings == null ||
            newState.gameplaySettings == null)
        {
            Debug.LogError($"GameState '{newState.stateDefinition?.stateId}' is incomplete (empty settings or tags), keeping the previous state.");
            return;
        }

        // ── TASKBAR LAYOUT ──────────────────────────
        if (taskbarController != null)
        {
            taskbarController.SetTaskbarLayout(newState.gameplaySettings.taskbarLayout);
            Debug.Log($"Taskbar layout set to: {newState.gameplaySettings.taskbarLayout}");
        }

        // ── TASKBAR VISIBILITY ──────────────────────
        if (Taskbar != null)
        {
            bool taskbarVisible = newState.gameplaySettings.taskbarLayout != GameplaySettings.TaskbarLayout.None;
            Taskbar.SetActive(taskbarVisible);
            Debug.Log($"Taskbar visibility: {taskbarVisible}");
        }

        // ── WORLD / SCENE SWITCH ───────────────────
        TagManager.ActivateForState(
            newState.sceneSettings.sceneTag,
            newState.playerSettings.playerTag
        );

        GameObject newScene = TagManager.FindGameObjectWithTag(newState.sceneSettings.sceneTag);
        GameObject newPlayer = TagManager.FindGameObjectWithTag(newState.playerSettings.playerTag);

        if (newScene == null)
            Debug.LogError("Scene not found: " + newState.sceneSettings.sceneTag);

        if (newPlayer == null)
            Debug.LogError("Player not found: " + newState.playerSettings.playerTag);

        if (newScene != null) newScene.SetActive(true);

        if (oldPlayer != null && oldPlayer != newPlayer)
            oldPlayer.SetActive(false);

        oldPlayer = newPlayer;

        if (InputController.Instance != null)
        {
            Debug.Log($"Setting player controller to: {newPlayer?.name ?? "null"}");
            InputController.Instance.SetPlayerController(newPlayer);
        }

        if (newPlayer != null)
            newPlayer.SetActive(newState.playerSettings.isPlayerVisible);

        // ── CAMERA (FIXED SINGLE SOURCE OF TRUTH) ──
        if (cam != null)
        {
            cam.SetCameraMode(newState.cameraMode);
            cam.SetCameraMovement(
                newState.sceneSettings.isZoom,
                newState.sceneSettings.isPan,
                newState.playerSettings.isPlayerVisible
            );

            // NEW: Set camera focus based on state
            SetCameraFocus(newState.cameraFocusType, newState.cameraAnchorId);
        }

        // ── VISUAL LAYERS ──────────────────────────
        if (sky != null)
        {
            sky.SetActive(newState.sceneSettings.showSky);
            FitSkyToScreen fitSky = sky.GetComponent<FitSkyToScreen>();
            if (fitSky != null) fitSky.FitToScreen();
        }

        if (blur != null)
            blur.SetActive(newState.sceneSettings.isBackgroundBlured);

        if (Taskbar != null)
            Taskbar.SetActive(
                newState.gameplaySettings.taskbarLayout != GameplaySettings.TaskbarLayout.None
            );

        // ── INPUT ───────────────────────────────────
        if (InputController.Instance != null)
        {
            InputController.Instance.SetHintForwarding(
                true, true, true
            /*
            newState.stateDefinition,
            newState.gameplaySettings.isSkipAble,
            newState.gameplaySettings.isExitable,
            newState.gameplaySettings.hasInventar,
            newState.gameplaySettings.hasMainMenu,
            newState.gameplaySettings.taskbarLayout
            */
            );
        }

        // ── TIME ────────────────────────────────────
        TimeManager.SetInGameTimeProgression(newState.stateDefinition.timeScale);
        TimeManager.SetPaused(isPaused || newState.stateDefinition.pausesWorldTime);

        // ── UPDATE STATE ────────────────────────────
        currentGameState = newState;

        if (pushCurrent)
        {
            stateStack.Push(newState);
        }
    }

    // What Esc / B / Backspace should call — one method, StateManager decides.
    public void RequestCancel()   // or RequestBack()
    {
        switch (CurrentKind)
        {
            case StateKind.Gameplay:
                if (CanPause()) SetPaused(true);
                break;

            case StateKind.Paused:
                SetPaused(false);
                break;

            case StateKind.Overlay:      // inventory, shop, dialog, crafting, phone…
                PopState();              // closes the overlay, returns to what was under it
                break;

            case StateKind.MainMenu:
                // no-op, or open quit confirm — your call
                break;
        }
    }

    // Called by InputController. The current state decides if pausing is allowed.
    public void TryTogglePause()
    {
        if (currentGameState != null
            && currentGameState.gameplaySettings != null
            && !currentGameState.gameplaySettings.isPausable)
            return;

        SetPaused(!isPaused);
    }

    // ─────────────────────────────────────────────
    // CAMERA FOCUS SYSTEM
    // ─────────────────────────────────────────────

    private void SetCameraFocus(CameraFocusType focusType, string anchorId = "")
    {
        if (cam == null) return;

        switch (focusType)
        {
            case CameraFocusType.FollowPlayer:
                GameObject playerToFollow = GetAppropriatePlayer();
                if (playerToFollow != null)
                {
                    GameObject controlled = GetCurrentPlayer();
                    cam.PlayerPosition = (controlled != null ? controlled : playerToFollow).transform;
                    cam.SetPlayerFollowing(true);
                    Debug.Log($"Camera following: {playerToFollow.name}");
                }
                else
                {
                    Debug.LogWarning("No player found to follow!");
                    cam.SetPlayerFollowing(false);
                }
                break;

            case CameraFocusType.FixedAnchor:
                if (anchorDictionary.ContainsKey(anchorId))
                {
                    CameraAnchor anchor = anchorDictionary[anchorId];
                    cam.SetPlayerFollowing(false);
                    cam.transform.position = new Vector3(
                        anchor.position.x,
                        anchor.position.y,
                        cam.transform.position.z
                    );
                    cam.SetAnchorConstraints(!anchor.isStatic); // Can pan if not static
                    Debug.Log($"Camera fixed to anchor: {anchorId} at {anchor.position}");
                }
                else
                {
                    Debug.LogError($"Anchor not found: {anchorId}");
                    cam.SetPlayerFollowing(false);
                }
                break;

            case CameraFocusType.NoFollow:
                cam.SetPlayerFollowing(false);
                Debug.Log("Camera has no follow target");
                break;
        }
    }

    private GameObject GetAppropriatePlayer()
    {
        // Check which player should be active based on current state
        if (currentGameState != null)
        {
            string playerTag = currentGameState.playerSettings.playerTag;

            // You can add logic here to determine which player to use
            // For example, if the tag contains "city", use cityPlayer
            if (playerTag.Contains("City") || playerTag.Contains("city"))
                return cityPlayer != null ? cityPlayer : oldPlayer;
            else if (playerTag.Contains("World") || playerTag.Contains("world"))
                return worldPlayer != null ? worldPlayer : oldPlayer;
        }

        // Fallback to the currently active player
        return oldPlayer;
    }

    // ─────────────────────────────────────────────
    // PLAYER
    // ─────────────────────────────────────────────

    public GameObject GetCurrentPlayer()
    {
        return oldPlayer;
    }

    public int GetCurrentPlayerIndex()
    {
        return WorldStateManager.Instance != null ? WorldStateManager.Instance.getActiveCharacter() : 0;
    }

    // NEW: Get appropriate player for camera
    public GameObject GetCameraTargetPlayer()
    {
        return GetAppropriatePlayer();
    }

    // ─────────────────────────────────────────────
    // PAUSE SYSTEM
    // ─────────────────────────────────────────────

    private void TogglePause()
    {
        bool newState = !PauseMenu.activeSelf;
        SetPaused(newState);
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;

        if (PauseMenu != null)
            PauseMenu.SetActive(paused);

        bool statePausesTime = currentGameState != null
        && currentGameState.stateDefinition != null
        && currentGameState.stateDefinition.pausesWorldTime;
        TimeManager.SetPaused(paused || statePausesTime);

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetPaused(paused);

        // later:
        // EnemyManager.SetPaused(paused);
        // PlayerManager.SetPaused(paused);
    }

    // Add these methods to StateManager for easy state creation

    public GameState CreateDungeonState()
    {
        return new GameState
        {
            stateDefinition = new StateDefinition
            {
                stateId = "Dungeon",
                timeScale = 1,
                pausesWorldTime = false,
                cameraMode = CameraHandler.CameraModeType.World,
                allowsMovement = true,
                allowsCameraControl = true,
                blocksEnemyAI = false
            },
            sceneSettings = new SceneSettings
            {
                sceneTag = "DungeonScene",
                isZoom = true,
                isPan = true,
                showSky = false,
                isBackgroundBlured = false
            },
            playerSettings = new PlayerSettings
            {
                playerTag = "DungeonPlayer",
                isPlayerVisible = true
            },
            gameplaySettings = new GameplaySettings
            {
                inGameTimeProgression = 1,
                isPausable = true,
                isSkipAble = false,
                isExitable = false,
                hasInventar = true,
                hasMainMenu = true,
                taskbarLayout = GameplaySettings.TaskbarLayout.Dungeon
            },
            cameraMode = CameraHandler.CameraModeType.World,
            cameraFocusType = CameraFocusType.FollowPlayer,
            cameraAnchorId = ""
        };
    }

    public GameState CreateCombatState()
    {
        return new GameState
        {
            stateDefinition = new StateDefinition
            {
                stateId = "Combat",
                timeScale = 0, // Pause or slow time in combat
                pausesWorldTime = true,
                cameraMode = CameraHandler.CameraModeType.Combat,
                allowsMovement = false,
                allowsCameraControl = true,
                blocksEnemyAI = false
            },
            sceneSettings = new SceneSettings
            {
                sceneTag = "CombatScene",
                isZoom = true,
                isPan = false,
                showSky = true,
                isBackgroundBlured = false
            },
            playerSettings = new PlayerSettings
            {
                playerTag = "CombatPlayer",
                isPlayerVisible = true
            },
            gameplaySettings = new GameplaySettings
            {
                inGameTimeProgression = 0,
                isPausable = true,
                isSkipAble = false,
                isExitable = false,
                hasInventar = true,
                hasMainMenu = true,
                taskbarLayout = GameplaySettings.TaskbarLayout.Combat
            },
            cameraMode = CameraHandler.CameraModeType.Combat,
            cameraFocusType = CameraFocusType.FollowPlayer,
            cameraAnchorId = ""
        };
    }

    public GameState CreateCityState()
    {
        return new GameState
        {
            stateDefinition = new StateDefinition
            {
                stateId = "City",
                timeScale = 1,
                pausesWorldTime = false,
                cameraMode = CameraHandler.CameraModeType.World,
                allowsMovement = true,
                allowsCameraControl = true,
                blocksEnemyAI = false
            },
            sceneSettings = new SceneSettings
            {
                sceneTag = "CityScene",
                isZoom = true,
                isPan = true,
                showSky = true,
                isBackgroundBlured = false
            },
            playerSettings = new PlayerSettings
            {
                playerTag = "CityPlayer",
                isPlayerVisible = true
            },
            gameplaySettings = new GameplaySettings
            {
                inGameTimeProgression = 1,
                isPausable = true,
                isSkipAble = false,
                isExitable = true,
                hasInventar = true,
                hasMainMenu = true,
                taskbarLayout = GameplaySettings.TaskbarLayout.City
            },
            cameraMode = CameraHandler.CameraModeType.World,
            cameraFocusType = CameraFocusType.FollowPlayer,
            cameraAnchorId = ""
        };
    }

    // Add to StateManager
    public void RefreshTaskbar()
    {
        if (taskbarController != null && currentGameState != null)
        {
            taskbarController.SetTaskbarLayout(currentGameState.gameplaySettings.taskbarLayout);

            // Update specific modules with current data
            UpdateTaskbarModules();
        }
    }

    private void UpdateTaskbarModules()
    {
        // Update VisaTimer if active
        var visaTimer = taskbarController.GetComponentInChildren<VisaTimer>();
        if (visaTimer != null && visaTimer.gameObject.activeInHierarchy)
        {
            visaTimer.updateVisaTimer(); // Or a refresh method
        }

        // Update other modules as needed
    }

    // Call this when returning from pause/menu
    public void OnReturnFromMenu()
    {
        RefreshTaskbar();
    }
}
