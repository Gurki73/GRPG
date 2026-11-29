using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FaceDirection { right, front, back }

public enum AnimationStyle { Waiting_endless, Walking_endless, Running_endless, Climbing_endless, Crawling_endless, flying_endless }

public enum Pose { Standing, Walking, Running, Ducking, Crawling, Hurting, Climbing, Jumping, Highjumping, Longjumping, Landing, Grabing }
public class Person_Apearance : MonoBehaviour
{
    private float lerpSpeed = 2.5f;
    private const float TrouserHideDelay = 0.1f;

    private AnimationData currentAnimation;
    private AnimationConfig currentAnimationConfig;
    private Coroutine wadingVisualsCoroutine;
    public AnimationConfig waitingAnimationConfig;
    public CharacterAnimationConfig walkingAnimationConfig;
    public CharacterAnimationConfig runningAnimationConfig;
    public CharacterAnimationConfig crawlingAnimationConfig;
    public CharacterAnimationConfig climbingAnimationConfig;
    public CharacterAnimationConfig flyingAnimationConfig;
    private IPlayerController playerController;

    [System.Serializable]
    public struct PoseData
    {
        public Vector3 headPosition;
        public Vector3 headEulerAngles;
        public Vector3 shirtPosition;
        public Vector3 shirtEulerAngles;
        public Vector3 trouserPosition;
        public Vector3 trouserEulerAngles;
        public Vector3 leftArmPosition;
        public Vector3 leftHandEulerAngles;
        public Vector2Int FlipLeftHand;
        public Vector3 rightArmPosition;
        public Vector3 rightHandEulerAngles;
        public Vector2Int FlipRightHand;
        public Vector3 leftLegPosition;
        public Vector3 leftFootEulerAngles;
        public Vector2Int FlipLeftFoot;
        public Vector3 rightLegPosition;
        public Vector3 rightFootEulerAngles;
        public Vector2Int FlipRightFoot;
    }
    public PoseData standingPose;
    public PoseData walkingPose;
    public PoseData runningPose;
    public PoseData duckingPose;
    public PoseData crawlingPose;
    public PoseData hurtingPose;
    public PoseData climbingPose;
    public PoseData jumpingPose;
    public PoseData highjumpingPose;
    public PoseData longjumpingPose;
    public PoseData landingPose;
    public PoseData grabingPose;

    [Header("Depth Sorting")]
    [SerializeField] private PartDepth[] depthParts;
    [SerializeField] private bool useGridDepthSorting = true;

    [System.Serializable]
    public struct PartDepth
    {
        public SpriteRenderer renderer;
        public int subOrder;
    }

    private int currentDepthBase;
    private bool depthDirty = true;

    private int[] originalOrders;
    private bool originalCaptured;

    private PlayerExplorer subscribedExplorer;

    [Tooltip("Sanity check: warn if any child SpriteRenderer isn't listed in depthParts.")]
    [SerializeField] private bool validateDepthPartsOnStart = true;

    public void SetDepthBase(int baseOrder)
    {
        if (currentDepthBase == baseOrder) return;
        currentDepthBase = baseOrder;
        depthDirty = true;
    }

    private void ApplyDepthSorting()
    {
        if (!useGridDepthSorting) return;   // <-- leave prefab sortingOrder alone
        if (!depthDirty) return;
        depthDirty = false;

        foreach (var part in depthParts)
        {
            if (part.renderer == null) continue;
            part.renderer.sortingLayerName = "Player";
            part.renderer.sortingOrder = currentDepthBase + part.subOrder;
        }
    }

    private PoseData currentPose;

    public GameObject gO_Torso_Shirt;
    public GameObject gO_Torso_Male;
    public GameObject gO_Torso_Female;
    public GameObject gO_Hips;
    public GameObject gO_Hips_Male;
    public GameObject gO_Hips_Female;

    public GameObject gO_ArmLeft;
    public GameObject gO_ArmRight;
    public GameObject gO_Trousers;
    public GameObject gO_HandLeft;
    public GameObject gO_HandRight;
    public GameObject gO_Head;
    public GameObject gO_Face;
    public GameObject gO_LegLeft;
    public GameObject gO_LegRight;
    public GameObject gO_FeetLeft;
    public GameObject gO_FeetRight;
    public GameObject gO_ShoeLeft;
    public GameObject gO_ShoeRight;
    public GameObject gO_Eyes;
    public GameObject gO_EyeLeft;
    public GameObject gO_EyeRight;
    public GameObject gO_EyeLeftClosed;
    public GameObject gO_EyeRightClosed;
    public GameObject gO_Nose;
    public GameObject gO_Mouth;
    public GameObject gO_EarLeft;
    public GameObject gO_EarRight;
    public GameObject gO_Wig;
    public GameObject gO_Hairline;

