using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;


[System.Serializable]
public enum InputName
{
    None, L_stick, R_stick, Start, Select, Cross_up, Cross_right, Cross_down,
    Cross_left, L1, R1, L2, R2, Triangle, Circle, X, Square, wasd, arrows, alt, space, ctrl, enter, empty, Shift
}

public class InputController : MonoBehaviour
{
    public event Action<bool> TestModeChanged;
    public enum Action
    {
        None, MoveLeft, MoveRight, MoveUp, MoveDown, MenuLeft, MenuRight, MenuUp, MenuDown, CamLeft, CamRight, CamUp, CamDown,
        MainCategoryPrev, MainCategoryNext, EnemyNext, EnemyPrev, SubCategoryPrev, SubCategroyNext, MainActionPrev, MainActionNext, SubActionPrev, SubActionNext,
        Inventory, MainMenu, Execute, Exit, Show, Skip, Purchase, Delete, Pause, ZoomIn, ZoomOut, Jump, CenterOnPlayer, PanDown, PanLeft, PanRight, PanUp, ModeToggle,
    }
    private IPlayerController playerController;
    public GameObject CameraObject;

    public HintSprites hintSprites;

    private bool panAvailable = true;
    private bool zoomAvailable = true;

    private bool isForwardingExit = false;
    private bool isForwardingSkip = false;
    private bool isForwardingInventory = false;
    private bool isForwardingMainMenu = false;

    public bool isRightHanded = true;

    public GameObject PauseMenu;
    private CameraHandler cameraHandler;
    private bool Test = false;
    private bool isGamepad;

    public static Dictionary<InputName, Sprite> GamepadSprite;
    public static Dictionary<Action, KeyCode> InputMap_Keyboard;
    public static Dictionary<Action, KeyCode> InputMap_Gamepad;

    private const float AnalogStickThreshold = 0.25f;
    private const float KeyboardPanSpeedMultiplier = 0.35f;

    private Modus modus;

    private string Move_horz;
    private string Move_vert;
    private string Cam_horz;
    private string Cam_vert;

    public GameObject worldPlayer;
    public GameObject cityPlayer;
    public GameObject combatPlayer;

    private IInputHandler playerScript;
    private IInputHandler sceneScript;

