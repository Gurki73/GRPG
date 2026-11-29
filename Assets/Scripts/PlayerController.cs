using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour, IInputHandler, IPlayerController
{
    #region Variables
    public Person_Apearance apearance;
    // W A I T I N G
    private Vector3 defaultFrontScale = new Vector3(5f, 5f, 1f);
    private float defaultGravity = 1.0f;
    private const float DefaultGravity = 1.0f;
    public HandGesturesController LeftHandGesture;
    public HandGesturesController RightHandGesture;

    public bool isOnAPit = false;

    public MouthManager mouthController;
    // R U N N I N G
    private Vector3 defaultProfileScale = new Vector3(4f, 5f, 1f);
    public GameObject runningParticles;

    private float VelocityThreshold = 0.15f;
    private float walkingTimer = 0f;
    private const float maxAirTime = 2.7f;
    private const float WalkSpeed = 8.0f;
    private const float RunSpeed = 22.0f;
    private const float RunStateAnalogStickSensetive = 0.95f;
    // J U M P I N G
    public ParticleSystem dustParticles;
    private const float JumpForce = 600f;
    private const float WalkJumpVerticalMultiplier = 0.72f;
    private const float WalkJumpHorizontalMultiplier = 0.2f;
    private const float LongJumpVerticalMultiplier = 0.92f;
    private const float LongJumpHorizontalMultiplier = 0.275f;
    private const float AirControlSpeed = 9.5f;
    private const float DropAirControlSpeed = 11.0f;
    private const float MaxMidairGatheredSpeed = WalkSpeed;
    private const float LongJumpAirControlLockTime = 0.12f;
    private const float DropGravityMultiplier = 5.2f;
    private const float LongJumpDashBoost = 11.0f;
    private const float LongJumpDashLift = 120.0f;
    private const float SomersaultDashDuration = 0.75f;
    private const float SomersaultDashSpeed = 18.0f;
    private const float SomersaultDashRotations = 2.0f;
    private const float SomersaultEndDownwardNudge = 350.0f;
    private const int SomersaultDownwardNudgeFrames = 10;
    private float airTime = 0f;

    private float tiltAngle = 0f;
    private float maxAirTilt = 5.0f;
    private const float HighjumpMultiplier = 1.65f;
    private const float HighJumpPreparationTime = 0.84f;
    private const float HighJumpCompressedHeightMultiplier = 0.60f;
    private const float HighJumpCompressedWidthMultiplier = 1.20f;
    private const float HighJumpApexVelocityThreshold = 0.2f;
    private const float HighJumpApexDownwardPush = 6.0f;
    private const float MaxWorldHeight = 20.0f;
    private const float CeilingBounceDownSpeed = 3.0f;
    private const float GroundCheckDistance = 0.35f;
    private const float GroundContactNormalThreshold = 0.2f;
    private const float GroundDetectionIgnoreAfterJump = 0.12f;
    private const int PitfallDisableColliderFrames = 5;
    private const float PitfallInitialDownwardSpeed = 1.5f;
    private const float SafetyResetIdleTime = 1.0f;
    private const float SafetyResetVelocityThreshold = 0.05f;
    private const float AirtimegravityScaleMultiplier = 1.01f;
    private const float JumpCooldown = 0.15f;
    private bool isDropSoundPlaying = false;
    private bool isAirDropping = false;
    private bool isLongJumping = false;
    private bool canTriggerLongJumpSomersault = false;
    private bool hasTriggeredLongJumpSomersault = false;

    private float footstepTimer = 0f;
    private const float FootstepIntervalWalk = 0.40f;
    private const float FootstepIntervalRun = 0.22f;
    private const float FootstepIntervalCrawl = 0.90f;
    private const float FootstepIntervalWade = 0.65f;
    private const float FootstepPitchWalk = 1.0f;
    private const float FootstepPitchRun = 1.2f;
    private const float FootstepPitchCrawl = 0.75f;
    private const float FootstepPitchWade = 0.85f;
    private const float FootstepVolume = 0.65f;
    private bool hasPlayedHurtScream = false;

    public AudioClip DropSound;
    public AudioClip FootstepSound;      // For walking/running footsteps
    public AudioClip WaterFootstepSound;
    public AudioClip JumpSound;          // For jump initiation
    public AudioClip HurtScreamSound;    // For pain screams during recovery/injury
    public AudioClip LandingSound;
    public AudioClip ShortJumpSound;
    public AudioClip JumpChargeSound;
    public AudioClip SplashSound;
    public AudioClip SommersaultSound;
    public AudioClip FallingSound;
    // C R A W L I N G
    private Vector3 defaultDuckScale = new Vector3(5f, 3.75f, 1f);
    private const float CrawlSpeed = 5.0f;
    private const float WadingSpeed = CrawlSpeed;
    private const float DropForce = 400.0f;
    private const float CrawlingGravity = 4.0f;
    // C L I M B I N G 
    private float defaultClimbingGravity = 0.0f;
    private const float ClimbSpeed = 8.0f;
    private const float LadderCheckDistance = 0.35f;
    public LayerMask detectionLayer;
    public float grabableDetectionRadius = 1f;
    public LayerMask ladderLayer;
    private Rigidbody2D grabbedRigidbody;
    // R E C O V E R I N G
    private const float StandstillThreshold = 0.125f;
    private const float RecoveryTime = 1.25f;
    private const float StopMotionReductionPercentage = 0.005f;
    private const float RecoveryMaxLoopTime = 2.0f;
    private const float mentThreshold = 0.8f;
    private const float RunTimeThreshold = 0.85f;
    private const float RotationThreshold = 20.0f;
    private const float RecoveryDuration = 1.0f;
    public ParticleSystem injuriesParticles;
    public ParticleSystem bloodParticles;
    public ParticleSystem waterParticles;

    public LayerMask pitfallLayer;
    public LayerMask groundLayer;
    public LayerMask waterLayer;
    private SpriteRenderer spriteRenderer;
    private readonly ContactPoint2D[] groundContacts = new ContactPoint2D[8];
    private readonly RaycastHit2D[] groundCastHits = new RaycastHit2D[8];

    private float direction = 1f;
    private Rigidbody2D playableChar;
    private bool isGrounded = false;
    private bool takeInput = true;
    private float ignoreGroundUntilTime = 0f;
    private float safetyResetIdleTimer = 0f;
    private float airControlLockUntilTime = 0f;
    private float longJumpDirection = 1f;
    private bool isSomersaultDashing = false;
    private readonly HashSet<int> activeWaterColliders = new HashSet<int>();
    private const int WaterExitDebounceFrames = 75;
    private const float WaterHitboxHeightScale = 0.42f;
    private const float WaterSinkGravityMultiplier = 1.35f;
    private const float WaterEntrySinkForce = 90.0f;
    public bool isInWater = false;
    private Coroutine pendingWaterExitCoroutine;

    private Vector2 defaultHitboxSize;
    private Vector2 defaultHitboxOffset;
    private bool hasStoredDefaultHitboxShape = false;

    public GameObject hitboxCapsule; // optional reference to hitbox/capsule visuals
    private Collider2D playerHitboxCollider; // auto-detected BoxCollider2D/Collider2D on this GameObject
    private bool isHitboxVisible = false;
    private Coroutine pitfallCoroutine;

    private float BottomLimitScreen;
    private float TopLimitScreen;
    [HideInInspector]
    public PlayerState currentState = PlayerState.Waiting;
    private Vector2 currentVelocity;
    private float currentRotation;
    // private Coroutine recoveryCoroutine;
    // private Coroutine inputDelayCoroutine;

    private float runSpeedMultiplier = 1f;

    public enum PlayerState { Waiting, Walking, Running, Wading, Airborne, Ducking, Crawling, Climbing, Grabbing, Recovering, Flying, Pitfall }

    #endregion
    //     sssss   sssssssss     ssssss      ssssss     ssssssss
    //    ss          ss        ss    ss     ss   ss       ss
    //    sssss       ss        ssssssss     sssss         ss
    //        ss      ss        ss    ss     ss  ss        ss
    //    sssss       ss        ss    ss     ss   ss       ss

    public static PlayerController Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // DontDestroyOnLoad(gameObject); 
    }
    void Start()
    {
        GameObject Body = gameObject.transform.Find("Body").gameObject;
        Body.SetActive(true);
        apearance = Body.GetComponent<Person_Apearance>();
        apearance.showAll();

        currentState = PlayerState.Airborne;

        TopLimitScreen = 2f * Camera.main.orthographicSize;
        BottomLimitScreen = -1.5f * Camera.main.orthographicSize;

        spriteRenderer = GetComponent<SpriteRenderer>();
        playableChar = GetComponent<Rigidbody2D>();
        playerHitboxCollider = GetComponent<Collider2D>();
        playableChar.gravityScale = DefaultGravity;

        if (hitboxCapsule == null)
        {
            hitboxCapsule = transform.Find("Hitbox")?.gameObject;
            if (hitboxCapsule == null)
                hitboxCapsule = transform.Find("Capsule")?.gameObject;
        }

        if (playerHitboxCollider == null && hitboxCapsule != null)
        {
            playerHitboxCollider = hitboxCapsule.GetComponent<Collider2D>();
        }

        UpdateHitboxVisibility();

        runningParticles.SetActive(false);
        injuriesParticles.gameObject.SetActive(true);
        injuriesParticles.Stop();
        bloodParticles.gameObject.SetActive(true);
        bloodParticles.Stop();
        dustParticles.gameObject.SetActive(true);
        dustParticles.Stop();
        if (waterParticles != null)
        {
            waterParticles.gameObject.SetActive(true);
            waterParticles.Stop();
        }

        CacheDefaultHitboxShape();
    }
    void OnEnable()
    {
        if (InputController.Instance == null)
        {
            GameObject inputControllerObject = new GameObject("InputController");
            inputControllerObject.tag = "Always";
            inputControllerObject.SetActive(true);
            inputControllerObject.AddComponent<InputController>();
        }
        InputController.Instance.RegisterPlayer(this);
    }

    void Update()
    {
        if (!Test) return;
        ShowGroundedFeedback();
        UpdatePlayerSpriteColor();

        if (Input.GetKeyDown(KeyCode.F3))
        {
            ToggleHitboxVisibility();
        }
    }

    // IPlayerController implementation
    public void SetInputEnabled(bool enabled) => takeInput = enabled;
    public PlayerController.PlayerState GetPlayerState() => currentState;

    // IPlatformerController implementation
    public bool IsGrounded => isGrounded;
    public bool IsInWater => isInWater;
    public Vector2 GetVelocity() => playableChar.velocity;
    public float GetWalkingSpeed() => WalkSpeed;
    public float GetRunningSpeed() => RunSpeed;
    public void ForceState(PlayerController.PlayerState state)
    {
        switch (state)
        {
            case PlayerState.Waiting:
                TransitToWaitingState();
                break;
            case PlayerState.Walking:
                TransitToWalkingState(1f);
                break;
                // ... other states
        }
    }
    public void SetFaceDirection(FaceDirection direction)
    {
        apearance.SetFaceDirection(direction);
    }
    public void FixedUpdate()
    {
        currentVelocity = playableChar.velocity;
        currentRotation = transform.rotation.eulerAngles.z;
        float startAngle = direction > 0 ? 90f : 270f;
        runningParticles.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, startAngle - currentRotation));

        Vector3 currentPosition = playableChar.position;
        bool newIsGrounded = CheckGrounded();
        runningParticles.SetActive(!isSomersaultDashing && (Mathf.Abs(currentVelocity.x) > WalkSpeed));

        if (currentPosition.y < BottomLimitScreen) playableChar.position = new Vector3(currentPosition.x, 0, 1);
        if (currentPosition.y > TopLimitScreen) playableChar.position = new Vector3(currentPosition.x, TopLimitScreen, 1);
        if (currentPosition.y > MaxWorldHeight)
        {
            playableChar.position = new Vector2(currentPosition.x, MaxWorldHeight);
            playableChar.velocity = new Vector2(playableChar.velocity.x, -Mathf.Max(Mathf.Abs(playableChar.velocity.y), CeilingBounceDownSpeed));
            currentVelocity = playableChar.velocity;
        }

        if (TryResolveWaterState(newIsGrounded))
        {
            return;
        }

        UpdateSafetyResetIdleTimer();
        if (safetyResetIdleTimer >= SafetyResetIdleTime)
        {
            ForceResetToGroundedWaitingState();
            return;
        }

        if (newIsGrounded != isGrounded)
        {
            isGrounded = newIsGrounded;
            if (isGrounded) onPlayerTouchDown();
        }
        if ((currentState == PlayerState.Airborne || currentState == PlayerState.Flying) && isGrounded)
        {
            onPlayerTouchDown();
            return;
        }
        if (Test) visualGroundFeedback.SetActive(isGrounded);
        if (currentState != PlayerState.Flying &&
            currentState != PlayerState.Airborne &&
            currentState != PlayerState.Grabbing &&
            Mathf.Abs(Mathf.DeltaAngle(currentRotation, 0)) > RotationThreshold)
        {
            TransitToRecoveringState();
        }
        if (currentState == PlayerState.Airborne || currentState == PlayerState.Flying)
        {
            playableChar.gravityScale *= AirtimegravityScaleMultiplier;
        }
    }

    private bool TryResolveWaterState(bool groundedState)
    {
        if (!isInWater)
        {
            return false;
        }

        if (currentState == PlayerState.Climbing ||
            currentState == PlayerState.Grabbing ||
            currentState == PlayerState.Recovering)
        {
            return false;
        }

        isGrounded = groundedState;

        if (groundedState)
        {
            if (currentState == PlayerState.Airborne || currentState == PlayerState.Flying)
            {
                onPlayerTouchDown();
                return true;
            }

            if (Mathf.Abs(playableChar.velocity.x) > VelocityThreshold)
            {
                if (currentState != PlayerState.Wading)
                {
                    TransitToWadingState(Mathf.Abs(playableChar.velocity.x) > 0.01f ? playableChar.velocity.x : direction);
                }
            }
            else if (currentState != PlayerState.Wading)
            {
                TransitToWaterIdleState();
            }

            return true;
        }

        if (currentState == PlayerState.Waiting)
        {
            TransitToWaterIdleState();
            return true;
        }

        if (currentState == PlayerState.Walking || currentState == PlayerState.Running)
        {
            TransitToWadingState(Mathf.Abs(playableChar.velocity.x) > 0.01f ? playableChar.velocity.x : direction);
            return true;
        }

        return true;
    }

    private void UpdateSafetyResetIdleTimer()
    {
        if (currentState == PlayerState.Climbing ||
            currentState == PlayerState.Grabbing ||
            currentState == PlayerState.Ducking ||
            currentState == PlayerState.Crawling ||
            currentState == PlayerState.Wading ||
            isInWater)
        {
            safetyResetIdleTimer = 0f;
            return;
        }

        bool isMotionless = Mathf.Abs(playableChar.velocity.x) <= SafetyResetVelocityThreshold &&
                            Mathf.Abs(playableChar.velocity.y) <= SafetyResetVelocityThreshold;

        if (isMotionless)
        {
            safetyResetIdleTimer += Time.fixedDeltaTime;
            return;
        }

        safetyResetIdleTimer = 0f;
    }

    private void ForceResetToGroundedWaitingState()
    {
        safetyResetIdleTimer = 0f;
        ignoreGroundUntilTime = 0f;
        isGrounded = true;

        if (isInWater)
        {
            if (Mathf.Abs(playableChar.velocity.x) > VelocityThreshold)
            {
                TransitToWadingState(playableChar.velocity.x);
            }
            else
            {
                TransitToWaterIdleState();
            }
            return;
        }

        TransitToWaitingState();
    }

    //       ggggggg      gggggg       gggggg      gg     gg     gg    gg     ggggg
    //      gg            gg   gg     gg    gg     gg     gg     ggg   gg     gg   gg
    //      gg   ggg      gggggg      gg    gg     gg     gg     gggg  gg     gg   gg
    //      gg    gg      gg  gg      gg    gg     gg     gg     gg gg gg     gg   gg
    //       gggggg       gg   gg      gggggg       ggggggg      gg  gggg     ggggg
    private bool CheckGrounded()
    {
        if (Time.time < ignoreGroundUntilTime)
        {
            return false;
        }

        if (playerHitboxCollider == null)
        {
            return CheckGroundedFromCenterRay();
        }

        if (!playerHitboxCollider.enabled)
        {
            return false;
        }

        if (HasGroundContact())
        {
            return true;
        }

        return HasGroundBelowCollider();
    }

    private bool HasGroundContact()
    {
        ContactFilter2D contactFilter = new ContactFilter2D();
        contactFilter.useLayerMask = true;
        contactFilter.layerMask = groundLayer;
        contactFilter.useTriggers = false;

        int contactCount = playerHitboxCollider.GetContacts(contactFilter, groundContacts);
        for (int i = 0; i < contactCount; i++)
        {
            ContactPoint2D contact = groundContacts[i];
            if (contact.collider == null || contact.collider.isTrigger)
            {
                continue;
            }

            if (contact.normal.y >= GroundContactNormalThreshold)
            {
                return true;
            }

            // While airborne/flying, any solid impact against the ground layer should end airtime.
            if ((currentState == PlayerState.Airborne || currentState == PlayerState.Flying) &&
                playableChar.velocity.y <= 0.1f)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsStandingOnPit()
    {
        if (playerHitboxCollider == null || !playerHitboxCollider.enabled)
        {
            isOnAPit = false;
            return false;
        }

        ContactFilter2D contactFilter = new ContactFilter2D();
        contactFilter.useLayerMask = true;
        contactFilter.layerMask = pitfallLayer;
        contactFilter.useTriggers = true;

        int contactCount = playerHitboxCollider.GetContacts(contactFilter, groundContacts);
        for (int i = 0; i < contactCount; i++)
        {
            ContactPoint2D contact = groundContacts[i];
            if (contact.collider == null || contact.collider.isTrigger)
            {
                continue;
            }

            if (contact.normal.y >= GroundContactNormalThreshold && IsPitCollider(contact.collider))
            {
                AudioManager.Instance.PlaySFX(FallingSound);
                isOnAPit = true;
                return true;
            }
        }
        isOnAPit = false;
        return false;
    }

    private bool IsPitCollider(Collider2D other)
    {
        if (other == null)
        {
            return false;
        }

        return other.CompareTag("Pit") || LayerMask.LayerToName(other.gameObject.layer) == "Pit";
    }

    private bool HasGroundBelowCollider()
    {
        ContactFilter2D castFilter = new ContactFilter2D();
        castFilter.useLayerMask = true;
        castFilter.layerMask = groundLayer;
        castFilter.useTriggers = false;

        int hitCount = playerHitboxCollider.Cast(Vector2.down, castFilter, groundCastHits, GroundCheckDistance);
        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = groundCastHits[i];
            if (hit.collider == null || hit.collider.isTrigger)
            {
                continue;
            }

            if (hit.normal.y >= GroundContactNormalThreshold)
            {
                return true;
            }
        }

        return false;
    }

    private bool CheckGroundedFromCenterRay()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, GroundCheckDistance, groundLayer);
        return hit.collider != null && !hit.collider.isTrigger;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnterWater(other);

        if (!isInWater && !IsWaterCollider(other) && IsOnGroundLayer(other.gameObject.layer))
        {
            isGrounded = true;
            onPlayerTouchDown();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        ExitWater(other);
        if (!IsWaterCollider(other) && IsOnGroundLayer(other.gameObject.layer)) isGrounded = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        EnterWater(collision.collider);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        ExitWater(collision.collider);
    }

    private bool IsOnGroundLayer(int layer)
    {
        return (groundLayer & (1 << layer)) != 0;
    }

    private bool CheckLadder(bool isUp)
    {
        Vector2 castDirection = isUp ? Vector2.up : Vector2.down;
        RaycastHit2D[] hits = new RaycastHit2D[1];
        int hitCount = Physics2D.RaycastNonAlloc(transform.position, castDirection, hits, LadderCheckDistance, ladderLayer);

        if (hitCount > 0 && hits[0].collider != null && hits[0].collider.isTrigger)
        {
            return true;
        }
        return false;
    }

    public Collider2D[] DetectGrabbableObjects()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, grabableDetectionRadius, detectionLayer);
        return colliders;
    }

    //     mm      mm      mmmmmm      mm    mm     mmmmmm
    //     mmm    mmm     mm    mm     mm    mm     mm
    //     mm mmmm mm     mm    mm     mm    mm     mmmmm
    //     mm  mm  mm     mm    mm      mm  mm      mm
    //     mm      mm      mmmmmm        mmmm       mmmmmm

    #region Movement
    public void HandleMoveUp(float up) { Move(0.0f, up, false); }
    public void HandleMoveLeft(float left) { Move(left, 0.0f, false); }
    public void HandleMoveRight(float right) { Move(right, 0.0f, false); }
    public void HandleMoveDown(float down) { Move(0.0f, down, false); }
    public void HandleJump() { Move(0.0f, 0.0f, true); }
    public void Move(float moveInput, float verticalInput, bool jump)
    {
        if (!takeInput) return;
        if (StateManager.IsPaused) return;

        switch (currentState)
        {
            case PlayerState.Walking:
                HandleWalkingState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Running:
                HandleRunningState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Wading:
                HandleWadingState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Airborne:
                HandleAirborneState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Ducking:
                HandleDuckingState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Crawling:
                HandleCrawlingState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Climbing:
                HandleClimbingState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Grabbing:
                HandleGrabbingState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Recovering:
                HandleRecoveringState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Flying:
                HandleAirborneState(moveInput, verticalInput, jump);
                break;
            case PlayerState.Pitfall:
                HandlePitfallState(moveInput, verticalInput, jump);
                break;
            default:
                HandleWaitingState(moveInput, verticalInput, jump);
                break;
        }
    }

    private void HandleWaitingState(float moveInput, float verticalInput, bool jump)
    {
        if (ShouldTriggerPitfall(moveInput, jump))
        {
            StartPitfall(moveInput);
            return;
        }

        if (jump)
        {
            if (!isInWater)
            {
                TransitToAirborneState(false);
            }
            return;
        }
        if (verticalInput < 0)  //  Joystick noice already filtered in Input Controller class
        {
            if (!isInWater)
            {
                TransitToDuckingState(moveInput);
            }
            return;
        }
        if (Mathf.Abs(moveInput) > 0)
        {
            direction = moveInput > 0 ? 1f : -1f;
            if (isInWater)
            {
                TransitToWadingState(moveInput);
            }
            else
            {
                TransitToWalkingState(moveInput);
            }
            return;
        }
        if (verticalInput > 0)
        {
            if (!isInWater && CheckLadder(true))
            {
                ReverseTrapDoors(true);
                TransitToClimbingState();
                return;
            }
        }
        if (DynamicRandom.GetRandomFloat() < 0.0025f) RandomizeHandGesture();
    }
    private void RandomizeHandGesture()
    {
        HandGesture randomGesture = (HandGesture)DynamicRandom.GetRandomIntInRange(0, System.Enum.GetValues(typeof(HandGesture)).Length);

        if (DynamicRandom.GetRandomFloat() > 0.5f) LeftHandGesture.SetHandGesture(randomGesture);
        else RightHandGesture.SetHandGesture(randomGesture);
    }
    private void HandleWalkingState(float moveInput, float verticalInput, bool jump)
    {
        walkingTimer += Time.deltaTime;

        if (ShouldTriggerPitfall(moveInput, jump))
        {
            StartPitfall(moveInput);
            return;
        }

        if (jump)
        {
            if (Mathf.Abs(moveInput) > 0f)
            {
                direction = moveInput > 0 ? 1f : -1f;
            }
            if (!isInWater)
            {
                TransitToAirborneState(false);
            }
            return;
        }

        if (Mathf.Sign(moveInput) != Mathf.Sign(direction))
        {
            TransitToWaitingState();
            return;
        }
        if (walkingTimer >= RunTimeThreshold && Mathf.Abs(moveInput) > RunStateAnalogStickSensetive)
        {
            if (!isInWater)
            {
                TransitToRunningState();
            }
            else
            {
                TransitToWadingState(moveInput);
            }
            return;
        }
        if (verticalInput < 0)
        {
            if (!isInWater)
            {
                TransitToDuckingState(moveInput);
            }
            return;
        }
        if (verticalInput > 0)
        {
            if (!isInWater)
            {
                TransitToClimbingState();
            }
            return;
        }
        if (Mathf.Abs(moveInput) > 0) //  Joystick noice already filtered in Input Controller class
        {
            if (isInWater)
            {
                TransitToWadingState(moveInput);
                return;
            }

            playableChar.velocity = new Vector2(moveInput * WalkSpeed, currentVelocity.y);
            TryPlayFootstep(FootstepSound, FootstepIntervalWalk, FootstepPitchWalk, FootstepVolume);
        }
        else if (playableChar.velocity.magnitude < VelocityThreshold) // Transition to Idle state if velocity is below the threshold
        {
            footstepTimer = 0f;
            TransitToWaitingState();
            return;
        }
    }

    private void HandleRunningState(float moveInput, float verticalInput, bool jump)
    {
        if (ShouldTriggerPitfall(moveInput, jump))
        {
            StartPitfall(moveInput);
            return;
        }

        if (jump)
        {
            if (!isInWater)
            {
                TransitToAirborneState(false);
            }
            return;
        }

        if (playableChar.velocity.x > -0.1f && playableChar.velocity.x < 0.1)
        {
            Camera.main.GetComponent<CameraHandler>().ShakeCamera(0.1f, 0.2f);
            TransitToWalkingState(verticalInput);
            AudioManager.Instance.PlaySFX(DropSound);
        }
        if (Mathf.Abs(moveInput) < RunStateAnalogStickSensetive)
        {
            StartCoroutine(EnableInputAfterDelay(0.1f));
            if (isInWater)
            {
                TransitToWadingState(moveInput);
            }
            else
            {
                TransitToWalkingState(moveInput);
            }
            return;
        }
        if (Mathf.Sign(moveInput) != Mathf.Sign(direction))
        {
            if (isInWater)
            {
                TransitToWadingState(moveInput);
            }
            else
            {
                TransitToWalkingState(moveInput);
            }
            return;
        }
        if (Mathf.Abs(moveInput) > 0)  //  Joystick noice already filtered in Input Controller class
        {
            if (isInWater)
            {
                TransitToWadingState(moveInput);
                return;
            }

            playableChar.velocity = new Vector2(moveInput * RunSpeed, currentVelocity.y);
            TryPlayFootstep(FootstepSound, FootstepIntervalRun, FootstepPitchRun, FootstepVolume);
        }

    }

    private void HandleWadingState(float moveInput, float verticalInput, bool jump)
    {
        transform.rotation = Quaternion.Euler(Vector3.zero);

        if (!isInWater)
        {
            if (Mathf.Abs(moveInput) > 0f)
            {
                TransitToWalkingState(moveInput);
            }
            else
            {
                TransitToWaitingState();
            }
            return;
        }

        if (jump)
        {
            return;
        }

        if (Mathf.Abs(moveInput) > 0f)
        {
            direction = moveInput > 0 ? 1f : -1f;
            playableChar.velocity = new Vector2(moveInput * WadingSpeed, currentVelocity.y);
            TryPlayFootstep(WaterFootstepSound != null ? WaterFootstepSound : FootstepSound, FootstepIntervalWade, FootstepPitchWade, FootstepVolume * 0.85f);
            return;
        }

        playableChar.velocity = new Vector2(0f, currentVelocity.y);
        footstepTimer = 0f;
        TransitToWaterIdleState();
    }

    private void HandleAirborneState(float moveInput, float verticalInput, bool jump)
    {
        if (jump)
        {
            if (CanTriggerLongJumpSomersault())
            {
                TriggerLongJumpSomersaultDash();
            }
            return;
        }

        walkingTimer += Time.deltaTime;

        if (walkingTimer > maxAirTime)
        {
            TriggerAirDrop();
            return;
        }

        if (verticalInput < 0)
        {
            TriggerAirDrop();
        }

        if (Mathf.Abs(moveInput) > 0)
        {
            if (!isSomersaultDashing)
            {
                direction = moveInput > 0 ? 1f : -1f;
            }
            SetCharacterShape(defaultProfileScale);

            if (isSomersaultDashing)
            {
                playableChar.velocity = new Vector2(longJumpDirection * SomersaultDashSpeed, playableChar.velocity.y);
                return;
            }

            if (Time.time < airControlLockUntilTime)
            {

                if (isAirDropping)
                {
                    tiltAngle = moveInput * maxAirTilt * (0.5f);
                }
                else
                {
                    tiltAngle = moveInput * maxAirTilt * (1f);
                }

                tiltAngle = Mathf.Clamp(tiltAngle, -maxAirTilt, maxAirTilt);
                transform.rotation = Quaternion.Euler(0, 0, tiltAngle);
                return;
            }

            float currentHorizontalSpeed = playableChar.velocity.x;
            float targetAirSpeed = moveInput * MaxMidairGatheredSpeed;
            float nextHorizontalSpeed = targetAirSpeed;

            if (Mathf.Abs(currentHorizontalSpeed) > MaxMidairGatheredSpeed &&
                Mathf.Sign(currentHorizontalSpeed) == Mathf.Sign(moveInput))
            {
                // Preserve momentum from jumps/falls, but do not let air control add even more speed.
                nextHorizontalSpeed = currentHorizontalSpeed;
            }

            playableChar.velocity = new Vector2(nextHorizontalSpeed, currentVelocity.y);

            float targetTiltAngle = moveInput * maxAirTilt * (isAirDropping ? 0.5f : 1f);
            targetTiltAngle = Mathf.Clamp(targetTiltAngle, -maxAirTilt, maxAirTilt);
            transform.rotation = Quaternion.Euler(0, 0, targetTiltAngle);
        }
        else
        {
            if (isSomersaultDashing)
            {
                playableChar.velocity = new Vector2(longJumpDirection * SomersaultDashSpeed, playableChar.velocity.y);
                return;
            }

            transform.rotation = Quaternion.Euler(0, 0, Mathf.LerpAngle(transform.rotation.eulerAngles.z, 0, Time.deltaTime * 5f));
        }
    }

    private void HandleDuckingState(float moveInput, float verticalInput, bool jump)
    {
        playableChar.velocity = Vector3.zero;
        transform.rotation = Quaternion.Euler(Vector3.zero);

        if (ShouldTriggerPitfall(moveInput, jump))
        {
            StartPitfall(moveInput);
            return;
        }

        if (!isGrounded) playableChar.AddForce(new Vector3(0f, -DropForce, 0f));

        if (jump)
        {
            TransitToAirborneState(false);
            return;
        }
        if (Mathf.Abs(moveInput) > 0)
        {
            direction = moveInput > 0 ? 1f : -1f;
            TransitToCrawlingState();
            return;
        }
        if (verticalInput > 0)
        {
            TransitToWaitingState();
            return;
        }
        if (verticalInput < 0)
        {
            if (CheckLadder(false))
            {
                ReverseTrapDoors(false);
                TransitToClimbingState();
                return;
            }
        }
    }

    private void HandleCrawlingState(float moveInput, float verticalInput, bool jump)
    {
        transform.rotation = Quaternion.Euler(Vector3.zero);

        if (ShouldTriggerPitfall(moveInput, jump))
        {
            StartPitfall(moveInput);
            return;
        }

        if (Mathf.Sign(moveInput) != Mathf.Sign(direction))
        {
            TransitToDuckingState(moveInput);
            return;
        }
        if (verticalInput > 0)
        {
            TransitToWalkingState(moveInput);
            return;
        }
        if (Mathf.Abs(moveInput) > 0)
        {
            playableChar.velocity = new Vector2(moveInput * CrawlSpeed, 0);
            TryPlayFootstep(FootstepSound, FootstepIntervalCrawl, FootstepPitchCrawl, FootstepVolume * 0.8f);
        }
        else if (playableChar.velocity.magnitude < VelocityThreshold)
        {
            footstepTimer = 0f;
            TransitToDuckingState(moveInput);
            return;
        }
    }

    private void HandleClimbingState(float moveInput, float verticalInput, bool jump)
    {
        if (jump) TransitToAirborneState(false);

        if (moveInput > 0)
        {
            playableChar.gravityScale = defaultGravity;
            TransitToWaitingState();
            return;
        }
        if (Mathf.Abs(verticalInput) > 0)
        {
            if (!CheckLadder(verticalInput < 0))
            {
                playableChar.gravityScale = defaultGravity;
                TransitToWaitingState();
                return;
            }
            ReverseTrapDoors(verticalInput > 0);
            playableChar.velocity = new Vector2(0, verticalInput * ClimbSpeed);
            return;
        }
        else
        {
            playableChar.velocity = new Vector2(0, 0);
        }
    }

    private void HandlePitfallState(float moveInput, float verticalInput, bool jump)
    {
        HandleAirborneState(moveInput, verticalInput, jump);
    }

    private void HandleGrabbingState(float moveInput, float verticalInput, bool jump)
    {
        if (grabbedRigidbody == null)
        {
            Debug.LogWarning("No Rigidbody2D found on the grabbed object.");
            currentState = PlayerState.Waiting;
            return;
        }
        if (jump)
        {
            grabbedRigidbody = null;
            StartCoroutine(PerformRopeJump(grabbedRigidbody.velocity));
            return;
        }
        if (verticalInput < 0f)
        {
            grabbedRigidbody = null;
            TransitToAirborneState(true);
            return;
        }
        if (grabbedRigidbody.velocity.magnitude > 0.01f)
        {
            playableChar.velocity = grabbedRigidbody.velocity;
            return;
        }
        if (Mathf.Abs(moveInput) > 0f)
        {
            MoveRope(moveInput);
        }
    }

    private void MoveRope(float moveInput)
    {
        if (grabbedRigidbody == null)
        {
            Debug.LogWarning("No Rigidbody2D found on the grabbed object.");
            return;
        }
        grabbedRigidbody.velocity = new Vector2(moveInput * CrawlSpeed, 0);
    }
    #endregion
    private void HandleRecoveringState(float moveInput, float verticalInput, bool jump)
    {
        // Implement logic for the Recovering state
    }

    //     tttttttt   rrrrrr     aaaaa     nn    nn     ssssss    ii    tttttttt
    //        tt      rr   rr   aa   aa    nnn   nn    ss         ii       tt
    //        tt      rrrrrr    aaaaaaa    nnnn  nn    sssssss    ii       tt
    //        tt      rr  rr    aa   aa    nn  nnnn         ss    ii       tt
    //        tt      rr   rr   aa   aa    nn   nnn    ssssss     ii       tt

    private void TransitToWaitingState()
    {
        ResetAirActionFlags();
        LeftHandGesture.SetHandGesture(HandGesture.FlatHand);
        RightHandGesture.SetHandGesture(HandGesture.FlatHand);
        apearance.SetFaceDirection(FaceDirection.front);
        apearance.SetPose(Pose.Standing);
        StartCoroutine(EnableInputAfterDelay(0.12f));
        playableChar.gravityScale = DefaultGravity;
        playableChar.velocity = Vector2.zero;
        transform.rotation = Quaternion.Euler(Vector3.zero);
        currentState = PlayerState.Waiting;
        footstepTimer = 0f;
        hasPlayedHurtScream = false;
        SetCharacterShape(defaultFrontScale);
        if (isInWater)
        {
            playableChar.gravityScale = DefaultGravity * WaterSinkGravityMultiplier;
            ApplyWadingHitboxShape();
            apearance.SetWadingVisuals(true);
        }
        else
        {
            RestoreDefaultHitboxShape();
            apearance.SetWadingVisuals(false);
        }
    }

    private void TransitToWaterIdleState()
    {
        ResetAirActionFlags();
        LeftHandGesture.SetHandGesture(HandGesture.FlatHand);
        RightHandGesture.SetHandGesture(HandGesture.FlatHand);
        apearance.SetFaceDirection(FaceDirection.front);
        apearance.SetPose(Pose.Standing);
        playableChar.gravityScale = isInWater ? DefaultGravity * WaterSinkGravityMultiplier : DefaultGravity;
        playableChar.velocity = new Vector2(0f, playableChar.velocity.y);
        transform.rotation = Quaternion.Euler(Vector3.zero);
        currentState = PlayerState.Wading;
        footstepTimer = 0f;
        hasPlayedHurtScream = false;
        SetCharacterShape(defaultFrontScale);
        ApplyWadingHitboxShape();
        apearance.SetWadingVisuals(true);
    }

    private void TransitToWalkingState(float verticalInput)
    {
        ResetAirActionFlags();
        LeftHandGesture.SetHandGesture(HandGesture.FlatHand);
        RightHandGesture.SetHandGesture(HandGesture.FlatHand);
        apearance.SetFaceDirection(FaceDirection.right);
        apearance.SetPose(Pose.Walking);
        playableChar.gravityScale = DefaultGravity;
        walkingTimer = 0f;
        currentState = isInWater ? PlayerState.Wading : PlayerState.Walking;
        footstepTimer = 0f;
        SetCharacterShape(defaultProfileScale);
        if (isInWater)
        {
            ApplyWadingHitboxShape();
            apearance.SetWadingVisuals(true);
        }
        else
        {
            RestoreDefaultHitboxShape();
            apearance.SetWadingVisuals(false);
        }
    }

    private void TransitToRunningState()
    {
        ResetAirActionFlags();
        LeftHandGesture.SetHandGesture(HandGesture.Fist2);
        RightHandGesture.SetHandGesture(HandGesture.Fist2);
        apearance.SetFaceDirection(FaceDirection.right);
        apearance.SetPose(Pose.Running);
        playableChar.gravityScale = CrawlingGravity;
        currentState = PlayerState.Running;
        footstepTimer = 0f;
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);
    }

    private void TransitToAirborneState(bool drop)
    {
        LeftHandGesture.SetHandGesture(HandGesture.FlatHand);
        RightHandGesture.SetHandGesture(HandGesture.FlatHand);
        ResetAirActionFlags();
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);

        if (drop)
        {
            currentState = PlayerState.Airborne;
            TriggerAirDrop();
            return;
        }

        // Natural fall start (without down movement) - play landing sound as falling cue
        AudioManager.Instance.PlaySFX(LandingSound, 0.8f, 1f);

        playableChar.gravityScale = DefaultGravity;
        walkingTimer = 0f;

        switch (currentState)
        {
            case PlayerState.Waiting:
                currentState = PlayerState.Flying;
                apearance.SetPose(Pose.Highjumping);
                StartCoroutine(performHighJump());
                break;
            case PlayerState.Walking:
                currentState = PlayerState.Flying;
                apearance.SetPose(Pose.Jumping);
                PerformJump();
                break;
            case PlayerState.Running:
                PerformLongJump();
                break;
            case PlayerState.Ducking:
                currentState = PlayerState.Flying;
                apearance.SetPose(Pose.Highjumping);
                StartCoroutine(performHighJump());
                break;
            case PlayerState.Grabbing:
                break;
            case PlayerState.Climbing:
                break;
        }
    }

    private void TransitToDuckingState(float moveInput)
    {
        LeftHandGesture.SetHandGesture(HandGesture.ThreeFingersOut);
        RightHandGesture.SetHandGesture(HandGesture.ThreeFingersOut);
        apearance.SetFaceDirection(FaceDirection.front);
        apearance.SetPose(Pose.Ducking);
        StartCoroutine(EnableInputAfterDelay(0.12f));
        playableChar.gravityScale = CrawlingGravity;
        currentState = PlayerState.Ducking;
        Vector3 endScale = new Vector3(direction * defaultDuckScale.x, defaultDuckScale.y, defaultDuckScale.z);
        StartCoroutine(ScalePlayerSmoothly(transform.localScale, endScale, 0.15f));
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);
    }
    private void TransitToCrawlingState()
    {
        LeftHandGesture.SetHandGesture(HandGesture.CupHand);
        RightHandGesture.SetHandGesture(HandGesture.CupHand);
        apearance.SetFaceDirection(FaceDirection.right);
        apearance.SetPose(Pose.Crawling);
        playableChar.gravityScale = CrawlingGravity;
        currentState = PlayerState.Crawling;
        footstepTimer = 0f;
        SetCharacterShape(defaultDuckScale);
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);
    }
    private void TransitToClimbingState()
    {
        LeftHandGesture.SetHandGesture(HandGesture.ThumbUp);
        RightHandGesture.SetHandGesture(HandGesture.ThumbUp);
        apearance.SetFaceDirection(FaceDirection.back);
        apearance.SetPose(Pose.Climbing);
        playableChar.gravityScale = defaultClimbingGravity;
        currentState = PlayerState.Climbing;
        SetCharacterShape(defaultFrontScale);
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);
    }
    private void TransitToGrabbingState(Collider2D grabbable)
    {
        if (grabbable.CompareTag("Ladder"))
        {
            apearance.SetPose(Pose.Grabing);
            apearance.SetFaceDirection(FaceDirection.back);
            playableChar.velocity = Vector2.zero;
            playableChar.gravityScale = defaultClimbingGravity;
            TransitToClimbingState();
            return;
        }

        grabbedRigidbody = grabbable.GetComponent<Rigidbody2D>();
        if (grabbedRigidbody == null)
        {
            Debug.LogWarning("No Rigidbody2D found on the grabbable object.");
            return;
        }
        apearance.SetPose(Pose.Climbing);
        apearance.SetFaceDirection(FaceDirection.back);
        playableChar.velocity = Vector2.zero;
        playableChar.gravityScale = defaultClimbingGravity;
        currentState = PlayerState.Grabbing;
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);
    }

    private void TransitToRecoveringState()
    {
        if (!hasPlayedHurtScream)
        {
            AudioManager.Instance.PlaySFX(HurtScreamSound, 1f, UnityEngine.Random.Range(0.95f, 1.05f));
            hasPlayedHurtScream = true;
        }

        // If somersaulting in the air, play landing sound for recovery cue
        if (Mathf.Abs(Mathf.DeltaAngle(currentRotation, 0)) > RotationThreshold)
        {
            AudioManager.Instance.PlaySFX(LandingSound, 0.7f, 0.9f);
        }

        apearance.SetFaceDirection(FaceDirection.right);
        apearance.SetPose(Pose.Hurting);
        playableChar.gravityScale = DefaultGravity;
        currentState = PlayerState.Recovering;
        spriteRenderer.color = recoverColor;
        takeInput = false;
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);

        StartCoroutine(CheckRecoveryState());
    }

    private void TransitToWadingState(float moveInput)
    {
        direction = moveInput >= 0f ? 1f : -1f;
        TransitToWalkingState(moveInput);
        currentState = PlayerState.Wading;
    }

    private bool ShouldTriggerPitfall(float moveInput, bool jump)
    {
        if (pitfallCoroutine != null ||
            isInWater ||
            !isGrounded ||
            currentState == PlayerState.Climbing ||
            currentState == PlayerState.Grabbing ||
            currentState == PlayerState.Recovering)
        {
            return false;
        }

        bool hasTraversalIntent = jump || Mathf.Abs(moveInput) > 0.01f || currentState == PlayerState.Crawling;
        return hasTraversalIntent && IsStandingOnPit();
    }

    public void SetRunSpeedMultiplier(float multiplier)
    {
        runSpeedMultiplier = multiplier;
    }

    public float GetRunSpeedMultiplier()
    {
        return runSpeedMultiplier;
    }

    private void StartPitfall(float moveInput)
    {
        if (pitfallCoroutine != null)
        {
            return;
        }

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            direction = moveInput > 0f ? 1f : -1f;
        }
        AudioManager.Instance.PlaySFX(FallingSound);
        pitfallCoroutine = StartCoroutine(PerformPitfall());
    }


    private IEnumerator WaitForNextFrame(Action action)
    {
        yield return new WaitForEndOfFrame();
        action?.Invoke();
    }
    //      jjjjjjj      jj    jj     jj      jj     jjjjjj
    //      j    jj      jj    jj     jjj    jjj     jj   jj
    //           jj      jj    jj     jjjj  jjjj     jjjjjj
    //      jj   jj      jj    jj     jj jjjj jj     jj
    //       jjjjj        jjjjjj      jj  jj  jj     jj

    private void PerformJump()
    {
        AudioClip jumpStartClip = ShortJumpSound != null ? ShortJumpSound : JumpSound;
        AudioManager.Instance.PlaySFX(jumpStartClip, 1f, 1f);
        DisableGroundDetectionTemporarily(GroundDetectionIgnoreAfterJump);
        StartCoroutine(PrepareJump(JumpCooldown));
        playableChar.AddForce(new Vector2(direction * JumpForce * WalkJumpHorizontalMultiplier, JumpForce * WalkJumpVerticalMultiplier));
    }
    IEnumerator performHighJump()
    {
        float preparationTime = (currentState == PlayerState.Ducking) ? 0.01f : HighJumpPreparationTime;
        Vector3 squeezedScale = new Vector3(
            direction * defaultFrontScale.x * HighJumpCompressedWidthMultiplier,
            defaultFrontScale.y * HighJumpCompressedHeightMultiplier,
            defaultFrontScale.z);
        Vector3 endScale = new Vector3(direction * defaultFrontScale.x, defaultFrontScale.y, defaultFrontScale.z);
        apearance.SetPose(Pose.Ducking);
        if (JumpChargeSound != null)
        {
            AudioManager.Instance.PlaySFX(JumpChargeSound, 1f, 1f);
        }
        StartCoroutine(PrepareJump(preparationTime));
        StartCoroutine(ScalePlayerSmoothly(transform.localScale, squeezedScale, preparationTime, false));

        yield return new WaitForSeconds(preparationTime);
        AudioManager.Instance.PlaySFX(JumpSound, 1f, 1f);
        apearance.SetPose(Pose.Highjumping);
        transform.localScale = endScale;
        playableChar.velocity = Vector2.zero;
        playableChar.angularVelocity = 0f;

        DisableGroundDetectionTemporarily(GroundDetectionIgnoreAfterJump);
        playableChar.AddForce(new Vector2(0, JumpForce * HighjumpMultiplier));
        StartCoroutine(ApplyHighJumpApexDownwardPush());
    }

    private void PerformLongJump()
    {
        AudioManager.Instance.PlaySFX(JumpSound, 1f, 1f);
        playableChar.gravityScale = DefaultGravity;
        isGrounded = false;
        DisableGroundDetectionTemporarily(GroundDetectionIgnoreAfterJump);
        airControlLockUntilTime = Time.time + LongJumpAirControlLockTime;
        currentState = PlayerState.Airborne;
        isLongJumping = true;
        canTriggerLongJumpSomersault = true;
        longJumpDirection = direction;
        apearance.SetPose(Pose.Longjumping);
        playableChar.angularVelocity = 0f;
        transform.rotation = Quaternion.Euler(0f, 0f, -longJumpDirection * 20f);
        playableChar.AddForce(new Vector2(longJumpDirection * JumpForce * LongJumpHorizontalMultiplier, JumpForce * LongJumpVerticalMultiplier));
    }


    private IEnumerator PerformRopeJump(Vector2 ropeVelocity)
    {
        float absDelay = 0.25f;

        StartCoroutine(EnableInputAfterDelay(1.35f * absDelay));

        Quaternion initialRotation = transform.rotation;
        Quaternion midRotation = Quaternion.Euler(0, 0, direction > 0 ? -45f : 45f);
        Quaternion targetRotation = Quaternion.Euler(0, 0, direction > 0 ? 15f : -15f);

        float adjustedJumpForce = JumpForce + (ropeVelocity.magnitude * direction);

        playableChar.AddForce(new Vector2(direction * adjustedJumpForce * 0.35f, adjustedJumpForce));

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / absDelay;
            transform.rotation = Quaternion.Lerp(initialRotation, midRotation, t);
            yield return null;
        }
        t = 0f;
        while (t < 0.5f)
        {
            t += Time.deltaTime / absDelay;
            transform.rotation = Quaternion.Lerp(midRotation, targetRotation, t * 2);
            yield return null;
        }
    }

    private IEnumerator PrepareJump(float time)
    {
        playableChar.gravityScale = DefaultGravity;
        isGrounded = false;
        yield return new WaitForSeconds(time);
        currentState = PlayerState.Airborne;
    }

    private void DisableGroundDetectionTemporarily(float duration)
    {
        ignoreGroundUntilTime = Mathf.Max(ignoreGroundUntilTime, Time.time + duration);
        isGrounded = false;
    }

    private IEnumerator PerformPitfall()
    {
        ResetAirActionFlags();
        LeftHandGesture.SetHandGesture(HandGesture.FlatHand);
        RightHandGesture.SetHandGesture(HandGesture.FlatHand);
        apearance.SetFaceDirection(FaceDirection.front);
        apearance.SetPose(Pose.Jumping);
        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);

        currentState = PlayerState.Pitfall;
        footstepTimer = 0f;
        isGrounded = false;
        DisableGroundDetectionTemporarily(PitfallDisableColliderFrames * Time.fixedDeltaTime);
        playableChar.gravityScale = DefaultGravity;
        playableChar.velocity = new Vector2(playableChar.velocity.x, Mathf.Min(playableChar.velocity.y, -PitfallInitialDownwardSpeed));

        if (playerHitboxCollider != null)
        {
            playerHitboxCollider.enabled = false;
        }

        for (int i = 0; i < PitfallDisableColliderFrames; i++)
        {
            yield return new WaitForFixedUpdate();
        }

        if (playerHitboxCollider != null)
        {
            playerHitboxCollider.enabled = true;
        }

        if (currentState == PlayerState.Pitfall)
        {
            currentState = PlayerState.Airborne;
        }

        pitfallCoroutine = null;
    }

    private void onPlayerTouchDown()
    {
        bool landedFromDrop = isAirDropping;
        ResetAirActionFlags();

        if (landedFromDrop)
        {
            AudioManager.Instance.PlaySFX(DropSound, 1f, 1f);
            Camera.main.GetComponent<CameraHandler>().ShakeCamera(0.05f, 0.25f);
            dustParticles.gameObject.SetActive(true);
            dustParticles.Play();
            StartCoroutine(StopDustParticlesAfterDelay(0.25f));
        }

        if (Mathf.Abs(currentVelocity.x) > 0.25f)
        {
            footstepTimer = 0f;
            if (isInWater)
            {
                TransitToWadingState(currentVelocity.x);
            }
            else
            {
                TransitToWalkingState(currentVelocity.x);
            }
            return;
        }
        footstepTimer = 0f;
        if (isInWater)
        {
            TransitToWaterIdleState();
            return;
        }

        TransitToWaitingState();
    }

    private void ResetAirActionFlags()
    {
        isAirDropping = false;
        isLongJumping = false;
        canTriggerLongJumpSomersault = false;
        hasTriggeredLongJumpSomersault = false;
        isSomersaultDashing = false;
        playableChar.angularVelocity = 0f;
        playableChar.gravityScale = DefaultGravity;
        transform.rotation = Quaternion.Euler(Vector3.zero);
    }

    private bool CanTriggerLongJumpSomersault()
    {
        return isLongJumping && canTriggerLongJumpSomersault && !hasTriggeredLongJumpSomersault && !isGrounded;
    }

    private void TriggerLongJumpSomersaultDash()
    {
        hasTriggeredLongJumpSomersault = true;
        canTriggerLongJumpSomersault = false;
        isAirDropping = false;
        isSomersaultDashing = true;
        apearance.SetPose(Pose.Longjumping);
        playableChar.gravityScale = 0f;
        playableChar.angularVelocity = 0f;
        playableChar.velocity = new Vector2(longJumpDirection * SomersaultDashSpeed, 0f);
        airControlLockUntilTime = Time.time + SomersaultDashDuration;
        StartCoroutine(FinishSomersaultDash());
        AudioManager.Instance.PlaySFX(SommersaultSound, 0.9f, 1.15f);
    }

    private IEnumerator FinishSomersaultDash()
    {
        Quaternion startRotation = transform.rotation;
        float totalRotation = -longJumpDirection * 360f * SomersaultDashRotations;
        float elapsed = 0f;

        while (elapsed < SomersaultDashDuration && !isGrounded)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / SomersaultDashDuration);
            float currentAngle = totalRotation * progress;

            playableChar.velocity = new Vector2(longJumpDirection * SomersaultDashSpeed, 0f);
            transform.rotation = startRotation * Quaternion.Euler(0f, 0f, currentAngle);
            yield return null;
        }

        isSomersaultDashing = false;
        playableChar.angularVelocity = 0f;
        playableChar.gravityScale = DefaultGravity;
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        currentState = PlayerState.Airborne;

        if (!isGrounded)
        {
            playableChar.velocity = new Vector2(longJumpDirection * Mathf.Max(Mathf.Abs(playableChar.velocity.x), WalkSpeed), 0f);
            StartCoroutine(ApplySomersaultDownwardNudge());
        }
    }

    private IEnumerator ApplySomersaultDownwardNudge()
    {
        float downwardImpulsePerFrame = SomersaultEndDownwardNudge / SomersaultDownwardNudgeFrames;

        for (int i = 0; i < SomersaultDownwardNudgeFrames && !isGrounded; i++)
        {
            playableChar.AddForce(Vector2.down * downwardImpulsePerFrame, ForceMode2D.Impulse);
            yield return new WaitForFixedUpdate();
        }
    }

    private void TriggerAirDrop()
    {
        if (isAirDropping) return;

        isAirDropping = true;
        canTriggerLongJumpSomersault = false;
        playableChar.gravityScale = DefaultGravity * DropGravityMultiplier;
        transform.rotation = Quaternion.Euler(Vector3.zero);
        playableChar.AddForce(new Vector2(0, -DropForce));

        if (!isDropSoundPlaying)
        {
            isDropSoundPlaying = true;
            StartCoroutine(ResetDropSoundCooldown(0.25f));
        }
    }

    private void ReverseTrapDoors(bool isTopSolid)
    {
        float arcOffset = (isTopSolid) ? 180f : -180f;

        GameObject[] trapdoors = GameObject.FindGameObjectsWithTag("TrapDoor");

        if (trapdoors.Length == 0)
        {
            Debug.LogWarning("No trapdoors found in the level.");
            return;
        }

        foreach (GameObject trapdoor in trapdoors)
        {
            trapdoor.transform.Rotate(Vector3.forward, arcOffset);
        }
    }



    //      ssssss    ss   ss      sssss     sssss     ssssss
    //     ss         ss   ss     ss   ss    ss  ss    ss 
    //      sssss     sssssss     sssssss    sssss     sssss
    //          ss    ss   ss     ss   ss    ss        ss 
    //     ssssss     ss   ss     ss   ss    ss        ssssss

    private void SetCharacterShape(Vector3 ShapeVector)
    {
        transform.localScale = new Vector3(direction * ShapeVector.x, ShapeVector.y, 1f);
    }

    private void TryPlayFootstep(AudioClip clip, float interval, float pitch, float volume)
    {
        if (clip == null) return;

        footstepTimer += Time.deltaTime;
        if (footstepTimer >= interval)
        {
            AudioManager.Instance.PlaySFX(clip, volume, pitch);
            footstepTimer = 0f;
        }
    }

    private void CacheDefaultHitboxShape()
    {
        if (playerHitboxCollider is BoxCollider2D boxCollider)
        {
            defaultHitboxSize = boxCollider.size;
            defaultHitboxOffset = boxCollider.offset;
            hasStoredDefaultHitboxShape = true;
            return;
        }

        if (playerHitboxCollider is CapsuleCollider2D capsuleCollider)
        {
            defaultHitboxSize = capsuleCollider.size;
            defaultHitboxOffset = capsuleCollider.offset;
            hasStoredDefaultHitboxShape = true;
        }
    }

    private void ApplyWadingHitboxShape()
    {
        if (!hasStoredDefaultHitboxShape)
        {
            CacheDefaultHitboxShape();
        }

        float heightDifference = defaultHitboxSize.y * (1f - WaterHitboxHeightScale);
        Vector2 wadingSize = new Vector2(defaultHitboxSize.x, defaultHitboxSize.y * WaterHitboxHeightScale);
        Vector2 wadingOffset = new Vector2(defaultHitboxOffset.x, defaultHitboxOffset.y + (heightDifference * 0.5f));

        if (playerHitboxCollider is BoxCollider2D boxCollider)
        {
            boxCollider.size = wadingSize;
            boxCollider.offset = wadingOffset;
            return;
        }

        if (playerHitboxCollider is CapsuleCollider2D capsuleCollider)
        {
            capsuleCollider.size = wadingSize;
            capsuleCollider.offset = wadingOffset;
        }
    }

    private void RestoreDefaultHitboxShape()
    {
        if (!hasStoredDefaultHitboxShape)
        {
            return;
        }

        if (playerHitboxCollider is BoxCollider2D boxCollider)
        {
            boxCollider.size = defaultHitboxSize;
            boxCollider.offset = defaultHitboxOffset;
            return;
        }

        if (playerHitboxCollider is CapsuleCollider2D capsuleCollider)
        {
            capsuleCollider.size = defaultHitboxSize;
            capsuleCollider.offset = defaultHitboxOffset;
        }
    }

    private bool IsWaterCollider(Collider2D other)
    {
        return other != null &&
               ((other.tag == "pond") || (other.tag == "Pond") || (waterLayer & (1 << other.gameObject.layer)) != 0);
    }

    private void EnterWater(Collider2D other)
    {
        if (!IsWaterCollider(other))
        {
            return;
        }

        CancelPendingWaterExit();

        int colliderId = other.GetInstanceID();
        if (!activeWaterColliders.Add(colliderId) && isInWater)
        {
            return;
        }

        isInWater = true;
        footstepTimer = 0f;
        playableChar.AddForce(Vector2.down * WaterEntrySinkForce, ForceMode2D.Impulse);

        if (waterParticles != null)
        {
            waterParticles.Play();
        }

        if (SplashSound != null)
        {
            AudioManager.Instance.PlaySFX(SplashSound, 1f, 1f);
        }

        if (currentState == PlayerState.Airborne || currentState == PlayerState.Flying)
        {
            if (Mathf.Abs(playableChar.velocity.x) > VelocityThreshold)
            {
                TransitToWadingState(Mathf.Abs(playableChar.velocity.x) > 0.01f ? playableChar.velocity.x : direction);
            }
            else
            {
                TransitToWaterIdleState();
            }
            return;
        }

        if (currentState == PlayerState.Waiting && Mathf.Abs(playableChar.velocity.x) > VelocityThreshold)
        {
            TransitToWadingState(playableChar.velocity.x);
            return;
        }

        if (currentState == PlayerState.Waiting)
        {
            TransitToWaterIdleState();
            return;
        }

        if (currentState == PlayerState.Walking || currentState == PlayerState.Running)
        {
            TransitToWadingState(Mathf.Abs(playableChar.velocity.x) > 0.01f ? playableChar.velocity.x : direction);
            return;
        }

        if (currentState == PlayerState.Wading)
        {
            ApplyWadingHitboxShape();
            apearance.SetWadingVisuals(true);
        }
    }

    private void ExitWater(Collider2D other)
    {
        if (!IsWaterCollider(other))
        {
            return;
        }

        activeWaterColliders.Remove(other.GetInstanceID());
        if (activeWaterColliders.Count > 0)
        {
            return;
        }

        if (pendingWaterExitCoroutine != null)
        {
            return;
        }

        pendingWaterExitCoroutine = StartCoroutine(ExitWaterAfterDebounce());
    }

    private void CancelPendingWaterExit()
    {
        if (pendingWaterExitCoroutine == null)
        {
            return;
        }

        StopCoroutine(pendingWaterExitCoroutine);
        pendingWaterExitCoroutine = null;
    }

    private IEnumerator ExitWaterAfterDebounce()
    {
        for (int i = 0; i < WaterExitDebounceFrames; i++)
        {
            if (activeWaterColliders.Count > 0)
            {
                pendingWaterExitCoroutine = null;
                yield break;
            }

            yield return new WaitForFixedUpdate();
        }

        pendingWaterExitCoroutine = null;
        if (activeWaterColliders.Count > 0)
        {
            yield break;
        }

        isInWater = false;

        if (currentState == PlayerState.Wading)
        {
            if (Mathf.Abs(playableChar.velocity.x) > VelocityThreshold)
            {
                TransitToWalkingState(playableChar.velocity.x);
            }
            else
            {
                TransitToWaitingState();
            }
            yield break;
        }

        RestoreDefaultHitboxShape();
        apearance.SetWadingVisuals(false);
    }
    private IEnumerator ApplyHighJumpApexDownwardPush()
    {
        yield return new WaitForFixedUpdate();

        while (!isGrounded &&
               (currentState == PlayerState.Airborne || currentState == PlayerState.Flying) &&
               playableChar.velocity.y > HighJumpApexVelocityThreshold)
        {
            yield return new WaitForFixedUpdate();
        }

        if (isGrounded || (currentState != PlayerState.Airborne && currentState != PlayerState.Flying))
        {
            yield break;
        }

        playableChar.AddForce(Vector2.down * HighJumpApexDownwardPush, ForceMode2D.Impulse);
    }

    IEnumerator ScalePlayerSmoothly(Vector3 startScale, Vector3 endScale, float duration, bool applyDownwardPush = true)
    {
        float startTime = Time.time;
        float endTime = startTime + duration;
        while (Time.time < endTime)
        {
            float progress = Mathf.InverseLerp(startTime, endTime, Time.time);
            transform.localScale = Vector3.Lerp(startScale, endScale, progress);
            yield return null;
        }
        transform.localScale = endScale;
        if (applyDownwardPush)
        {
            playableChar.AddForce(new Vector2(0, -DropForce));
        }
    }

    IEnumerator EnableInputAfterDelay(float delay)
    {
        takeInput = false;
        yield return new WaitForSeconds(delay);
        takeInput = true;
    }

    //     rrrrrr      rrrrrr      rrrrr      rrrrr     rr    rr     rrrrrr    rrrrrr 
    //     rr   rr     rr         rr         rr   rr    rr    rr     rr        rr   rr
    //     rrrrrr      rrrrr      rr         rr   rr    rr    rr     rrrrr     rrrrrr
    //     rr  rr      rr         rr         rr   rr     rr  rr      rr        rr  rr 
    //     rr   rr     rrrrrr      rrrrr      rrrrr       rrrr       rrrrrr    rr   rr

    IEnumerator CheckRecoveryState()
    {
        float loopStartTime = Time.time;

        while (Time.time - loopStartTime < RecoveryMaxLoopTime)
        {
            yield return new WaitForFixedUpdate();

            playableChar.velocity *= (1 - StopMotionReductionPercentage);

            float velocityMagnitude = playableChar.velocity.magnitude;
            if (velocityMagnitude < StandstillThreshold)
            {
                // Player has stopped moving within the threshold
                // Apply additional actions if needed (e.g., light injuries if recovered in time)
                // For now, we'll just wait for the recovery time
                spriteRenderer.color = runningColor;
                yield return new WaitForSeconds(RecoveryTime);

                // After recovery, transition to waiting state and enable input
                TransitToWaitingState();
                StartCoroutine(EnableInputAfterDelay(0.85f));
                yield break; // Exit the coroutine
            }
        }
        // If maximum loop time is reached without player stopping, stop player's movement forcibly
        spriteRenderer.color = crawlingColor;
        playableChar.AddForce(new Vector2(0, -DropForce));
        playableChar.velocity = Vector2.zero;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
        injuriesParticles.Play();
        bloodParticles.Play();
        // Apply more severe injuries or penalties if player didn't stop in time
        // For now, we'll just wait for the recovery time
        yield return new WaitForSeconds(RecoveryTime);
        injuriesParticles.Stop();
        bloodParticles.Stop();
        // After recovery, transition to waiting state and enable input
        TransitToWaitingState();
        StartCoroutine(EnableInputAfterDelay(0.85f));
        // Consider adding more severe penalties or injuries here if player didn't stop in time
        // (e.g., setting a flag to indicate more severe injuries or adjusting game parameters)
    }

    //        TTTTTTTT     TTTTTT      TTTTTT      TTTTTTTT
    //           TT        TT         TT              TT
    //           TT        TTTTT      TTTTTT          TT
    //           TT        TT              TT         TT
    //           TT        TTTTTT     TTTTTT          TT

    private bool Test = true;
    public GameObject visualGroundFeedback;
    public Color waitingColor;
    public Color walkingColor;
    public Color runningColor;
    public Color airborneColor;
    public Color duckingColor;
    public Color crawlingColor;
    public Color climbingColor;
    public Color grabbingColor;
    public Color recoverColor;
    public Color flyingColor;
    public Color wadingColor;
    private void ShowGroundedFeedback()
    {
        visualGroundFeedback.SetActive(isGrounded);
    }
    private void UpdatePlayerSpriteColor()
    {
        switch (currentState)
        {
            case PlayerState.Waiting:
                spriteRenderer.color = waitingColor;
                break;
            case PlayerState.Walking:
                spriteRenderer.color = walkingColor;
                break;
            case PlayerState.Running:
                spriteRenderer.color = runningColor;
                break;
            case PlayerState.Wading:
                spriteRenderer.color = wadingColor;
                break;
            case PlayerState.Pitfall:
                spriteRenderer.color = airborneColor;
                break;
            case PlayerState.Airborne:
                spriteRenderer.color = airborneColor;
                break;
            case PlayerState.Ducking:
                spriteRenderer.color = duckingColor;
                break;
            case PlayerState.Crawling:
                spriteRenderer.color = crawlingColor;
                break;
            case PlayerState.Climbing:
                spriteRenderer.color = climbingColor;
                break;
            case PlayerState.Grabbing:
                spriteRenderer.color = grabbingColor;
                break;
            case PlayerState.Flying:
                spriteRenderer.color = flyingColor;
                break;
        }
    }

    private void ToggleHitboxVisibility()
    {
        isHitboxVisible = !isHitboxVisible;
        UpdateHitboxVisibility();
    }

    private void UpdateHitboxVisibility()
    {
        // Keep collider active always; F3 toggles only visuals.
        // Do not disable physics collision. Collider state is independent of visibility.

        if (hitboxCapsule != null)
        {
            hitboxCapsule.SetActive(isHitboxVisible);
        }
        else
        {
            // Only toggle the SpriteRenderer on this GameObject; do not affect children.
            if (spriteRenderer != null)
                spriteRenderer.enabled = isHitboxVisible;
        }
    }

    public void ResetPlayerPosition()
    {
        if (Test) TransitToWaitingState();
    }

    private IEnumerator ResetDropSoundCooldown(float cooldownTime)
    {
        yield return new WaitForSeconds(cooldownTime);
        isDropSoundPlaying = false;
    }

    private IEnumerator StopDustParticlesAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        dustParticles.Stop();
        dustParticles.gameObject.SetActive(false);
    }
}