    public Sprite spriteMaleTorso;
    public Sprite spriteFemaleTorso;
    public Sprite spriteMaleHip;
    public Sprite spriteFemaleHip;
    public Sprite spriteMaleHipPanties;
    public Sprite spriteFemaleHipPanties;
    public Sprite spriteFoot;
    public Sprite spriteHand;

    [Header("Climbing Visuals")]
    public bool showBackOfHeadWhenClimbingUp = true;
    public bool showFaceWhenClimbingDown = true;

    // Add this enum for climbing direction
    public enum ClimbingDirection { None, Up, Down }
    private ClimbingDirection currentClimbingDirection = ClimbingDirection.None;

    private SpriteRenderer shirt;
    private SpriteRenderer torso;
    private SpriteRenderer torsoFemale;
    private SpriteRenderer torsoMale;
    private SpriteRenderer hips;
    private SpriteRenderer hipsFemale;
    private SpriteRenderer hipsMale;
    private SpriteRenderer handLeft;
    private SpriteRenderer handRight;
    private SpriteRenderer feetLeft;
    private SpriteRenderer feetRight;
    private SpriteRenderer shoeLeft;
    private SpriteRenderer shoeRight;
    private SpriteRenderer face;
    private SpriteRenderer eyeLeft;
    private SpriteRenderer eyeRight;
    private SpriteRenderer nose;
    private SpriteRenderer mouth;
    private SpriteRenderer earLeft;
    private SpriteRenderer earRight;
    private SpriteRenderer renderer_wig;
    private SpriteRenderer hairline;
    private SpriteRenderer trousers;

    [SerializeField]
    private Person[] serializedPartyMembers;

    public Person[] apearance
    {
        get
        {
            return WorldStateManager.Instance != null && WorldStateManager.Instance.partyMembers != null
                ? WorldStateManager.Instance.partyMembers
                : serializedPartyMembers;
        }
        set
        {
            if (WorldStateManager.Instance != null)
                WorldStateManager.Instance.partyMembers = value;
            serializedPartyMembers = value;
        }
    }

    private void CaptureOriginalOrders()
    {
        if (originalCaptured) return;
        originalCaptured = true;

        if (depthParts == null) { originalOrders = System.Array.Empty<int>(); return; }

        originalOrders = new int[depthParts.Length];
        for (int i = 0; i < depthParts.Length; i++)
            originalOrders[i] = depthParts[i].renderer != null ? depthParts[i].renderer.sortingOrder : 0;
    }

    public int CurrentPerson
    {
        get
        {
            return WorldStateManager.Instance != null ? WorldStateManager.Instance.getActiveCharacter() : 0;
        }
        set
        {
            if (WorldStateManager.Instance != null)
                WorldStateManager.Instance.SetActiveCharacter(value);
        }
    }

    private PlayerController.PlayerState currentAnaimationStyle = PlayerController.PlayerState.Flying;
    private PlayerController.PlayerState oldAnimationStyle = PlayerController.PlayerState.Waiting;

    public void Awake()
    {
        if (WorldStateManager.Instance != null && serializedPartyMembers != null)
            WorldStateManager.Instance.partyMembers = serializedPartyMembers;

        CaptureOriginalOrders();
        depthDirty = true;
    }



    void Start()
    {
        InitiateRenderers();
        show();
        colorSkin();
        SetPose(Pose.Grabing);
        StartCoroutine(Blink());

        // Controller (gameplay)
        playerController = GetComponentInParent<IPlayerController>();
        if (playerController == null)
            playerController = GetComponentInParent<PlayerExplorerAdapter>();

        if (playerController == null)
        {
            Debug.LogError(
                $"[Person_Apearance] No IPlayerController found in parents of '{name}'. " +
                "Animation will not run. This is a scene-setup error.", this);
        }

        if (useGridDepthSorting)
        {
            subscribedExplorer = GetComponentInParent<PlayerExplorer>();
            if (subscribedExplorer != null)
            {
                subscribedExplorer.OnDepthSortChanged += SetDepthBase;
                SetDepthBase(subscribedExplorer.GetDepthSortOrder());
            }
            else
            {
                Debug.LogError(
                    $"[Person_Apearance] useGridDepthSorting is on but no PlayerExplorer found " +
                    $"in parents of '{name}'. Wrong scene, or the flag should be off.", this);
            }
            if (validateDepthPartsOnStart) ValidateDepthParts();
            ApplyDepthSorting();
        }
    }

    void OnDestroy()
    {
        if (subscribedExplorer != null)
            subscribedExplorer.OnDepthSortChanged -= SetDepthBase;
    }