    public static InputController Instance;
    void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        CameraObject = Camera.main.gameObject;
        if (hintSprites == null)
        {
            HintSprites[] loadedHintSprites = Resources.LoadAll<HintSprites>("");
            if (loadedHintSprites.Length > 0) hintSprites = loadedHintSprites[0];
            else Debug.LogWarning("No HintSprites found in Resources. Please create one in Resourses.");
        }
        if (PauseMenu == null)
        {
            if (PauseMenu == null)
            {
                PauseMenu = GameObject.Find("PauseMenu");
                if (PauseMenu == null)
                {
                    Debug.LogWarning("PauseMenu reference is not assigned! Please ensure it's present in the scene.");
                }
            }
        }
        Instance = this;
        GameObject managerFolder = GameObject.Find("Manager");
        if (managerFolder != null) this.transform.SetParent(managerFolder.transform);
    }
    void Start()
    {
        isGamepad = GameManager.Instance.GetGamepad();

        if (playerController == null)
        {
            if (worldPlayer != null)
            {
                SetPlayerController(worldPlayer);
            }
            else
            {
                Debug.LogWarning("InputController: No initial player assigned.");
            }
        }

        cameraHandler = CameraObject.GetComponent<CameraHandler>();
        initSpriteMapping();
        initInputMappimg();
        InitKeyboardMapping();
        InitGamepadMapping();
        InitGamepadAxis(isRightHanded);
        Test = GameManager.Instance.GetTest();
        if (Test) Debug.LogWarning(" START() => game runs in Test Modus");
    }

    public void SetHintForwarding(bool mainMenu, bool gameplay, bool inventory)
    {
        isForwardingMainMenu = mainMenu;
        isForwardingExit = gameplay;
        isForwardingInventory = inventory;
    }
    void Update()
    {
        HandleMenus();
        HandleCamera();
        HandleGameplay();
        if (Input.GetKey(KeyCode.AltGr) && Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log(((MonoBehaviour)playerController).gameObject.name);
            ToggleTest();
        }
    }

    private void HandleMenus()
    {
        if (StateManager.Instance == null) return;
        if (InputMap_Keyboard == null || InputMap_Gamepad == null) return;

        bool pausePressed = Input.GetKeyDown(InputMap_Keyboard[Action.Pause])
                         || Input.GetKeyDown(InputMap_Gamepad[Action.Pause]);
        if (pausePressed)
            StateManager.Instance.TryTogglePause();
    }
    private void ToggleTest()
    {
#if UNITY_EDITOR
        Test = !Test;
#else
        Test = false;
#endif

        // Invoke the event if there are any subscribers
        TestModeChanged?.Invoke(Test);
    }

    public void SetHintForwarding(bool skip, bool exit, bool inventory, bool mainMenu)
    {
        isForwardingExit = exit;
        isForwardingInventory = inventory;
        isForwardingMainMenu = mainMenu;
        isForwardingSkip = skip;
    }
    private void PanCamera()
    {
        if (!panAvailable) return;

        Vector2 panInput = new Vector2(Input.GetAxis(Cam_horz), Input.GetAxis(Cam_vert));
        Vector2 keyboardInput = new Vector2(
            (Input.GetKey(InputMap_Keyboard[Action.PanRight]) ? 1f : 0f)
                - (Input.GetKey(InputMap_Keyboard[Action.PanLeft]) ? 1f : 0f),
            (Input.GetKey(InputMap_Keyboard[Action.PanUp]) ? 1f : 0f)
                - (Input.GetKey(InputMap_Keyboard[Action.PanDown]) ? 1f : 0f));

        if (keyboardInput.sqrMagnitude > 1f) keyboardInput.Normalize();
        panInput += keyboardInput * KeyboardPanSpeedMultiplier;

        if (panInput.sqrMagnitude > 0f)
        {
            cameraHandler.PanManualAnalog(panInput.x, panInput.y, invertXAxis: false);
        }
    }

    private void ZoomCamera()
    {
        if (!zoomAvailable) return;

        if (Input.GetKeyDown(InputMap_Keyboard[Action.ZoomIn]) || Input.GetKeyDown(InputMap_Gamepad[Action.ZoomIn]))
        {
            cameraHandler.ZoomInManual();
        }
        else if (Input.GetKeyDown(InputMap_Keyboard[Action.ZoomOut]) || Input.GetKeyDown(InputMap_Gamepad[Action.ZoomOut]))
        {
            cameraHandler.ZoomOutManual();
        }
    }
    private void CenterOnPlayer()
    {
        // ----- Center on player -----
        if (Input.GetKeyDown(InputMap_Keyboard[Action.CenterOnPlayer])
            || Input.GetKeyDown(InputMap_Gamepad[Action.CenterOnPlayer]))
        {
            cameraHandler.MoveManualCenter();
        }
    }

    public Sprite[] GetSprites(ActionName actionName)
    {
        List<Sprite> returnSprites = new List<Sprite>();

        return returnSprites.ToArray();
    }
    public void RegisterPlayer(IInputHandler scriptForInput)
    {
        playerScript = scriptForInput;
    }

    public void RegisterScene(IInputHandler scriptForInput)
    {
        sceneScript = scriptForInput;
    }

    private void HandleCamera()
    {
        // Nothing to do when current camera mode disallows camera input
        if (StateManager.IsPaused) return;

        if (!cameraHandler.IsCameraInputAllowed) return;

        // ----- Mode toggle (Pan <-> Zoom) -----
        if (Input.GetKeyDown(InputMap_Keyboard[Action.ModeToggle])
            || Input.GetKeyDown(InputMap_Gamepad[Action.ModeToggle]))
        {
            cameraHandler.ToggleInputMode();
        }

        // ----- Right stick: pan or zoom, routed by InputMode -----
        Vector2 stick = new Vector2(Input.GetAxis(Cam_horz), Input.GetAxis(Cam_vert));

        if (cameraHandler.InputMode == CameraHandler.CameraInputMode.Pan && cameraHandler.CanPan)
        {
            if (stick.sqrMagnitude > 0.02f)
                cameraHandler.PanManualAnalog(stick.x, stick.y, invertXAxis: false);
        }
        else if (cameraHandler.InputMode == CameraHandler.CameraInputMode.Zoom && cameraHandler.CanZoom)
        {
            cameraHandler.ZoomAnalog(stick.y);
        }

        // ----- Keyboard pan (always available; useful for dev) -----
        Vector2 kb = new Vector2(
            (Input.GetKey(InputMap_Keyboard[Action.PanRight]) ? 1f : 0f)
                - (Input.GetKey(InputMap_Keyboard[Action.PanLeft]) ? 1f : 0f),
            (Input.GetKey(InputMap_Keyboard[Action.PanUp]) ? 1f : 0f)
                - (Input.GetKey(InputMap_Keyboard[Action.PanDown]) ? 1f : 0f));
        if (kb.sqrMagnitude > 1f) kb.Normalize();
        if (kb.sqrMagnitude > 0f && cameraHandler.CanPan)
            cameraHandler.PanManualAnalog(kb.x, kb.y, invertXAxis: false);

        // ----- Keyboard zoom (hold for analog feel; useful for dev) -----
        if (Input.GetKey(InputMap_Keyboard[Action.ZoomIn]) && cameraHandler.CanZoom)
            cameraHandler.ZoomAnalog(-1f);
        if (Input.GetKey(InputMap_Keyboard[Action.ZoomOut]) && cameraHandler.CanZoom)
            cameraHandler.ZoomAnalog(+1f);

        // ----- Center on player -----
        if (Input.GetKeyDown(InputMap_Keyboard[Action.CenterOnPlayer])
            || Input.GetKeyDown(InputMap_Gamepad[Action.CenterOnPlayer]))
        {
            cameraHandler.MoveManualCenter();
        }
    }
    private void HandleTest()
    {
        if (Input.GetKeyDown(KeyCode.Home))
        {
            playerController.ResetPlayerPosition();
        }
        if (Input.GetKeyDown(KeyCode.Keypad5))
        {
            cameraHandler.MoveManualCenter();
        }
        if (Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            cameraHandler.ResetZoomManual();
        }
    }
    private void HandleGameplay()
    {

        if (playerController == null || (playerController as MonoBehaviour) == null)
        {
            Debug.LogWarning("HandleGameplay: playerController is null or destroyed!");
            return;
        }
        if (StateManager.IsPaused)
        {
            playerController.Move(0f, 0f, false);
            return;
        }

        float horizontalInput = Input.GetAxis(Move_horz);
        float verticalInput = Input.GetAxis(Move_vert);

        bool moveLeftPressed = Input.GetKey(InputMap_Keyboard[Action.MoveLeft]);
        bool moveRightPressed = Input.GetKey(InputMap_Keyboard[Action.MoveRight]);
        bool moveUpPressed = Input.GetKey(InputMap_Keyboard[Action.MoveUp]);
        bool moveDownPressed = Input.GetKey(InputMap_Keyboard[Action.MoveDown]);

        if (moveLeftPressed == moveRightPressed)
        {
            horizontalInput = moveLeftPressed ? 0f : horizontalInput;
        }
        else
        {
            horizontalInput = moveLeftPressed ? -1.0f : 1.0f;
        }

        if (moveUpPressed == moveDownPressed)
        {
            verticalInput = moveUpPressed ? 0f : verticalInput;
        }
        else
        {
            verticalInput = moveUpPressed ? 1.0f : -1.0f;
        }

        bool jumpInput = (Input.GetKeyDown(InputMap_Keyboard[Action.Jump]) || Input.GetKeyDown(InputMap_Gamepad[Action.Jump]));

        float filteredHorizontalInput = FilterInput(horizontalInput, AnalogStickThreshold);
        float filteredVerticalInput = FilterInput(verticalInput, AnalogStickThreshold);

        playerController.Move(filteredHorizontalInput, filteredVerticalInput, jumpInput);
    }

    private float FilterInput(float rawInput, float threshold)
    {
        if (Mathf.Abs(rawInput) < threshold)
        {
            return 0f;
        }
        else
        {
            return rawInput;
        }
    }

    public IPlayerController GetPlayerController()
    {
        return playerController;
    }

    public void SetPlayerController(GameObject player)
    {
        if (player == null)
        {
            playerController = null;
            return;
        }

        IPlayerController newController = player.GetComponent<IPlayerController>();

        if (newController == null)
        {
            Debug.LogError($"{player.name} does not implement IPlayerController");
            return;
        }

        if (!(newController is MonoBehaviour newMB))
        {
            Debug.LogError($"{player.name} has an IPlayerController that is not a MonoBehaviour");
            return;
        }

        IPlayerController oldController = playerController;
        MonoBehaviour oldMB = oldController as MonoBehaviour;

        if (ReferenceEquals(oldController, newController))
        {
            if (!player.activeSelf) player.SetActive(true);
            ResetInputStates();
            return;
        }

        playerController = newController;

        if (oldMB != null && oldMB.gameObject != player)
        {
            Debug.Log($"[SetPlayerController] OLD controller: {oldMB.gameObject.name}");
            oldController.Move(0f, 0f, false);
            oldMB.gameObject.SetActive(false);
        }

        if (!player.activeSelf) player.SetActive(true);

        Debug.Log($"[SetPlayerController] NEW controller: {newMB.gameObject.name}");

        ResetInputStates();
    }

    private void ResetInputStates()
    {
        // Reset any input flags or states that might be holding references
        // This is optional but can help with input forwarding issues
        if (playerController != null)
        {
            // Force reset movement to prevent stuck inputs
            playerController.Move(0f, 0f, false);
        }
    }
    private void initSpriteMapping()
    {
        GamepadSprite = new Dictionary<InputName, Sprite>();
        GamepadSprite.Add(InputName.L_stick, hintSprites.L_stick);
        GamepadSprite.Add(InputName.R_stick, hintSprites.R_stick);
        GamepadSprite.Add(InputName.Start, hintSprites.StartSprite);
        GamepadSprite.Add(InputName.Select, hintSprites.Select);
        GamepadSprite.Add(InputName.Cross_up, hintSprites.Cross);
        GamepadSprite.Add(InputName.Cross_right, hintSprites.Cross);
        GamepadSprite.Add(InputName.Cross_down, hintSprites.Cross);
        GamepadSprite.Add(InputName.Cross_left, hintSprites.Cross);
        GamepadSprite.Add(InputName.L1, hintSprites.L1);
        GamepadSprite.Add(InputName.R1, hintSprites.R1);
        GamepadSprite.Add(InputName.L2, hintSprites.L2);
        GamepadSprite.Add(InputName.R2, hintSprites.R2);
        GamepadSprite.Add(InputName.Triangle, hintSprites.Triangle);
        GamepadSprite.Add(InputName.Circle, hintSprites.Circle);
        GamepadSprite.Add(InputName.X, hintSprites.X);
        GamepadSprite.Add(InputName.Square, hintSprites.Square);
        GamepadSprite.Add(InputName.Shift, hintSprites.shift);
    }

    private void initInputMappimg()
    {
        //  InputMap = new Dictionary<ActionName, PlayerInput>();
        //  InputMap.Add(ActionName.move, move_horz);
        //  InputMap.Add(ActionName.moveCamera, moveCamera_horz);
        //  InputMap.Add(ActionName.zoomIn, zoomCamera_in);
        //  InputMap.Add(ActionName.zoomOut, zoomCamera_out);
        //  InputMap.Add(ActionName.jump, jump);
        //  InputMap.Add(ActionName.inventory, openInventory);
        //  InputMap.Add(ActionName.mainMenu, openMainMenu);
        //  InputMap.Add(ActionName.actionMenu, openActionMenu);
        //  InputMap.Add(ActionName.show, show);
        //  InputMap.Add(ActionName.skip, skip);
        //  InputMap.Add(ActionName.selectEnemy, selectEnemy);
        //  InputMap.Add(ActionName.selectMainCategory, selectMainCategory);
        //  InputMap.Add(ActionName.selectSubCatecory, selectSubCategory);
        //  InputMap.Add(ActionName.execute, execute);
        //  InputMap.Add(ActionName.exit, exit);
        //  InputMap.Add(ActionName.delete, delete);
        //  InputMap.Add(ActionName.purchase, purchase);
        //  InputMap.Add(ActionName.selectMainAction, selectMainAction);
        //  InputMap.Add(ActionName.selectSubAction, selectSubAction);
        //  InputMap.Add(ActionName.pause, pause);
        //  InputMap.Add(ActionName.cursor, moveCursor_horz);
    }

    private void InitGamepadAxis(bool rightHanded)
    {
        if (rightHanded)
        {
            Move_horz = "leftX";
            Move_vert = "leftY";
            Cam_horz = "rightX";
            Cam_vert = "rightY";
        }
        else
        {
            Cam_horz = "leftX";
            Cam_vert = "leftY";
            Move_horz = "rightX";
            Move_vert = "rightY";
        }
    }

    public void InitKeyboardMapping()
    {
        InputMap_Keyboard = new Dictionary<Action, KeyCode>();

        // ── MOVEMENT (WASD) ──────────────────────────────
        InputMap_Keyboard[Action.MoveLeft] = KeyCode.A;
        InputMap_Keyboard[Action.MoveRight] = KeyCode.D;
        InputMap_Keyboard[Action.MoveUp] = KeyCode.W;
        InputMap_Keyboard[Action.MoveDown] = KeyCode.S;

        // ── CAMERA PAN (arrows) ──────────────────────────
        InputMap_Keyboard[Action.PanLeft] = KeyCode.LeftArrow;
        InputMap_Keyboard[Action.PanRight] = KeyCode.RightArrow;
        InputMap_Keyboard[Action.PanUp] = KeyCode.UpArrow;
        InputMap_Keyboard[Action.PanDown] = KeyCode.DownArrow;

        // Numpad camera aliases (kept; harmless, and some players prefer them)
        InputMap_Keyboard[Action.CamLeft] = KeyCode.Keypad4;
        InputMap_Keyboard[Action.CamRight] = KeyCode.Keypad6;
        InputMap_Keyboard[Action.CamUp] = KeyCode.Keypad8;
        InputMap_Keyboard[Action.CamDown] = KeyCode.Keypad2;

        // ── CAMERA ZOOM / MODE / CENTER ──────────────────
        InputMap_Keyboard[Action.ZoomIn] = KeyCode.KeypadPlus;
        InputMap_Keyboard[Action.ZoomOut] = KeyCode.KeypadMinus;
        InputMap_Keyboard[Action.ModeToggle] = KeyCode.Tab;
        InputMap_Keyboard[Action.CenterOnPlayer] = KeyCode.C;   // was Keypad5

        // ── MENU NAVIGATION (lists / categories) ─────────
        InputMap_Keyboard[Action.MenuLeft] = KeyCode.LeftArrow;
        InputMap_Keyboard[Action.MenuRight] = KeyCode.RightArrow;
        InputMap_Keyboard[Action.MenuUp] = KeyCode.UpArrow;
        InputMap_Keyboard[Action.MenuDown] = KeyCode.DownArrow;

        InputMap_Keyboard[Action.MainCategoryNext] = KeyCode.PageUp;
        InputMap_Keyboard[Action.MainCategoryPrev] = KeyCode.PageDown;

        InputMap_Keyboard[Action.SubCategoryPrev] = KeyCode.LeftBracket;  // [  — was LeftArrow (dup)
        InputMap_Keyboard[Action.SubCategroyNext] = KeyCode.RightBracket; // ]  — was LeftArrow (dup)

        InputMap_Keyboard[Action.MainActionPrev] = KeyCode.Home;   // was UpArrow (dup w/ MenuUp)
        InputMap_Keyboard[Action.MainActionNext] = KeyCode.End;    // was DownArrow (dup w/ MenuDown)

        InputMap_Keyboard[Action.SubActionPrev] = KeyCode.Comma;   // ,
        InputMap_Keyboard[Action.SubActionNext] = KeyCode.Period;  // .

        InputMap_Keyboard[Action.EnemyPrev] = KeyCode.PageUp;
        InputMap_Keyboard[Action.EnemyNext] = KeyCode.PageDown;

        // ── CONFIRM / CANCEL / ACTIONS ───────────────────
        InputMap_Keyboard[Action.Execute] = KeyCode.Return;   // Confirm = Enter
        InputMap_Keyboard[Action.Purchase] = KeyCode.Return;   // Purchase = Enter (same context family)
        InputMap_Keyboard[Action.Cancel] = KeyCode.Escape;   // NEW — replaces Action.Exit
        InputMap_Keyboard[Action.Pause] = KeyCode.Escape;   // Start equivalent (gamepad-only in new design)
        InputMap_Keyboard[Action.Jump] = KeyCode.Space;
        InputMap_Keyboard[Action.Skip] = KeyCode.Backspace; // context: dialog only
        InputMap_Keyboard[Action.Delete] = KeyCode.Delete;    // was Backspace (dup w/ Skip)
        InputMap_Keyboard[Action.Inventory] = KeyCode.I;        // was RightShift
        InputMap_Keyboard[Action.Show] = KeyCode.F;        // was I (now taken by Inventory)
        InputMap_Keyboard[Action.MainMenu] = KeyCode.Tab;      // was RightControl — see notes
    }

    public void InitGamepadMapping()
    {
        // Debug.Log(" +++ init Gamepad mapping ++++");

        InputMap_Gamepad = new Dictionary<Action, KeyCode>();

        InputMap_Gamepad.Add(Action.MoveLeft, KeyCode.None);
        InputMap_Gamepad.Add(Action.MoveRight, KeyCode.None);
        InputMap_Gamepad.Add(Action.MoveUp, KeyCode.None);
        InputMap_Gamepad.Add(Action.MoveDown, KeyCode.None);

        InputMap_Gamepad.Add(Action.MenuLeft, KeyCode.None);
        InputMap_Gamepad.Add(Action.MenuRight, KeyCode.None);
        InputMap_Gamepad.Add(Action.MenuUp, KeyCode.None);
        InputMap_Gamepad.Add(Action.MenuDown, KeyCode.None);

        InputMap_Gamepad.Add(Action.CamLeft, KeyCode.None);
        InputMap_Gamepad.Add(Action.CamRight, KeyCode.None);
        InputMap_Gamepad.Add(Action.CamUp, KeyCode.None);
        InputMap_Gamepad.Add(Action.CamDown, KeyCode.None);

        InputMap_Gamepad.Add(Action.MainCategoryNext, KeyCode.JoystickButton4);    // 4 = L1
        InputMap_Gamepad.Add(Action.MainCategoryPrev, KeyCode.JoystickButton5);  // 5 = R1

        InputMap_Gamepad.Add(Action.SubCategoryPrev, KeyCode.JoystickButton6);    // 6 = L2
        InputMap_Gamepad.Add(Action.SubCategroyNext, KeyCode.JoystickButton7);    // 7 = L3

        InputMap_Gamepad.Add(Action.MainActionPrev, KeyCode.None);
        InputMap_Gamepad.Add(Action.MainActionNext, KeyCode.None);

        InputMap_Gamepad.Add(Action.SubActionPrev, KeyCode.None);
        InputMap_Gamepad.Add(Action.SubActionNext, KeyCode.None);

        InputMap_Gamepad.Add(Action.EnemyPrev, KeyCode.JoystickButton5);  // 4 = L1
        InputMap_Gamepad.Add(Action.EnemyNext, KeyCode.JoystickButton6);  // 5 = R1

        InputMap_Gamepad.Add(Action.Pause, KeyCode.JoystickButton8);   // 8  = select
        InputMap_Gamepad.Add(Action.Inventory, KeyCode.JoystickButton12);   // 0  = Triangle
        InputMap_Gamepad.Add(Action.MainMenu, KeyCode.JoystickButton9);   // 9  = Start
        InputMap_Gamepad.Add(Action.Jump, KeyCode.JoystickButton2);   // 2  = X
        // The right stick zooms while Zoom mode is selected; reserve stick clicks for center/toggle.
        InputMap_Gamepad.Add(Action.ZoomIn, KeyCode.None);
        InputMap_Gamepad.Add(Action.ZoomOut, KeyCode.None);
        InputMap_Gamepad[Action.CenterOnPlayer] = KeyCode.JoystickButton10; // L3
        InputMap_Gamepad.Add(Action.ModeToggle, KeyCode.JoystickButton11);  // R3

        InputMap_Gamepad.Add(Action.Skip, KeyCode.JoystickButton0);   // 0 = Triangle  
        InputMap_Gamepad.Add(Action.Exit, KeyCode.JoystickButton9);   // 9 = Start
        InputMap_Gamepad.Add(Action.Show, KeyCode.JoystickButton3);   // 3 = Square
        InputMap_Gamepad.Add(Action.Execute, KeyCode.JoystickButton2);   // 2 = X
        InputMap_Gamepad.Add(Action.Purchase, KeyCode.JoystickButton1);   // 1 = Circle
        InputMap_Gamepad.Add(Action.Delete, KeyCode.JoystickButton0);   // 0 =Triangle

        InputMap_Gamepad.Add(Action.PanLeft, KeyCode.None);  // Controlled by left stick axis
        InputMap_Gamepad.Add(Action.PanRight, KeyCode.None);
        InputMap_Gamepad.Add(Action.PanUp, KeyCode.None);
        InputMap_Gamepad.Add(Action.PanDown, KeyCode.None);

        //  Cross => up= 12; right= 13; down= 14; left= 15
    }
}