    /// <summary>
    /// Stop grid-based depth sorting and restore each part's prefab-authored
    /// sortingOrder. Use this when an appearance moves from a grid context (city)
    /// into a prefab-sorted context (platforming, combat) at runtime.
    /// </summary>
    public void ResetOrderInLayer()
    {
        useGridDepthSorting = false;
        depthDirty = false;

        // Unsubscribe if we were in grid mode.
        if (subscribedExplorer != null)
        {
            subscribedExplorer.OnDepthSortChanged -= SetDepthBase;
            subscribedExplorer = null;
        }

        if (!originalCaptured) CaptureOriginalOrders();
        if (originalOrders == null || depthParts == null) return;

        int n = Mathf.Min(originalOrders.Length, depthParts.Length);
        for (int i = 0; i < n; i++)
        {
            var sr = depthParts[i].renderer;
            if (sr == null) continue;
            sr.sortingOrder = originalOrders[i];
            // Note: we deliberately do NOT touch sortingLayerName here, because the
            // prefab may have used a different layer (e.g. "Default" or "Characters").
            // If you also want to restore layers, snapshot sortingLayerName as well.
        }
    }

    public void EnableGridDepthSorting(int baseOrder)
    {
        useGridDepthSorting = true;
        SetDepthBase(baseOrder);
        ApplyDepthSorting();
    }

    private void ValidateDepthParts()
    {
        var listed = new HashSet<SpriteRenderer>();
        int maxSub = -1;

        foreach (var p in depthParts)
        {
            if (p.renderer == null) continue;
            listed.Add(p.renderer);
            if (p.subOrder > maxSub) maxSub = p.subOrder;
        }

        var all = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
        foreach (var sr in all)
        {
            if (!listed.Contains(sr))
                Debug.LogWarning(
                    $"[Person_Apearance] '{sr.name}' is not in depthParts — " +
                    $"it will render with stale sortingOrder {sr.sortingOrder}.",
                    sr);
        }

        const int MaxAllowedSubOrder = 65;
        if (useGridDepthSorting && maxSub > MaxAllowedSubOrder)
            Debug.LogError(
                $"[Person_Apearance] max subOrder {maxSub} > {MaxAllowedSubOrder} — " +
                "the top of the player's sprite stack will overlap the next row's building slot. " +
                "Renumber subOrders into 0..49 (or raise orderPerRow on PlayerExplorer).",
                this);
    }

    private void InitiateRenderers()
    {
        if (shirt == null) shirt = gO_Torso_Shirt.GetComponent<SpriteRenderer>();
        if (torsoFemale == null) torsoFemale = gO_Torso_Female.GetComponent<SpriteRenderer>();
        if (torsoMale == null) torsoMale = gO_Torso_Male.GetComponent<SpriteRenderer>();
        if (hips == null) hips = gO_Hips.GetComponent<SpriteRenderer>();
        if (hipsFemale == null) hipsFemale = gO_Hips_Female.GetComponent<SpriteRenderer>();
        if (hipsMale == null) hipsMale = gO_Hips_Male.GetComponent<SpriteRenderer>();
        if (trousers == null) trousers = gO_Trousers.GetComponent<SpriteRenderer>();
        if (handLeft == null) handLeft = gO_HandLeft.GetComponent<SpriteRenderer>();
        if (handRight == null) handRight = gO_HandRight.GetComponent<SpriteRenderer>();
        if (feetLeft == null) feetLeft = gO_FeetLeft.GetComponent<SpriteRenderer>();
        if (feetRight == null) feetRight = gO_FeetRight.GetComponent<SpriteRenderer>();
        if (shoeLeft == null) shoeLeft = gO_ShoeLeft.GetComponent<SpriteRenderer>();
        if (shoeRight == null) shoeRight = gO_ShoeRight.GetComponent<SpriteRenderer>();
        if (face == null) face = gO_Face.GetComponent<SpriteRenderer>();
        if (eyeLeft == null) eyeLeft = gO_EyeLeft.GetComponent<SpriteRenderer>();
        if (eyeRight == null) eyeRight = gO_EyeRight.GetComponent<SpriteRenderer>();
        if (nose == null) nose = gO_Nose.GetComponent<SpriteRenderer>();
        if (mouth == null) mouth = gO_Mouth.GetComponent<SpriteRenderer>();
        if (earLeft == null) earLeft = gO_EarLeft.GetComponent<SpriteRenderer>();
        if (earRight == null) earRight = gO_EarRight.GetComponent<SpriteRenderer>();
        if (renderer_wig == null) renderer_wig = gO_Wig.GetComponent<SpriteRenderer>();
        if (hairline == null) hairline = gO_Hairline.GetComponent<SpriteRenderer>();
    }


    private void Update()
    {
        if (playerController != null)
            updateAnimation();

        // Depth sorting runs regardless of controller presence.
        if (playerController is PlayerExplorer pe)
            SetDepthBase(pe.GetDepthSortOrder());

        ApplyDepthSorting();
    }

    private void updateAnimation()
    {
        float lerpFactor = lerpSpeed * Time.deltaTime;

        PlayerController.PlayerState currentState = playerController.GetPlayerState();

        if (currentState != oldAnimationStyle)
        {
            oldAnimationStyle = currentState;
            currentAnimation = SetCurrentAnimation(currentState);
        }
        if (currentAnimation == null)
        {
            currentAnimation = new AnimationData(waitingAnimationConfig);
            if (currentAnimation == null) return;   // fallback config missing; skip animation this frame
        }

        gO_Head.transform.localPosition = Vector3.Lerp(gO_Head.transform.localPosition, currentPose.headPosition, lerpFactor);
        gO_Head.transform.localRotation = Quaternion.Lerp(gO_Head.transform.localRotation, Quaternion.Euler(currentPose.headEulerAngles), lerpFactor);
        gO_Torso_Shirt.transform.localPosition = Vector3.Lerp(gO_Torso_Shirt.transform.localPosition, currentPose.shirtPosition, lerpFactor);
        gO_Torso_Shirt.transform.localRotation = Quaternion.Lerp(gO_Torso_Shirt.transform.localRotation, Quaternion.Euler(currentPose.shirtEulerAngles), lerpFactor);
        gO_Trousers.transform.localPosition = Vector3.Lerp(gO_Trousers.transform.localPosition, currentPose.trouserPosition, lerpFactor);
        gO_Trousers.transform.localRotation = Quaternion.Lerp(gO_Trousers.transform.localRotation, Quaternion.Euler(currentPose.trouserEulerAngles), lerpFactor);

        gO_ArmLeft.transform.localPosition = Vector3.Lerp(gO_ArmLeft.transform.localPosition, currentPose.leftArmPosition, lerpFactor);
        gO_ArmRight.transform.localPosition = Vector3.Lerp(gO_ArmRight.transform.localPosition, currentPose.rightArmPosition, lerpFactor);
        gO_LegLeft.transform.localPosition = Vector3.Lerp(gO_LegLeft.transform.localPosition, currentPose.leftLegPosition, lerpFactor);
        gO_LegRight.transform.localPosition = Vector3.Lerp(gO_LegRight.transform.localPosition, currentPose.rightLegPosition, lerpFactor);

        gO_HandLeft.transform.localRotation = Quaternion.Lerp(gO_HandLeft.transform.localRotation, Quaternion.Euler(currentPose.leftHandEulerAngles), lerpFactor);
        gO_HandRight.transform.localRotation = Quaternion.Lerp(gO_HandRight.transform.localRotation, Quaternion.Euler(currentPose.rightHandEulerAngles), lerpFactor);
        gO_FeetLeft.transform.localRotation = Quaternion.Lerp(gO_FeetLeft.transform.localRotation, Quaternion.Euler(currentPose.leftFootEulerAngles), lerpFactor);
        gO_FeetRight.transform.localRotation = Quaternion.Lerp(gO_FeetRight.transform.localRotation, Quaternion.Euler(currentPose.rightFootEulerAngles), lerpFactor);

        float handPingPong = Mathf.PingPong(Time.time * currentAnimation.GetHandSpeed(), 1f);
        float footPingPong = Mathf.PingPong(Time.time * currentAnimation.GetFootSpeed(), 1f);

        UpdateLimb(gO_ArmLeft, gO_ArmRight, currentAnimation.GetLeftHand(), currentAnimation.GetRightHand(), handPingPong, lerpFactor);
        UpdateLimb(gO_LegLeft, gO_LegRight, currentAnimation.GetLeftFoot(), currentAnimation.GetRightFoot(), footPingPong, lerpFactor);

        UpdateLimbRotation(gO_FeetLeft, gO_FeetRight, currentAnimation.GetLeftFoot(), currentAnimation.GetRightFoot(), footPingPong, lerpFactor);
        UpdateLimbRotation(gO_HandLeft, gO_HandRight, currentAnimation.GetLeftHand(), currentAnimation.GetRightHand(), handPingPong, lerpFactor);

    }

    private void UpdateLimb(GameObject leftLimb, GameObject rightLimb, AnimationData.LimbData leftData, AnimationData.LimbData rightData, float pingPongFactor, float lerpFactor)
    {
        Vector3 leftTargetPosition = Vector3.Lerp(leftData.GetForwardPosition(), leftData.GetBackwardPosition(), pingPongFactor);
        Vector3 rightTargetPosition = Vector3.Lerp(rightData.GetForwardPosition(), rightData.GetBackwardPosition(), pingPongFactor);

        Vector3 leftOffset = leftTargetPosition - leftLimb.transform.localPosition;
        Vector3 rightOffset = rightTargetPosition - rightLimb.transform.localPosition;

        leftLimb.transform.localPosition += leftOffset * lerpFactor;
        rightLimb.transform.localPosition += rightOffset * lerpFactor;
    }

    private void UpdateLimbRotation(GameObject leftLimb, GameObject rightLimb, AnimationData.LimbData leftData, AnimationData.LimbData rightData, float pingPongFactor, float lerpFactor)
    {
        Quaternion leftTargetRotation = Quaternion.Lerp(leftData.GetMinRotation(), leftData.GetMaxRotation(), pingPongFactor);
        Quaternion rightTargetRotation = Quaternion.Lerp(rightData.GetMinRotation(), rightData.GetMaxRotation(), pingPongFactor);

        Quaternion leftRelativeRotation = Quaternion.Inverse(leftLimb.transform.localRotation) * leftTargetRotation;
        Quaternion rightRelativeRotation = Quaternion.Inverse(rightLimb.transform.localRotation) * rightTargetRotation;

        leftLimb.transform.localRotation = Quaternion.Slerp(leftLimb.transform.localRotation, leftLimb.transform.localRotation * leftRelativeRotation, lerpFactor);
        rightLimb.transform.localRotation = Quaternion.Slerp(rightLimb.transform.localRotation, rightLimb.transform.localRotation * rightRelativeRotation, lerpFactor);
    }



    public AnimationData SetCurrentAnimation(PlayerController.PlayerState playerState)
    {
        switch (playerState)
        {
            case PlayerController.PlayerState.Waiting:
                return new AnimationData(waitingAnimationConfig);
            case PlayerController.PlayerState.Walking:
                return new AnimationData(walkingAnimationConfig);
            case PlayerController.PlayerState.Wading:
                return new AnimationData(walkingAnimationConfig);
            case PlayerController.PlayerState.Running:
                return new AnimationData(runningAnimationConfig);
            case PlayerController.PlayerState.Climbing:
                return new AnimationData(climbingAnimationConfig);
            case PlayerController.PlayerState.Crawling:
                return new AnimationData(crawlingAnimationConfig);
            case PlayerController.PlayerState.Flying:
                return new AnimationData(flyingAnimationConfig);
            case PlayerController.PlayerState.Airborne:
                return new AnimationData(flyingAnimationConfig);
            case PlayerController.PlayerState.Ducking:
                return new AnimationData(waitingAnimationConfig);
            case PlayerController.PlayerState.Recovering:
                return new AnimationData(waitingAnimationConfig);
            default:
                Debug.LogError("No Matching Animation Style found: " + playerState);
                return new AnimationData(waitingAnimationConfig);
        }
    }
    private void MirrorLimbs(PoseData pose)
    {
        Vector2 LH = new Vector2(pose.FlipLeftHand.x, pose.FlipLeftHand.y);
        Vector2 RH = new Vector2(pose.FlipRightHand.x, pose.FlipRightHand.y);
        Vector2 LF = new Vector2(pose.FlipLeftFoot.x, pose.FlipLeftFoot.y);
        Vector2 RF = new Vector2(pose.FlipRightFoot.x, pose.FlipRightFoot.y);

        gO_HandLeft.transform.localScale = new Vector3(gO_HandLeft.transform.localScale.x * LH.x, gO_HandLeft.transform.localScale.y * LH.y, 1.0f);
        gO_HandRight.transform.localScale = new Vector3(gO_HandRight.transform.localScale.x * RH.x, gO_HandRight.transform.localScale.y * RH.y, 1.0f);
        gO_FeetLeft.transform.localScale = new Vector3(gO_FeetLeft.transform.localScale.x * LF.x, gO_FeetLeft.transform.localScale.y * LF.y, 1.0f);
        gO_FeetRight.transform.localScale = new Vector3(gO_FeetRight.transform.localScale.x * RF.x, gO_FeetRight.transform.localScale.y * RF.y, 1.0f);
    }
    public void SetPose(Pose newPose)
    {
        switch (newPose)
        {
            case Pose.Standing:
                MirrorLimbs(standingPose);
                currentPose = standingPose;
                break;
            case Pose.Walking:
                MirrorLimbs(walkingPose);
                currentPose = walkingPose;
                break;
            case Pose.Running:
                MirrorLimbs(runningPose);
                currentPose = runningPose;
                break;
            case Pose.Ducking:
                MirrorLimbs(duckingPose);
                currentPose = duckingPose;
                break;
            case Pose.Crawling:
                MirrorLimbs(crawlingPose);
                currentPose = crawlingPose;
                break;
            case Pose.Hurting:
                MirrorLimbs(hurtingPose);
                currentPose = hurtingPose;
                break;
            case Pose.Climbing:
                MirrorLimbs(climbingPose);
                currentPose = climbingPose;
                break;
            case Pose.Jumping:
                MirrorLimbs(jumpingPose);
                currentPose = jumpingPose;
                break;
            case Pose.Highjumping:
                MirrorLimbs(highjumpingPose);
                currentPose = highjumpingPose;
                break;
            case Pose.Longjumping:
                MirrorLimbs(longjumpingPose);
                currentPose = longjumpingPose;
                break;
            case Pose.Landing:
                MirrorLimbs(landingPose);
                currentPose = landingPose;
                break;
            case Pose.Grabing:
                MirrorLimbs(grabingPose);
                currentPose = grabingPose;
                break;
            default:
                Debug.LogError("Invalid pose!");
                break;
        }
    }

    public void showAll()
    {
        Person currentPersonData = getPerson();
        if (currentPersonData == null)
            return;

        gO_Torso_Shirt.transform.parent.gameObject.SetActive(true);
        gO_Torso_Shirt.SetActive(true);
        gO_Torso_Male.SetActive(currentPersonData.isGenderMale);
        gO_Torso_Female.SetActive(!currentPersonData.isGenderMale);
        gO_Hips.transform.parent.gameObject.SetActive(true);
        gO_Hips_Male.SetActive(currentPersonData.isGenderMale);
        gO_Hips_Female.SetActive(!currentPersonData.isGenderMale);
        gO_Hips.SetActive(true);
        gO_ArmLeft.SetActive(true);
        gO_ArmRight.SetActive(true);
        gO_Trousers.SetActive(true);
        gO_HandLeft.SetActive(true);
        gO_HandRight.SetActive(true);
        gO_Head.SetActive(true);
        gO_Face.transform.parent.gameObject.SetActive(true);
        gO_Face.SetActive(true);
        gO_LegLeft.SetActive(true);
        gO_LegRight.SetActive(true);
        gO_FeetLeft.SetActive(true);
        gO_FeetRight.SetActive(true);
        gO_ShoeLeft.SetActive(true);
        gO_ShoeRight.SetActive(true);
        gO_Eyes.SetActive(true);
        gO_EyeLeft.transform.parent.gameObject.SetActive(true);
        gO_EyeLeft.SetActive(true);
        gO_EyeRight.transform.parent.gameObject.SetActive(true);
        gO_EyeRight.SetActive(true);
        gO_EyeLeftClosed.SetActive(true);
        gO_EyeRightClosed.SetActive(true);
        gO_Nose.transform.parent.gameObject.SetActive(true);
        gO_Nose.SetActive(true);
        gO_Mouth.transform.parent.gameObject.SetActive(true);
        gO_Mouth.SetActive(true);
        gO_EarLeft.transform.parent.gameObject.SetActive(true);
        gO_EarLeft.SetActive(true);
        gO_EarRight.transform.parent.gameObject.SetActive(true);
        gO_EarRight.SetActive(true);
        gO_Wig.transform.parent.gameObject.SetActive(true);
        gO_Wig.SetActive(true);
        gO_Hairline.SetActive(true);
        show();
    }
    public void setPerson(int i)
    {
        CurrentPerson = i;
        show();
    }

    public Person getPerson()
    {
        if (apearance == null || apearance.Length == 0)
            return null;

        int index = Mathf.Clamp(CurrentPerson, 0, apearance.Length - 1);
        return apearance[index];
    }

    private void show()
    {
        Person currentPersonData = getPerson();
        if (currentPersonData == null)
            return;

        InitiateRenderers();
        // Hair
        renderer_wig.sprite = currentPersonData.wig;
        renderer_wig.color = currentPersonData.hairColor;
        hairline.color = currentPersonData.hairColor;

        // Face
        earLeft.sprite = currentPersonData.ears;
        earRight.sprite = currentPersonData.ears;
        eyeLeft.sprite = currentPersonData.eyes;
        eyeRight.sprite = currentPersonData.eyes;
        nose.sprite = currentPersonData.nose;
        mouth.sprite = currentPersonData.mouth;

        // Feet
        gO_FeetLeft.SetActive(currentPersonData.isBareFoot);
        gO_FeetRight.SetActive(currentPersonData.isBareFoot);
        gO_ShoeLeft.SetActive(!currentPersonData.isBareFoot);
        gO_ShoeRight.SetActive(!currentPersonData.isBareFoot);
        shoeLeft.sprite = currentPersonData.item_schoes.applied;
        shoeRight.sprite = currentPersonData.item_schoes.applied;

        // Clothes
        hips.sprite = currentPersonData.item_trousers.applied;
        hips.color = currentPersonData.item_trousers.GetColor();
        shirt.sprite = currentPersonData.item_shirt.applied;
        shirt.color = currentPersonData.item_shirt.GetColor();

        // Gender specific
        gO_Hips_Female.SetActive(currentPersonData.isNude && !currentPersonData.isGenderMale);
        gO_Hips_Male.SetActive(currentPersonData.isNude && currentPersonData.isGenderMale);
        gO_Hips.SetActive(!currentPersonData.isNude);

        gO_Torso_Female.SetActive(currentPersonData.isNude && !currentPersonData.isGenderMale);
        gO_Torso_Male.SetActive(currentPersonData.isNude && currentPersonData.isGenderMale);
        gO_Torso_Shirt.SetActive(!currentPersonData.isNude);
    }
    public void SetFaceDirection(FaceDirection face)
    {
        gO_EarLeft.SetActive(face != FaceDirection.back);
        gO_EarRight.SetActive(face != FaceDirection.back);
        gO_Eyes.SetActive(face != FaceDirection.back);
        gO_Mouth.SetActive(face != FaceDirection.back);
        gO_Nose.SetActive(face != FaceDirection.back);
        gO_Hairline.SetActive(face == FaceDirection.back);

        gO_FeetRight.transform.localScale = (face != FaceDirection.right) ? new Vector3(-1f, 1f, 1f) : Vector3.one;
        gO_HandLeft.transform.localScale = (face == FaceDirection.right) ? new Vector3(0.45f, 0.35f, 1f) : new Vector3(0.45f, -0.35f, 1f);
        gO_EyeLeft.transform.localPosition = (face != FaceDirection.right) ? new Vector3(-3.5f, -0.25f, 1f) : new Vector3(-3.65f, -0.275f, 1f);
        gO_EyeLeftClosed.transform.localPosition = (face != FaceDirection.right) ? new Vector3(-3.5f, -0.25f, 1f) : new Vector3(-3.65f, -0.275f, 1f);
    }

    public void SetWadingVisuals(bool isWading)
    {
        if (wadingVisualsCoroutine != null)
        {
            StopCoroutine(wadingVisualsCoroutine);
        }

        wadingVisualsCoroutine = StartCoroutine(ApplyWadingVisuals(isWading));
    }

    private IEnumerator ApplyWadingVisuals(bool isWading)
    {
        Person currentPersonData = getPerson();
        if (currentPersonData == null)
            yield break;

        bool showBareFeet = currentPersonData.isBareFoot && !isWading;
        bool showShoes = !currentPersonData.isBareFoot && !isWading;

        gO_FeetLeft.SetActive(showBareFeet);
        gO_FeetRight.SetActive(showBareFeet);
        gO_ShoeLeft.SetActive(showShoes);
        gO_ShoeRight.SetActive(showShoes);

        if (isWading)
        {
            yield return new WaitForSeconds(TrouserHideDelay);
            gO_Trousers.SetActive(false);
            wadingVisualsCoroutine = null;
            yield break;
        }

        gO_Trousers.SetActive(true);
        wadingVisualsCoroutine = null;
    }

    private void colorSkin()
    {
        Person currentPersonData = getPerson();
        if (currentPersonData == null)
            return;

        feetRight.color = currentPersonData.skinColor;
        feetLeft.color = currentPersonData.skinColor;
        hipsFemale.color = currentPersonData.skinColor;
        hipsMale.color = currentPersonData.skinColor;
        handLeft.color = currentPersonData.skinColor;
        handRight.color = currentPersonData.skinColor;
        earLeft.color = currentPersonData.skinColor;
        earRight.color = currentPersonData.skinColor;
        torsoFemale.color = currentPersonData.skinColor;
        torsoMale.color = currentPersonData.skinColor;
        face.color = currentPersonData.skinColor;
    }

    IEnumerator Blink()
    {
        while (gameObject.activeSelf)
        {
            gO_EyeLeftClosed.SetActive(true);
            gO_EyeRightClosed.SetActive(true);
            gO_EyeLeft.SetActive(false);
            gO_EyeRight.SetActive(false);

            yield return new WaitForSeconds(0.2f);

            gO_EyeLeftClosed.SetActive(false);
            gO_EyeRightClosed.SetActive(false);
            gO_EyeLeft.SetActive(true);
            gO_EyeRight.SetActive(true);

            float randomTime = UnityEngine.Random.Range(1f, 10f);
            yield return new WaitForSeconds(randomTime);
        }
    }
}

[System.Serializable]
public class LimbConfig
{
    public float minRotationZ;
    public float maxRotationZ;
    public Vector2 minPositionLimits;
    public Vector2 maxPositionLimits;
}

[System.Serializable]
public class AnimationConfig
{
    public bool areHandsSynchronous;
    public bool areFeetSynchronous;
    public float handSpeed;
    public float footSpeed;
    public LimbConfig HandConfig;
    public LimbConfig FootConfig;
}

[System.Serializable]
public class AnimationData
{
    [SerializeField] private bool areHandsSynchronous;
    [SerializeField] private bool areFeetSynchronous;
    [SerializeField] private float handSpeed;
    [SerializeField] private float footSpeed;

    [SerializeField] private LimbData leftHand;
    [SerializeField] private LimbData rightHand;
    [SerializeField] private LimbData leftFoot;
    [SerializeField] private LimbData rightFoot;

    // Existing constructor (takes AnimationConfig)
    public AnimationData(AnimationConfig config)
    {
        areHandsSynchronous = config.areHandsSynchronous;
        areFeetSynchronous = config.areFeetSynchronous;
        handSpeed = config.handSpeed;
        footSpeed = config.footSpeed;

        leftHand = new LimbData(config.HandConfig);
        rightHand = new LimbData(config.HandConfig);
        leftFoot = new LimbData(config.FootConfig);
        rightFoot = new LimbData(config.FootConfig);

        InitializeVectors();
    }

    // New constructor (takes CharacterAnimationConfig)
    public AnimationData(CharacterAnimationConfig characterConfig)
    {
        // Set the synchronous flags and speeds
        areHandsSynchronous = characterConfig.areHandsSynchronous;
        areFeetSynchronous = characterConfig.areFeetSynchronous;
        handSpeed = characterConfig.handSpeed;
        footSpeed = characterConfig.footSpeed;

        // Create LimbData instances based on the CharacterAnimationConfig for hands and feet
        leftHand = new LimbData(
            new LimbConfig
            {
                minRotationZ = characterConfig.minHandRotationZ,
                maxRotationZ = characterConfig.maxHandRotationZ,
                minPositionLimits = characterConfig.minHandPositionLimits,
                maxPositionLimits = characterConfig.maxHandPositionLimits
            });

        rightHand = new LimbData(
            new LimbConfig
            {
                minRotationZ = characterConfig.minHandRotationZ,
                maxRotationZ = characterConfig.maxHandRotationZ,
                minPositionLimits = characterConfig.minHandPositionLimits,
                maxPositionLimits = characterConfig.maxHandPositionLimits
            });

        leftFoot = new LimbData(
            new LimbConfig
            {
                minRotationZ = characterConfig.minFootRotationZ,
                maxRotationZ = characterConfig.maxFootRotationZ,
                minPositionLimits = characterConfig.minFootPositionLimits,
                maxPositionLimits = characterConfig.maxFootPositionLimits
            });

        rightFoot = new LimbData(
            new LimbConfig
            {
                minRotationZ = characterConfig.minFootRotationZ,
                maxRotationZ = characterConfig.maxFootRotationZ,
                minPositionLimits = characterConfig.minFootPositionLimits,
                maxPositionLimits = characterConfig.maxFootPositionLimits
            });

        // Initialize vectors based on the new configuration
        InitializeVectors();
    }

    private void InitializeVectors()
    {
        leftHand.InitializeVectors();
        rightHand.InitializeVectors(areHandsSynchronous, leftHand);
        leftFoot.InitializeVectors();
        rightFoot.InitializeVectors(areFeetSynchronous, leftFoot);
    }

    public float GetHandSpeed() => handSpeed;
    public float GetFootSpeed() => footSpeed;

    public LimbData GetLeftHand() => leftHand;
    public LimbData GetRightHand() => rightHand;
    public LimbData GetLeftFoot() => leftFoot;
    public LimbData GetRightFoot() => rightFoot;

    [System.Serializable]
    public class LimbData
    {
        [SerializeField] private float minRotationZ;
        [SerializeField] private float maxRotationZ;
        [SerializeField] private Vector2 minPositionLimits;
        [SerializeField] private Vector2 maxPositionLimits;

        private Quaternion maxRotation;
        private Quaternion minRotation;
        private Vector3 forwardPosition;
        private Vector3 backwardPosition;

        // Constructor that takes a LimbConfig
        public LimbData(LimbConfig config)
        {
            minRotationZ = config.minRotationZ;
            maxRotationZ = config.maxRotationZ;
            minPositionLimits = config.minPositionLimits;
            maxPositionLimits = config.maxPositionLimits;
        }

        public void InitializeVectors(bool isSynchronous = false, LimbData referenceLimb = null)
        {
            maxRotation = Quaternion.Euler(0.0f, 0.0f, maxRotationZ);
            minRotation = Quaternion.Euler(0.0f, 0.0f, minRotationZ);

            forwardPosition = new Vector3(minPositionLimits.x, minPositionLimits.y, 1.0f);
            backwardPosition = new Vector3(maxPositionLimits.x, -maxPositionLimits.y, 1.0f);

            if (isSynchronous && referenceLimb != null)
            {
                minRotation = Quaternion.Euler(0.0f, 0.0f, maxRotationZ);
                maxRotation = Quaternion.Euler(0.0f, 0.0f, minRotationZ);

                backwardPosition = new Vector3(minPositionLimits.x, minPositionLimits.y, 1.0f);
                forwardPosition = new Vector3(maxPositionLimits.x, -maxPositionLimits.y, 1.0f);
            }
        }

        public Quaternion GetMaxRotation() => maxRotation;
        public Quaternion GetMinRotation() => minRotation;
        public Vector3 GetForwardPosition() => forwardPosition;
        public Vector3 GetBackwardPosition() => backwardPosition;
    }
}
