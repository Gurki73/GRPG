#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class AnimationTweakerWindow : EditorWindow
{
    private const int DefaultPersonIndex = 0;
    private const int PreviewResolution = 160;

    private PlayerController player;
    private Person_Apearance appearance;
    private PlayerController.PlayerState selectedState = PlayerController.PlayerState.Waiting;

    private AnimationConfig selectedAnimationConfig;
    private CharacterAnimationConfig selectedCharacterConfig;

    private KeyframeData startKeyframe;
    private KeyframeData midKeyframe;
    private NeutralPoseData neutralPose;

    private Texture2D startPreviewTexture;
    private Texture2D midPreviewTexture;
    private Texture2D neutralPreviewTexture;

    private Vector2 mainScroll;

    private LimbPart selectedLimb = LimbPart.Head;
    private bool mirrorSelectedLimb;
    private bool editNeutralPose = true;

    public enum LimbPart
    {
        Head,
        LeftEye,
        RightEye,
        Shirt,
        Trousers,
        ArmLeft,
        ArmRight,
        LegLeft,
        LegRight
    }

    [System.Serializable]
    private class KeyframeData
    {
        public float time;
        public string name;
        
        // Hand data
        public float leftHandRotation;
        public Vector3 leftHandPosition;
        public float rightHandRotation;
        public Vector3 rightHandPosition;
        
        // Foot data
        public float leftFootRotation;
        public Vector3 leftFootPosition;
        public float rightFootRotation;
        public Vector3 rightFootPosition;
    }

    [System.Serializable]
    private class NeutralPoseData
    {
        // Hand data
        public float leftHandRotation;
        public Vector3 leftHandPosition;
        public float rightHandRotation;
        public Vector3 rightHandPosition;
        
        // Foot data
        public float leftFootRotation;
        public Vector3 leftFootPosition;
        public float rightFootRotation;
        public Vector3 rightFootPosition;
        
        // Body data (Shirt & Trousers)
        public Vector3 shirtPosition;
        public Vector3 shirtRotation;
        public Vector3 trousersPosition;
        public Vector3 trousersRotation;
        
        // Head & Eyes data
        public Vector3 headPosition;
        public Vector3 headRotation;
        public Vector3 leftEyePosition;
        public Vector3 leftEyeRotation;
        public Vector3 rightEyePosition;
        public Vector3 rightEyeRotation;
        
        // Flip values for hands and feet
        public Vector2Int flipLeftHand;
        public Vector2Int flipRightHand;
        public Vector2Int flipLeftFoot;
        public Vector2Int flipRightFoot;
    }

    private struct TransformSnapshot
    {
        public Transform transform;
        public Vector3 localPosition;
        public Quaternion localRotation;
    }

    [MenuItem("Tools/Animation Tweaker")]
    public static void Open()
    {
        var window = GetWindow<AnimationTweakerWindow>("Animation Tweaker");
        window.minSize = new Vector2(1100f, 700f);
        window.Show();
    }

    private void OnEnable()
    {
        RefreshTargetFromSelection();
        InitializeKeyframes();
        RebuildAll();
    }

    private void OnDisable()
    {
        ClearPreviews();
    }

    private void OnSelectionChange()
    {
        RefreshTargetFromSelection();
        Repaint();
    }

    private void OnGUI()
    {
        mainScroll = EditorGUILayout.BeginScrollView(mainScroll);

        DrawTargetSection();
        DrawConfigSection();
        
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Animation Keyframes", EditorStyles.boldLabel);
        
        DrawStartKeyframeTable();
        EditorGUILayout.Space(15);
        
        DrawMidKeyframeTable();
        EditorGUILayout.Space(15);
        
        DrawNeutralPoseTable();
        EditorGUILayout.Space(15);
        
        DrawActionButtons();

        EditorGUILayout.EndScrollView();
    }

    private void DrawTargetSection()
    {
        EditorGUILayout.Space(6);
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Player Animation Tweaker", EditorStyles.boldLabel);

        using (new EditorGUI.DisabledScope(true))
        {
            player = (PlayerController)EditorGUILayout.ObjectField("Player", player, typeof(PlayerController), true);
            appearance = (Person_Apearance)EditorGUILayout.ObjectField("Appearance", appearance, typeof(Person_Apearance), true);
        }

        var newState = (PlayerController.PlayerState)EditorGUILayout.EnumPopup("Animation", selectedState);
        if (newState != selectedState)
        {
            selectedState = newState;
            InitializeKeyframes();
            RebuildAll();
        }

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Refresh Player"))
        {
            RefreshTargetFromSelection();
            InitializeKeyframes();
            RebuildAll();
        }

        using (new EditorGUI.DisabledScope(appearance == null))
        {
            if (GUILayout.Button("Initialize In Editor"))
            {
                InitializeForEditor();
                RebuildAll();
            }

            if (GUILayout.Button("Rebuild Previews"))
            {
                RebuildPreviews();
            }
        }

        EditorGUILayout.EndHorizontal();

        DrawReferenceStatus();
        EditorGUILayout.EndVertical();
    }

    private void DrawReferenceStatus()
    {
        if (appearance == null)
        {
            return;
        }

        List<string> missing = GetMissingAppearanceReferences(appearance);
        if (missing.Count == 0)
        {
            EditorGUILayout.HelpBox("All required player body-part references are assigned.", MessageType.None);
            return;
        }

        EditorGUILayout.HelpBox("Missing appearance references: " + string.Join(", ", missing), MessageType.Warning);
    }

    private void DrawConfigSection()
    {
        EditorGUILayout.Space(8);
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Animation Configuration", EditorStyles.boldLabel);

        if (appearance == null)
        {
            EditorGUILayout.HelpBox("Select a character to edit animations.", MessageType.Info);
            EditorGUILayout.EndVertical();
            return;
        }

        EditorGUI.BeginChangeCheck();

        if (selectedCharacterConfig != null)
        {
            selectedCharacterConfig.minHandRotationZ = EditorGUILayout.FloatField("Min Hand Rotation", selectedCharacterConfig.minHandRotationZ);
            selectedCharacterConfig.maxHandRotationZ = EditorGUILayout.FloatField("Max Hand Rotation", selectedCharacterConfig.maxHandRotationZ);
            selectedCharacterConfig.minHandPositionLimits = EditorGUILayout.Vector2Field("Min Hand Position", selectedCharacterConfig.minHandPositionLimits);
            selectedCharacterConfig.maxHandPositionLimits = EditorGUILayout.Vector2Field("Max Hand Position", selectedCharacterConfig.maxHandPositionLimits);
            selectedCharacterConfig.minFootRotationZ = EditorGUILayout.FloatField("Min Foot Rotation", selectedCharacterConfig.minFootRotationZ);
            selectedCharacterConfig.maxFootRotationZ = EditorGUILayout.FloatField("Max Foot Rotation", selectedCharacterConfig.maxFootRotationZ);
            selectedCharacterConfig.minFootPositionLimits = EditorGUILayout.Vector2Field("Min Foot Position", selectedCharacterConfig.minFootPositionLimits);
            selectedCharacterConfig.maxFootPositionLimits = EditorGUILayout.Vector2Field("Max Foot Position", selectedCharacterConfig.maxFootPositionLimits);
            selectedCharacterConfig.handSpeed = EditorGUILayout.FloatField("Hand Speed", selectedCharacterConfig.handSpeed);
            selectedCharacterConfig.footSpeed = EditorGUILayout.FloatField("Foot Speed", selectedCharacterConfig.footSpeed);
            selectedCharacterConfig.areHandsSynchronous = EditorGUILayout.Toggle("Hands Sync", selectedCharacterConfig.areHandsSynchronous);
            selectedCharacterConfig.areFeetSynchronous = EditorGUILayout.Toggle("Feet Sync", selectedCharacterConfig.areFeetSynchronous);
        }
        else if (selectedAnimationConfig != null)
        {
            selectedAnimationConfig.handSpeed = EditorGUILayout.FloatField("Hand Speed", selectedAnimationConfig.handSpeed);
            selectedAnimationConfig.footSpeed = EditorGUILayout.FloatField("Foot Speed", selectedAnimationConfig.footSpeed);
            selectedAnimationConfig.areHandsSynchronous = EditorGUILayout.Toggle("Hands Sync", selectedAnimationConfig.areHandsSynchronous);
            selectedAnimationConfig.areFeetSynchronous = EditorGUILayout.Toggle("Feet Sync", selectedAnimationConfig.areFeetSynchronous);

            if (selectedAnimationConfig.HandConfig == null)
                selectedAnimationConfig.HandConfig = new LimbConfig();
            if (selectedAnimationConfig.FootConfig == null)
                selectedAnimationConfig.FootConfig = new LimbConfig();

            selectedAnimationConfig.HandConfig.minRotationZ = EditorGUILayout.FloatField("Min Hand Rotation", selectedAnimationConfig.HandConfig.minRotationZ);
            selectedAnimationConfig.HandConfig.maxRotationZ = EditorGUILayout.FloatField("Max Hand Rotation", selectedAnimationConfig.HandConfig.maxRotationZ);
            selectedAnimationConfig.HandConfig.minPositionLimits = EditorGUILayout.Vector2Field("Min Hand Position", selectedAnimationConfig.HandConfig.minPositionLimits);
            selectedAnimationConfig.HandConfig.maxPositionLimits = EditorGUILayout.Vector2Field("Max Hand Position", selectedAnimationConfig.HandConfig.maxPositionLimits);
            selectedAnimationConfig.FootConfig.minRotationZ = EditorGUILayout.FloatField("Min Foot Rotation", selectedAnimationConfig.FootConfig.minRotationZ);
            selectedAnimationConfig.FootConfig.maxRotationZ = EditorGUILayout.FloatField("Max Foot Rotation", selectedAnimationConfig.FootConfig.maxRotationZ);
            selectedAnimationConfig.FootConfig.minPositionLimits = EditorGUILayout.Vector2Field("Min Foot Position", selectedAnimationConfig.FootConfig.minPositionLimits);
            selectedAnimationConfig.FootConfig.maxPositionLimits = EditorGUILayout.Vector2Field("Max Foot Position", selectedAnimationConfig.FootConfig.maxPositionLimits);
        }
        else
        {
            EditorGUILayout.HelpBox("No animation config is available for this state.", MessageType.Info);
        }

        if (EditorGUI.EndChangeCheck())
        {
            SaveSelectedConfig();
            RebuildPreviews();
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawStartKeyframeTable()
    {
        EditorGUILayout.BeginVertical("box");
        
        // Header
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("START KEYFRAME", EditorStyles.boldLabel, GUILayout.Width(150));
        EditorGUILayout.LabelField("(t = 0.0)", EditorStyles.miniLabel);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Apply", GUILayout.Width(60)))
        {
            ApplyStartKeyframeToScene();
        }
        EditorGUILayout.EndHorizontal();
        
        // Table row
        EditorGUILayout.BeginHorizontal();
        
        // Preview column
        EditorGUILayout.BeginVertical(GUILayout.Width(PreviewResolution + 10));
        if (startPreviewTexture != null)
        {
            GUILayout.Label(startPreviewTexture, GUILayout.Width(PreviewResolution), GUILayout.Height(PreviewResolution));
        }
        else
        {
            GUILayout.Box("No Preview", GUILayout.Width(PreviewResolution), GUILayout.Height(PreviewResolution));
        }
        if (GUILayout.Button("Capture Preview"))
        {
            CaptureStartPreview();
        }
        EditorGUILayout.EndVertical();
        
        // Hands column
        EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
        EditorGUILayout.LabelField("HANDS", EditorStyles.boldLabel);
        
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.LabelField("Left Hand", EditorStyles.miniBoldLabel);
        startKeyframe.leftHandRotation = EditorGUILayout.FloatField("Rotation", startKeyframe.leftHandRotation);
        startKeyframe.leftHandPosition = EditorGUILayout.Vector3Field("Position", startKeyframe.leftHandPosition);
        
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Right Hand", EditorStyles.miniBoldLabel);
        startKeyframe.rightHandRotation = EditorGUILayout.FloatField("Rotation", startKeyframe.rightHandRotation);
        startKeyframe.rightHandPosition = EditorGUILayout.Vector3Field("Position", startKeyframe.rightHandPosition);
        
        if (EditorGUI.EndChangeCheck())
        {
            ApplyStartKeyframeToScene();
            SaveStartKeyframeToConfig();
        }
        
        EditorGUILayout.EndVertical();
        
        // Feet column
        EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
        EditorGUILayout.LabelField("FEET", EditorStyles.boldLabel);
        
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.LabelField("Left Foot", EditorStyles.miniBoldLabel);
        startKeyframe.leftFootRotation = EditorGUILayout.FloatField("Rotation", startKeyframe.leftFootRotation);
        startKeyframe.leftFootPosition = EditorGUILayout.Vector3Field("Position", startKeyframe.leftFootPosition);
        
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Right Foot", EditorStyles.miniBoldLabel);
        startKeyframe.rightFootRotation = EditorGUILayout.FloatField("Rotation", startKeyframe.rightFootRotation);
        startKeyframe.rightFootPosition = EditorGUILayout.Vector3Field("Position", startKeyframe.rightFootPosition);
        
        if (EditorGUI.EndChangeCheck())
        {
            ApplyStartKeyframeToScene();
            SaveStartKeyframeToConfig();
        }
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.EndVertical();
    }

    private void DrawMidKeyframeTable()
    {
        EditorGUILayout.BeginVertical("box");
        
        // Header with time slider
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("MID KEYFRAME", EditorStyles.boldLabel, GUILayout.Width(150));
        
        EditorGUI.BeginChangeCheck();
        float newTime = EditorGUILayout.Slider("Time", midKeyframe.time, 0.01f, 0.99f);
        if (EditorGUI.EndChangeCheck())
        {
            midKeyframe.time = newTime;
            UpdateMidKeyframeTime();
            RebuildPreviews();
        }
        
        if (GUILayout.Button("Apply", GUILayout.Width(60)))
        {
            ApplyMidKeyframeToScene();
        }
        EditorGUILayout.EndHorizontal();
        
        // Table row
        EditorGUILayout.BeginHorizontal();
        
        // Preview column
        EditorGUILayout.BeginVertical(GUILayout.Width(PreviewResolution + 10));
        if (midPreviewTexture != null)
        {
            GUILayout.Label(midPreviewTexture, GUILayout.Width(PreviewResolution), GUILayout.Height(PreviewResolution));
        }
        else
        {
            GUILayout.Box("No Preview", GUILayout.Width(PreviewResolution), GUILayout.Height(PreviewResolution));
        }
        if (GUILayout.Button("Capture Preview"))
        {
            CaptureMidPreview();
        }
        EditorGUILayout.EndVertical();
        
        // Hands column
        EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
        EditorGUILayout.LabelField("HANDS", EditorStyles.boldLabel);
        
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.LabelField("Left Hand", EditorStyles.miniBoldLabel);
        midKeyframe.leftHandRotation = EditorGUILayout.FloatField("Rotation", midKeyframe.leftHandRotation);
        midKeyframe.leftHandPosition = EditorGUILayout.Vector3Field("Position", midKeyframe.leftHandPosition);
        
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Right Hand", EditorStyles.miniBoldLabel);
        midKeyframe.rightHandRotation = EditorGUILayout.FloatField("Rotation", midKeyframe.rightHandRotation);
        midKeyframe.rightHandPosition = EditorGUILayout.Vector3Field("Position", midKeyframe.rightHandPosition);
        
        if (EditorGUI.EndChangeCheck())
        {
            ApplyMidKeyframeToScene();
            SaveMidKeyframeToConfig();
        }
        
        EditorGUILayout.EndVertical();
        
        // Feet column
        EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
        EditorGUILayout.LabelField("FEET", EditorStyles.boldLabel);
        
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.LabelField("Left Foot", EditorStyles.miniBoldLabel);
        midKeyframe.leftFootRotation = EditorGUILayout.FloatField("Rotation", midKeyframe.leftFootRotation);
        midKeyframe.leftFootPosition = EditorGUILayout.Vector3Field("Position", midKeyframe.leftFootPosition);
        
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Right Foot", EditorStyles.miniBoldLabel);
        midKeyframe.rightFootRotation = EditorGUILayout.FloatField("Rotation", midKeyframe.rightFootRotation);
        midKeyframe.rightFootPosition = EditorGUILayout.Vector3Field("Position", midKeyframe.rightFootPosition);
        
        if (EditorGUI.EndChangeCheck())
        {
            ApplyMidKeyframeToScene();
            SaveMidKeyframeToConfig();
        }
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.EndVertical();
    }

    private void DrawNeutralPoseTable()
    {
        EditorGUILayout.BeginVertical("box");
        
        // Header
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("NEUTRAL POSE", EditorStyles.boldLabel, GUILayout.Width(150));
        EditorGUILayout.LabelField("(Base Pose)", EditorStyles.miniLabel);
        GUILayout.FlexibleSpace();
        editNeutralPose = EditorGUILayout.Toggle("Edit Details", editNeutralPose, GUILayout.Width(100));
        if (GUILayout.Button("Apply", GUILayout.Width(60)))
        {
            ApplyNeutralPoseToScene();
        }
        EditorGUILayout.EndHorizontal();
        
        // First row - Hands, Feet, Body
        EditorGUILayout.BeginHorizontal();
        
        // Preview column
        EditorGUILayout.BeginVertical(GUILayout.Width(PreviewResolution + 10));
        if (neutralPreviewTexture != null)
        {
            GUILayout.Label(neutralPreviewTexture, GUILayout.Width(PreviewResolution), GUILayout.Height(PreviewResolution));
        }
        else
        {
            GUILayout.Box("No Preview", GUILayout.Width(PreviewResolution), GUILayout.Height(PreviewResolution));
        }
        if (GUILayout.Button("Capture Preview"))
        {
            CaptureNeutralPreview();
        }
        EditorGUILayout.EndVertical();
        
        // Hands column
        EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
        EditorGUILayout.LabelField("HANDS", EditorStyles.boldLabel);
        
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.LabelField("Left Hand", EditorStyles.miniBoldLabel);
        neutralPose.leftHandRotation = EditorGUILayout.FloatField("Rotation", neutralPose.leftHandRotation);
        neutralPose.leftHandPosition = EditorGUILayout.Vector3Field("Position", neutralPose.leftHandPosition);
        neutralPose.flipLeftHand = EditorGUILayout.Vector2IntField("Flip", neutralPose.flipLeftHand);
        
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Right Hand", EditorStyles.miniBoldLabel);
        neutralPose.rightHandRotation = EditorGUILayout.FloatField("Rotation", neutralPose.rightHandRotation);
        neutralPose.rightHandPosition = EditorGUILayout.Vector3Field("Position", neutralPose.rightHandPosition);
        neutralPose.flipRightHand = EditorGUILayout.Vector2IntField("Flip", neutralPose.flipRightHand);
        
        if (EditorGUI.EndChangeCheck())
        {
            ApplyNeutralPoseToScene();
            SaveNeutralPoseToConfig();
        }
        
        EditorGUILayout.EndVertical();
        
        // Feet column
        EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
        EditorGUILayout.LabelField("FEET", EditorStyles.boldLabel);
        
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.LabelField("Left Foot", EditorStyles.miniBoldLabel);
        neutralPose.leftFootRotation = EditorGUILayout.FloatField("Rotation", neutralPose.leftFootRotation);
        neutralPose.leftFootPosition = EditorGUILayout.Vector3Field("Position", neutralPose.leftFootPosition);
        neutralPose.flipLeftFoot = EditorGUILayout.Vector2IntField("Flip", neutralPose.flipLeftFoot);
        
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Right Foot", EditorStyles.miniBoldLabel);
        neutralPose.rightFootRotation = EditorGUILayout.FloatField("Rotation", neutralPose.rightFootRotation);
        neutralPose.rightFootPosition = EditorGUILayout.Vector3Field("Position", neutralPose.rightFootPosition);
        neutralPose.flipRightFoot = EditorGUILayout.Vector2IntField("Flip", neutralPose.flipRightFoot);
        
        if (EditorGUI.EndChangeCheck())
        {
            ApplyNeutralPoseToScene();
            SaveNeutralPoseToConfig();
        }
        
        EditorGUILayout.EndVertical();
        
        // Body column (Shirt & Trousers)
        EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
        EditorGUILayout.LabelField("BODY", EditorStyles.boldLabel);
        
        EditorGUI.BeginChangeCheck();
        
        EditorGUILayout.LabelField("Shirt", EditorStyles.miniBoldLabel);
        neutralPose.shirtPosition = EditorGUILayout.Vector3Field("Position", neutralPose.shirtPosition);
        neutralPose.shirtRotation = EditorGUILayout.Vector3Field("Rotation", neutralPose.shirtRotation);
        
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Trousers/Pants", EditorStyles.miniBoldLabel);
        neutralPose.trousersPosition = EditorGUILayout.Vector3Field("Position", neutralPose.trousersPosition);
        neutralPose.trousersRotation = EditorGUILayout.Vector3Field("Rotation", neutralPose.trousersRotation);
        
        if (EditorGUI.EndChangeCheck())
        {
            ApplyNeutralPoseToScene();
            SaveNeutralPoseToConfig();
        }
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.EndHorizontal();
        
        // Second row - Head and Eyes (only when edit mode is on)
        if (editNeutralPose)
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.BeginHorizontal();
            
            // Head column
            EditorGUILayout.BeginVertical("box", GUILayout.Width(PreviewResolution + 10));
            EditorGUILayout.LabelField("HEAD", EditorStyles.boldLabel);
            
            EditorGUI.BeginChangeCheck();
            
            neutralPose.headPosition = EditorGUILayout.Vector3Field("Position", neutralPose.headPosition);
            neutralPose.headRotation = EditorGUILayout.Vector3Field("Rotation", neutralPose.headRotation);
            
            if (EditorGUI.EndChangeCheck())
            {
                ApplyNeutralPoseToScene();
                SaveNeutralPoseToConfig();
            }
            
            EditorGUILayout.EndVertical();
            
            // Left Eye column
            EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
            EditorGUILayout.LabelField("LEFT EYE", EditorStyles.boldLabel);
            
            EditorGUI.BeginChangeCheck();
            
            neutralPose.leftEyePosition = EditorGUILayout.Vector3Field("Position", neutralPose.leftEyePosition);
            neutralPose.leftEyeRotation = EditorGUILayout.Vector3Field("Rotation", neutralPose.leftEyeRotation);
            
            if (EditorGUI.EndChangeCheck())
            {
                ApplyNeutralPoseToScene();
                SaveNeutralPoseToConfig();
            }
            
            EditorGUILayout.EndVertical();
            
            // Right Eye column
            EditorGUILayout.BeginVertical("box", GUILayout.Width(250));
            EditorGUILayout.LabelField("RIGHT EYE", EditorStyles.boldLabel);
            
            EditorGUI.BeginChangeCheck();
            
            neutralPose.rightEyePosition = EditorGUILayout.Vector3Field("Position", neutralPose.rightEyePosition);
            neutralPose.rightEyeRotation = EditorGUILayout.Vector3Field("Rotation", neutralPose.rightEyeRotation);
            
            if (EditorGUI.EndChangeCheck())
            {
                ApplyNeutralPoseToScene();
                SaveNeutralPoseToConfig();
            }
            
            EditorGUILayout.EndVertical();
            
            EditorGUILayout.EndHorizontal();
        }
        
        // Limb tuner section for neutral pose
        DrawLimbTunerForNeutralPose();
        
        EditorGUILayout.EndVertical();
    }

    private void DrawLimbTunerForNeutralPose()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Limb Tuner", EditorStyles.boldLabel);
        
        var tempLimb = selectedLimb;
        var tempMirror = mirrorSelectedLimb;
        
        tempLimb = (LimbPart)EditorGUILayout.EnumPopup("Body Part", tempLimb);
        tempMirror = EditorGUILayout.Toggle("Mirror Pair", tempMirror);
        
        Vector3 pos = GetNeutralPosePartPosition(tempLimb);
        Vector3 rot = GetNeutralPosePartRotation(tempLimb);
        
        EditorGUI.BeginChangeCheck();
        pos = EditorGUILayout.Vector3Field("Local Position", pos);
        rot = EditorGUILayout.Vector3Field("Local Rotation", rot);
        
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(appearance, "Modify Neutral Pose");
            
            SetNeutralPosePartTransform(tempLimb, pos, rot);
            
            if (tempMirror)
            {
                ApplyMirrorNeutralPose(tempLimb, pos, rot);
            }
            
            ApplyNeutralPoseToScene();
            SaveNeutralPoseToConfig();
            RebuildPreviews();
        }
        
        if (GUILayout.Button("Read Current Transform From Scene"))
        {
            GameObject limbObject = GetLimbGameObject(tempLimb);
            if (limbObject != null)
            {
                Undo.RecordObject(appearance, "Capture Neutral Pose");
                
                pos = limbObject.transform.localPosition;
                rot = limbObject.transform.localEulerAngles;
                SetNeutralPosePartTransform(tempLimb, pos, rot);
                
                if (tempMirror)
                {
                    ApplyMirrorNeutralPose(tempLimb, pos, rot);
                }
                
                ApplyNeutralPoseToScene();
                SaveNeutralPoseToConfig();
                RebuildPreviews();
            }
        }
        
        selectedLimb = tempLimb;
        mirrorSelectedLimb = tempMirror;
        
        EditorGUILayout.EndVertical();
    }

    private void DrawActionButtons()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Reset All Keyframes"))
        {
            InitializeKeyframes();
            RebuildAll();
        }
        
        if (GUILayout.Button("Bake All to Config"))
        {
            SaveStartKeyframeToConfig();
            SaveMidKeyframeToConfig();
            SaveNeutralPoseToConfig();
            SaveSelectedConfig();
            RebuildAll();
        }
        
        if (GUILayout.Button("Refresh All Previews"))
        {
            RebuildPreviews();
        }
        
        EditorGUILayout.EndHorizontal();
    }

    private void InitializeKeyframes()
    {
        // Initialize start keyframe (t=0)
        startKeyframe = new KeyframeData
        {
            time = 0f,
            name = "Start"
        };
        
        // Initialize mid keyframe (t=0.5)
        midKeyframe = new KeyframeData
        {
            time = 0.5f,
            name = "Mid"
        };
        
        // Initialize neutral pose
        neutralPose = new NeutralPoseData();
        
        // Load from config if available
        LoadKeyframesFromConfig();
    }

    private void LoadKeyframesFromConfig()
    {
        AnimationData animation = BuildAnimationData();
        if (animation != null)
        {
            // Load start keyframe values
            startKeyframe.leftHandRotation = SampleRotation(animation.GetLeftHand(), 0f);
            startKeyframe.leftHandPosition = SamplePosition(animation.GetLeftHand(), 0f);
            startKeyframe.rightHandRotation = SampleRotation(animation.GetRightHand(), 0f);
            startKeyframe.rightHandPosition = SamplePosition(animation.GetRightHand(), 0f);
            startKeyframe.leftFootRotation = SampleRotation(animation.GetLeftFoot(), 0f);
            startKeyframe.leftFootPosition = SamplePosition(animation.GetLeftFoot(), 0f);
            startKeyframe.rightFootRotation = SampleRotation(animation.GetRightFoot(), 0f);
            startKeyframe.rightFootPosition = SamplePosition(animation.GetRightFoot(), 0f);
            
            // Load mid keyframe values
            midKeyframe.leftHandRotation = SampleRotation(animation.GetLeftHand(), 0.5f);
            midKeyframe.leftHandPosition = SamplePosition(animation.GetLeftHand(), 0.5f);
            midKeyframe.rightHandRotation = SampleRotation(animation.GetRightHand(), 0.5f);
            midKeyframe.rightHandPosition = SamplePosition(animation.GetRightHand(), 0.5f);
            midKeyframe.leftFootRotation = SampleRotation(animation.GetLeftFoot(), 0.5f);
            midKeyframe.leftFootPosition = SamplePosition(animation.GetLeftFoot(), 0.5f);
            midKeyframe.rightFootRotation = SampleRotation(animation.GetRightFoot(), 0.5f);
            midKeyframe.rightFootPosition = SamplePosition(animation.GetRightFoot(), 0.5f);
        }
        
        // Load neutral pose from appearance's standing pose
        if (appearance != null)
        {
            var standingPose = appearance.standingPose;
            neutralPose.headPosition = standingPose.headPosition;
            neutralPose.headRotation = standingPose.headEulerAngles;
            neutralPose.shirtPosition = standingPose.shirtPosition;
            neutralPose.shirtRotation = standingPose.shirtEulerAngles;
            neutralPose.trousersPosition = standingPose.trouserPosition;
            neutralPose.trousersRotation = standingPose.trouserEulerAngles;
            neutralPose.leftHandPosition = standingPose.leftArmPosition;
            neutralPose.leftHandRotation = standingPose.leftHandEulerAngles.z;
            neutralPose.rightHandPosition = standingPose.rightArmPosition;
            neutralPose.rightHandRotation = standingPose.rightHandEulerAngles.z;
            neutralPose.leftFootPosition = standingPose.leftLegPosition;
            neutralPose.leftFootRotation = standingPose.leftFootEulerAngles.z;
            neutralPose.rightFootPosition = standingPose.rightLegPosition;
            neutralPose.rightFootRotation = standingPose.rightFootEulerAngles.z;
            neutralPose.flipLeftHand = standingPose.FlipLeftHand;
            neutralPose.flipRightHand = standingPose.FlipRightHand;
            neutralPose.flipLeftFoot = standingPose.FlipLeftFoot;
            neutralPose.flipRightFoot = standingPose.FlipRightFoot;
        }
    }

    private void UpdateMidKeyframeTime()
    {
        if (midKeyframe.time <= startKeyframe.time)
            midKeyframe.time = startKeyframe.time + 0.01f;
        if (midKeyframe.time >= 1f)
            midKeyframe.time = 0.99f;
    }

    private void RefreshTargetFromSelection()
    {
        var selectedObject = Selection.activeGameObject;
        if (selectedObject == null) return;

        var selectedPlayer = selectedObject.GetComponent<PlayerController>() ?? selectedObject.GetComponentInParent<PlayerController>();
        if (selectedPlayer == null) return;

        if (selectedPlayer != player)
        {
            player = selectedPlayer;
            appearance = ResolveAppearance(player);
            UpdateSelectedConfig();
        }
    }

    private Person_Apearance ResolveAppearance(PlayerController targetPlayer)
    {
        if (targetPlayer == null) return null;

        var body = targetPlayer.transform.Find("Body");
        if (body != null)
        {
            return body.GetComponent<Person_Apearance>() ?? body.GetComponentInChildren<Person_Apearance>(true);
        }

        return targetPlayer.GetComponent<Person_Apearance>() ?? targetPlayer.GetComponentInChildren<Person_Apearance>(true);
    }

    private void RebuildAll()
    {
        InitializeForEditor();
        UpdateSelectedConfig();
        EnsureDefaultAppearance();
        LoadKeyframesFromConfig();
        RebuildPreviews();
        ApplyNeutralPoseToScene();
        Repaint();
    }

    private void RebuildPreviews()
    {
        ClearPreviews();
        
        if (appearance == null) return;

        List<TransformSnapshot> snapshots = CaptureSnapshots();

        try
        {
            // Capture start keyframe preview
            ApplyStartKeyframeToScene();
            startPreviewTexture = CapturePreviewTexture();
            
            // Capture mid keyframe preview
            ApplyMidKeyframeToScene();
            midPreviewTexture = CapturePreviewTexture();
            
            // Capture neutral pose preview
            ApplyNeutralPoseToScene();
            neutralPreviewTexture = CapturePreviewTexture();
        }
        finally
        {
            RestoreSnapshots(snapshots);
            ApplyNeutralPoseToScene();
        }
    }

    private void CaptureStartPreview()
    {
        if (appearance == null) return;
        
        List<TransformSnapshot> snapshots = CaptureSnapshots();
        
        try
        {
            ApplyStartKeyframeToScene();
            if (startPreviewTexture != null)
                DestroyImmediate(startPreviewTexture);
            startPreviewTexture = CapturePreviewTexture();
        }
        finally
        {
            RestoreSnapshots(snapshots);
            ApplyNeutralPoseToScene();
        }
    }

    private void CaptureMidPreview()
    {
        if (appearance == null) return;
        
        List<TransformSnapshot> snapshots = CaptureSnapshots();
        
        try
        {
            ApplyMidKeyframeToScene();
            if (midPreviewTexture != null)
                DestroyImmediate(midPreviewTexture);
            midPreviewTexture = CapturePreviewTexture();
        }
        finally
        {
            RestoreSnapshots(snapshots);
            ApplyNeutralPoseToScene();
        }
    }

    private void CaptureNeutralPreview()
    {
        if (appearance == null) return;
        
        List<TransformSnapshot> snapshots = CaptureSnapshots();
        
        try
        {
            ApplyNeutralPoseToScene();
            if (neutralPreviewTexture != null)
                DestroyImmediate(neutralPreviewTexture);
            neutralPreviewTexture = CapturePreviewTexture();
        }
        finally
        {
            RestoreSnapshots(snapshots);
            ApplyNeutralPoseToScene();
        }
    }

    private void ClearPreviews()
    {
        if (startPreviewTexture != null) DestroyImmediate(startPreviewTexture);
        if (midPreviewTexture != null) DestroyImmediate(midPreviewTexture);
        if (neutralPreviewTexture != null) DestroyImmediate(neutralPreviewTexture);
        startPreviewTexture = null;
        midPreviewTexture = null;
        neutralPreviewTexture = null;
    }

    private List<TransformSnapshot> CaptureSnapshots()
    {
        var snapshots = new List<TransformSnapshot>();
        if (appearance == null) return snapshots;

        AddSnapshot(snapshots, appearance.gO_Head);
        AddSnapshot(snapshots, appearance.gO_Torso_Shirt);
        AddSnapshot(snapshots, appearance.gO_Trousers);
        AddSnapshot(snapshots, appearance.gO_ArmLeft);
        AddSnapshot(snapshots, appearance.gO_ArmRight);
        AddSnapshot(snapshots, appearance.gO_HandLeft);
        AddSnapshot(snapshots, appearance.gO_HandRight);
        AddSnapshot(snapshots, appearance.gO_LegLeft);
        AddSnapshot(snapshots, appearance.gO_LegRight);
        AddSnapshot(snapshots, appearance.gO_FeetLeft);
        AddSnapshot(snapshots, appearance.gO_FeetRight);
        return snapshots;
    }

    private void AddSnapshot(List<TransformSnapshot> snapshots, GameObject gameObject)
    {
        if (gameObject == null) return;

        snapshots.Add(new TransformSnapshot
        {
            transform = gameObject.transform,
            localPosition = gameObject.transform.localPosition,
            localRotation = gameObject.transform.localRotation
        });
    }

    private void RestoreSnapshots(List<TransformSnapshot> snapshots)
    {
        for (int i = 0; i < snapshots.Count; i++)
        {
            if (snapshots[i].transform == null) continue;
            snapshots[i].transform.localPosition = snapshots[i].localPosition;
            snapshots[i].transform.localRotation = snapshots[i].localRotation;
        }
    }

    private Texture2D CapturePreviewTexture()
    {
        Bounds bounds = GetAppearanceBounds();
        float extent = Mathf.Max(bounds.extents.x, bounds.extents.y, 0.5f);

        var renderTexture = RenderTexture.GetTemporary(PreviewResolution, PreviewResolution, 16, RenderTextureFormat.ARGB32);
        var previewCameraObject = new GameObject("AnimationTweakerPreviewCamera");
        previewCameraObject.hideFlags = HideFlags.HideAndDontSave;

        var previewCamera = previewCameraObject.AddComponent<Camera>();
        previewCamera.clearFlags = CameraClearFlags.SolidColor;
        previewCamera.backgroundColor = Color.clear;
        previewCamera.orthographic = true;
        previewCamera.orthographicSize = extent * 1.15f;
        previewCamera.nearClipPlane = 0.1f;
        previewCamera.farClipPlane = 100f;
        previewCamera.aspect = 1f;
        previewCamera.transform.position = bounds.center + Vector3.back * 10f;
        previewCamera.targetTexture = renderTexture;
        previewCamera.Render();

        var previousActive = RenderTexture.active;
        RenderTexture.active = renderTexture;

        var texture = new Texture2D(PreviewResolution, PreviewResolution, TextureFormat.RGBA32, false);
        texture.ReadPixels(new Rect(0f, 0f, PreviewResolution, PreviewResolution), 0, 0);
        texture.Apply();

        RenderTexture.active = previousActive;
        previewCamera.targetTexture = null;
        RenderTexture.ReleaseTemporary(renderTexture);
        DestroyImmediate(previewCameraObject);

        return texture;
    }

    private Bounds GetAppearanceBounds()
    {
        var renderers = appearance.GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length == 0)
        {
            return new Bounds(appearance.transform.position, Vector3.one);
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds;
    }

    private void ApplyStartKeyframeToScene()
    {
        ApplyNeutralPoseToScene();
        
        if (appearance == null) return;
        
        if (appearance.gO_ArmLeft != null)
            appearance.gO_ArmLeft.transform.localPosition = startKeyframe.leftHandPosition;
        if (appearance.gO_ArmRight != null)
            appearance.gO_ArmRight.transform.localPosition = startKeyframe.rightHandPosition;
        if (appearance.gO_HandLeft != null)
            appearance.gO_HandLeft.transform.localRotation = Quaternion.Euler(0f, 0f, startKeyframe.leftHandRotation);
        if (appearance.gO_HandRight != null)
            appearance.gO_HandRight.transform.localRotation = Quaternion.Euler(0f, 0f, startKeyframe.rightHandRotation);
        if (appearance.gO_LegLeft != null)
            appearance.gO_LegLeft.transform.localPosition = startKeyframe.leftFootPosition;
        if (appearance.gO_LegRight != null)
            appearance.gO_LegRight.transform.localPosition = startKeyframe.rightFootPosition;
        if (appearance.gO_FeetLeft != null)
            appearance.gO_FeetLeft.transform.localRotation = Quaternion.Euler(0f, 0f, startKeyframe.leftFootRotation);
        if (appearance.gO_FeetRight != null)
            appearance.gO_FeetRight.transform.localRotation = Quaternion.Euler(0f, 0f, startKeyframe.rightFootRotation);
        
        EditorUtility.SetDirty(appearance);
        SceneView.RepaintAll();
    }

    private void ApplyMidKeyframeToScene()
    {
        ApplyNeutralPoseToScene();
        
        if (appearance == null) return;
        
        if (appearance.gO_ArmLeft != null)
            appearance.gO_ArmLeft.transform.localPosition = midKeyframe.leftHandPosition;
        if (appearance.gO_ArmRight != null)
            appearance.gO_ArmRight.transform.localPosition = midKeyframe.rightHandPosition;
        if (appearance.gO_HandLeft != null)
            appearance.gO_HandLeft.transform.localRotation = Quaternion.Euler(0f, 0f, midKeyframe.leftHandRotation);
        if (appearance.gO_HandRight != null)
            appearance.gO_HandRight.transform.localRotation = Quaternion.Euler(0f, 0f, midKeyframe.rightHandRotation);
        if (appearance.gO_LegLeft != null)
            appearance.gO_LegLeft.transform.localPosition = midKeyframe.leftFootPosition;
        if (appearance.gO_LegRight != null)
            appearance.gO_LegRight.transform.localPosition = midKeyframe.rightFootPosition;
        if (appearance.gO_FeetLeft != null)
            appearance.gO_FeetLeft.transform.localRotation = Quaternion.Euler(0f, 0f, midKeyframe.leftFootRotation);
        if (appearance.gO_FeetRight != null)
            appearance.gO_FeetRight.transform.localRotation = Quaternion.Euler(0f, 0f, midKeyframe.rightFootRotation);
        
        EditorUtility.SetDirty(appearance);
        SceneView.RepaintAll();
    }

    private void ApplyNeutralPoseToScene()
    {
        if (appearance == null) return;
        
        // Apply head
        if (appearance.gO_Head != null)
        {
            appearance.gO_Head.transform.localPosition = neutralPose.headPosition;
            appearance.gO_Head.transform.localRotation = Quaternion.Euler(neutralPose.headRotation);
        }
        
        // Apply shirt
        if (appearance.gO_Torso_Shirt != null)
        {
            appearance.gO_Torso_Shirt.transform.localPosition = neutralPose.shirtPosition;
            appearance.gO_Torso_Shirt.transform.localRotation = Quaternion.Euler(neutralPose.shirtRotation);
        }
        
        // Apply trousers
        if (appearance.gO_Trousers != null)
        {
            appearance.gO_Trousers.transform.localPosition = neutralPose.trousersPosition;
            appearance.gO_Trousers.transform.localRotation = Quaternion.Euler(neutralPose.trousersRotation);
        }
        
        // Apply hands
        if (appearance.gO_ArmLeft != null)
            appearance.gO_ArmLeft.transform.localPosition = neutralPose.leftHandPosition;
        if (appearance.gO_HandLeft != null)
            appearance.gO_HandLeft.transform.localRotation = Quaternion.Euler(0f, 0f, neutralPose.leftHandRotation);
        if (appearance.gO_ArmRight != null)
            appearance.gO_ArmRight.transform.localPosition = neutralPose.rightHandPosition;
        if (appearance.gO_HandRight != null)
            appearance.gO_HandRight.transform.localRotation = Quaternion.Euler(0f, 0f, neutralPose.rightHandRotation);
        
        // Apply feet
        if (appearance.gO_LegLeft != null)
            appearance.gO_LegLeft.transform.localPosition = neutralPose.leftFootPosition;
        if (appearance.gO_FeetLeft != null)
            appearance.gO_FeetLeft.transform.localRotation = Quaternion.Euler(0f, 0f, neutralPose.leftFootRotation);
        if (appearance.gO_LegRight != null)
            appearance.gO_LegRight.transform.localPosition = neutralPose.rightFootPosition;
        if (appearance.gO_FeetRight != null)
            appearance.gO_FeetRight.transform.localRotation = Quaternion.Euler(0f, 0f, neutralPose.rightFootRotation);
        
        EditorUtility.SetDirty(appearance);
        SceneView.RepaintAll();
    }

    private void SaveStartKeyframeToConfig()
    {
        if (selectedCharacterConfig != null)
        {
            selectedCharacterConfig.minHandRotationZ = startKeyframe.leftHandRotation;
            selectedCharacterConfig.minHandPositionLimits = new Vector2(startKeyframe.leftHandPosition.x, startKeyframe.leftHandPosition.y);
            selectedCharacterConfig.minFootRotationZ = startKeyframe.leftFootRotation;
            selectedCharacterConfig.minFootPositionLimits = new Vector2(startKeyframe.leftFootPosition.x, startKeyframe.leftFootPosition.y);
        }
        else if (selectedAnimationConfig != null)
        {
            if (selectedAnimationConfig.HandConfig == null)
                selectedAnimationConfig.HandConfig = new LimbConfig();
            if (selectedAnimationConfig.FootConfig == null)
                selectedAnimationConfig.FootConfig = new LimbConfig();
            
            selectedAnimationConfig.HandConfig.minRotationZ = startKeyframe.leftHandRotation;
            selectedAnimationConfig.HandConfig.minPositionLimits = new Vector2(startKeyframe.leftHandPosition.x, startKeyframe.leftHandPosition.y);
            selectedAnimationConfig.FootConfig.minRotationZ = startKeyframe.leftFootRotation;
            selectedAnimationConfig.FootConfig.minPositionLimits = new Vector2(startKeyframe.leftFootPosition.x, startKeyframe.leftFootPosition.y);
        }
    }

    private void SaveMidKeyframeToConfig()
    {
        if (selectedCharacterConfig != null)
        {
            selectedCharacterConfig.maxHandRotationZ = midKeyframe.leftHandRotation;
            selectedCharacterConfig.maxHandPositionLimits = new Vector2(midKeyframe.leftHandPosition.x, midKeyframe.leftHandPosition.y);
            selectedCharacterConfig.maxFootRotationZ = midKeyframe.leftFootRotation;
            selectedCharacterConfig.maxFootPositionLimits = new Vector2(midKeyframe.leftFootPosition.x, midKeyframe.leftFootPosition.y);
        }
        else if (selectedAnimationConfig != null)
        {
            if (selectedAnimationConfig.HandConfig == null)
                selectedAnimationConfig.HandConfig = new LimbConfig();
            if (selectedAnimationConfig.FootConfig == null)
                selectedAnimationConfig.FootConfig = new LimbConfig();
            
            selectedAnimationConfig.HandConfig.maxRotationZ = midKeyframe.leftHandRotation;
            selectedAnimationConfig.HandConfig.maxPositionLimits = new Vector2(midKeyframe.leftHandPosition.x, midKeyframe.leftHandPosition.y);
            selectedAnimationConfig.FootConfig.maxRotationZ = midKeyframe.leftFootRotation;
            selectedAnimationConfig.FootConfig.maxPositionLimits = new Vector2(midKeyframe.leftFootPosition.x, midKeyframe.leftFootPosition.y);
        }
    }

    private void SaveNeutralPoseToConfig()
    {
        if (appearance == null) return;
        
        var pose = new Person_Apearance.PoseData
        {
            headPosition = neutralPose.headPosition,
            headEulerAngles = neutralPose.headRotation,
            shirtPosition = neutralPose.shirtPosition,
            shirtEulerAngles = neutralPose.shirtRotation,
            trouserPosition = neutralPose.trousersPosition,
            trouserEulerAngles = neutralPose.trousersRotation,
            leftArmPosition = neutralPose.leftHandPosition,
            leftHandEulerAngles = new Vector3(0, 0, neutralPose.leftHandRotation),
            rightArmPosition = neutralPose.rightHandPosition,
            rightHandEulerAngles = new Vector3(0, 0, neutralPose.rightHandRotation),
            leftLegPosition = neutralPose.leftFootPosition,
            leftFootEulerAngles = new Vector3(0, 0, neutralPose.leftFootRotation),
            rightLegPosition = neutralPose.rightFootPosition,
            rightFootEulerAngles = new Vector3(0, 0, neutralPose.rightFootRotation),
            FlipLeftHand = neutralPose.flipLeftHand,
            FlipRightHand = neutralPose.flipRightHand,
            FlipLeftFoot = neutralPose.flipLeftFoot,
            FlipRightFoot = neutralPose.flipRightFoot
        };
        
        SetPoseDataForState(selectedState, pose);
    }

    private Vector3 GetNeutralPosePartPosition(LimbPart limb)
    {
        switch (limb)
        {
            case LimbPart.Head: return neutralPose.headPosition;
            case LimbPart.LeftEye: return neutralPose.leftEyePosition;
            case LimbPart.RightEye: return neutralPose.rightEyePosition;
            case LimbPart.Shirt: return neutralPose.shirtPosition;
            case LimbPart.Trousers: return neutralPose.trousersPosition;
            case LimbPart.ArmLeft: return neutralPose.leftHandPosition;
            case LimbPart.ArmRight: return neutralPose.rightHandPosition;
            case LimbPart.LegLeft: return neutralPose.leftFootPosition;
            case LimbPart.LegRight: return neutralPose.rightFootPosition;
            default: return Vector3.zero;
        }
    }

    private Vector3 GetNeutralPosePartRotation(LimbPart limb)
    {
        switch (limb)
        {
            case LimbPart.Head: return neutralPose.headRotation;
            case LimbPart.LeftEye: return neutralPose.leftEyeRotation;
            case LimbPart.RightEye: return neutralPose.rightEyeRotation;
            case LimbPart.Shirt: return neutralPose.shirtRotation;
            case LimbPart.Trousers: return neutralPose.trousersRotation;
            case LimbPart.ArmLeft: return new Vector3(0, 0, neutralPose.leftHandRotation);
            case LimbPart.ArmRight: return new Vector3(0, 0, neutralPose.rightHandRotation);
            case LimbPart.LegLeft: return new Vector3(0, 0, neutralPose.leftFootRotation);
            case LimbPart.LegRight: return new Vector3(0, 0, neutralPose.rightFootRotation);
            default: return Vector3.zero;
        }
    }

    private void SetNeutralPosePartTransform(LimbPart limb, Vector3 pos, Vector3 rot)
    {
        switch (limb)
        {
            case LimbPart.Head:
                neutralPose.headPosition = pos;
                neutralPose.headRotation = rot;
                break;
            case LimbPart.LeftEye:
                neutralPose.leftEyePosition = pos;
                neutralPose.leftEyeRotation = rot;
                break;
            case LimbPart.RightEye:
                neutralPose.rightEyePosition = pos;
                neutralPose.rightEyeRotation = rot;
                break;
            case LimbPart.Shirt:
                neutralPose.shirtPosition = pos;
                neutralPose.shirtRotation = rot;
                break;
            case LimbPart.Trousers:
                neutralPose.trousersPosition = pos;
                neutralPose.trousersRotation = rot;
                break;
            case LimbPart.ArmLeft:
                neutralPose.leftHandPosition = pos;
                neutralPose.leftHandRotation = rot.z;
                break;
            case LimbPart.ArmRight:
                neutralPose.rightHandPosition = pos;
                neutralPose.rightHandRotation = rot.z;
                break;
            case LimbPart.LegLeft:
                neutralPose.leftFootPosition = pos;
                neutralPose.leftFootRotation = rot.z;
                break;
            case LimbPart.LegRight:
                neutralPose.rightFootPosition = pos;
                neutralPose.rightFootRotation = rot.z;
                break;
        }
    }

    private void ApplyMirrorNeutralPose(LimbPart limb, Vector3 pos, Vector3 rot)
    {
        Vector3 mirroredPosition = new Vector3(-pos.x, pos.y, pos.z);
        Vector3 mirroredRotation = new Vector3(rot.x, rot.y, -rot.z);

        switch (limb)
        {
            case LimbPart.ArmLeft:
                SetNeutralPosePartTransform(LimbPart.ArmRight, mirroredPosition, mirroredRotation);
                break;
            case LimbPart.ArmRight:
                SetNeutralPosePartTransform(LimbPart.ArmLeft, mirroredPosition, mirroredRotation);
                break;
            case LimbPart.LegLeft:
                SetNeutralPosePartTransform(LimbPart.LegRight, mirroredPosition, mirroredRotation);
                break;
            case LimbPart.LegRight:
                SetNeutralPosePartTransform(LimbPart.LegLeft, mirroredPosition, mirroredRotation);
                break;
            case LimbPart.LeftEye:
                SetNeutralPosePartTransform(LimbPart.RightEye, mirroredPosition, mirroredRotation);
                break;
            case LimbPart.RightEye:
                SetNeutralPosePartTransform(LimbPart.LeftEye, mirroredPosition, mirroredRotation);
                break;
        }
    }

    private GameObject GetLimbGameObject(LimbPart limb)
    {
        if (appearance == null) return null;

        switch (limb)
        {
            case LimbPart.Head: return appearance.gO_Head;
            case LimbPart.LeftEye: return appearance.gO_EyeLeft;
            case LimbPart.RightEye: return appearance.gO_EyeRight;
            case LimbPart.Shirt: return appearance.gO_Torso_Shirt;
            case LimbPart.Trousers: return appearance.gO_Trousers;
            case LimbPart.ArmLeft: return appearance.gO_ArmLeft;
            case LimbPart.ArmRight: return appearance.gO_ArmRight;
            case LimbPart.LegLeft: return appearance.gO_LegLeft;
            case LimbPart.LegRight: return appearance.gO_LegRight;
            default: return null;
        }
    }

    private float SampleRotation(AnimationData.LimbData limbData, float time)
    {
        return Mathf.LerpAngle(limbData.GetMinRotation().eulerAngles.z, limbData.GetMaxRotation().eulerAngles.z, time);
    }

    private Vector3 SamplePosition(AnimationData.LimbData limbData, float time)
    {
        return Vector3.Lerp(limbData.GetForwardPosition(), limbData.GetBackwardPosition(), time);
    }

    private AnimationData BuildAnimationData()
    {
        if (selectedCharacterConfig != null)
        {
            return new AnimationData(selectedCharacterConfig);
        }

        if (selectedAnimationConfig != null)
        {
            if (selectedAnimationConfig.HandConfig == null)
                selectedAnimationConfig.HandConfig = new LimbConfig();
            if (selectedAnimationConfig.FootConfig == null)
                selectedAnimationConfig.FootConfig = new LimbConfig();

            return new AnimationData(selectedAnimationConfig);
        }

        return null;
    }

    private void InitializeForEditor()
    {
        if (player == null) return;

        if (!player.gameObject.activeSelf)
            player.gameObject.SetActive(true);

        var body = player.transform.Find("Body");
        if (body != null && !body.gameObject.activeSelf)
            body.gameObject.SetActive(true);

        appearance = ResolveAppearance(player);
        if (appearance == null) return;

        AutoAssignAppearanceReferences(appearance);
        EnsureDefaultAppearance();

        try
        {
            appearance.showAll();
            appearance.SetPose(MapStateToPose(selectedState));
        }
        catch
        {
            // If setup is still incomplete, the validation UI below is the next stop.
        }

        EditorUtility.SetDirty(player);
        EditorUtility.SetDirty(appearance);
    }

    private void AutoAssignAppearanceReferences(Person_Apearance targetAppearance)
    {
        if (targetAppearance == null) return;

        var fields = typeof(Person_Apearance).GetFields(BindingFlags.Instance | BindingFlags.Public);
        bool changed = false;

        for (int i = 0; i < fields.Length; i++)
        {
            FieldInfo field = fields[i];
            if (field.FieldType != typeof(GameObject) || !field.Name.StartsWith("gO_"))
                continue;

            if (field.GetValue(targetAppearance) != null)
                continue;

            string fieldToken = field.Name.Substring(3);
            GameObject match = FindBestChildMatch(targetAppearance.transform, fieldToken);
            if (match != null)
            {
                field.SetValue(targetAppearance, match);
                changed = true;
            }
        }

        if (changed)
            EditorUtility.SetDirty(targetAppearance);
    }

    private GameObject FindBestChildMatch(Transform root, string token)
    {
        List<string> aliasTokens = BuildAliasTokens(token);
        Transform[] children = root.GetComponentsInChildren<Transform>(true);
        Transform best = null;
        int bestScore = int.MinValue;

        for (int i = 0; i < children.Length; i++)
        {
            string childName = NormalizeName(children[i].name);
            int score = int.MinValue;

            for (int aliasIndex = 0; aliasIndex < aliasTokens.Count; aliasIndex++)
            {
                score = Mathf.Max(score, GetNameMatchScore(aliasTokens[aliasIndex], childName));
            }

            if (score > bestScore)
            {
                bestScore = score;
                best = children[i];
            }
        }

        return bestScore >= 100 && best != null ? best.gameObject : null;
    }

    private int GetNameMatchScore(string token, string candidate)
    {
        if (token == candidate) return 1000;

        int score = 0;
        string[] parts = token.Split('_');
        for (int i = 0; i < parts.Length; i++)
        {
            if (string.IsNullOrEmpty(parts[i])) continue;
            if (candidate.Contains(parts[i])) score += 100;
        }

        if (candidate.Contains(token)) score += 300;
        if (token.Contains(candidate)) score += 50;

        return score;
    }

    private List<string> BuildAliasTokens(string token)
    {
        var aliases = new List<string>();
        AddAlias(aliases, token);

        string normalized = NormalizeName(token);
        AddAlias(aliases, normalized);

        switch (normalized)
        {
            case "torsoshirt":
                AddAlias(aliases, "shirt");
                AddAlias(aliases, "torso");
                AddAlias(aliases, "top");
                AddAlias(aliases, "body");
                AddAlias(aliases, "chest");
                AddAlias(aliases, "clothes");
                break;
            case "trousers":
                AddAlias(aliases, "pants");
                AddAlias(aliases, "shorts");
                AddAlias(aliases, "trouser");
                AddAlias(aliases, "bottom");
                AddAlias(aliases, "hips");
                AddAlias(aliases, "pelvis");
                break;
            case "armleft":
                AddAlias(aliases, "leftarm");
                AddAlias(aliases, "arml");
                AddAlias(aliases, "larm");
                break;
            case "armright":
                AddAlias(aliases, "rightarm");
                AddAlias(aliases, "armr");
                AddAlias(aliases, "rarm");
                break;
            case "legleft":
                AddAlias(aliases, "leftleg");
                AddAlias(aliases, "legl");
                AddAlias(aliases, "lleg");
                break;
            case "legright":
                AddAlias(aliases, "rightleg");
                AddAlias(aliases, "legr");
                AddAlias(aliases, "rleg");
                break;
            case "handleft":
                AddAlias(aliases, "lefthand");
                AddAlias(aliases, "handl");
                AddAlias(aliases, "lhand");
                break;
            case "handright":
                AddAlias(aliases, "righthand");
                AddAlias(aliases, "handr");
                AddAlias(aliases, "rhand");
                break;
            case "feetleft":
                AddAlias(aliases, "leftfoot");
                AddAlias(aliases, "footleft");
                AddAlias(aliases, "footl");
                AddAlias(aliases, "lfoot");
                AddAlias(aliases, "feetl");
                break;
            case "feetright":
                AddAlias(aliases, "rightfoot");
                AddAlias(aliases, "footright");
                AddAlias(aliases, "footr");
                AddAlias(aliases, "rfoot");
                AddAlias(aliases, "feetr");
                break;
            case "shoeleft":
                AddAlias(aliases, "leftshoe");
                AddAlias(aliases, "shoel");
                AddAlias(aliases, "lshoe");
                break;
            case "shoeright":
                AddAlias(aliases, "rightshoe");
                AddAlias(aliases, "shoer");
                AddAlias(aliases, "rshoe");
                break;
            case "eyeleft":
                AddAlias(aliases, "lefteye");
                AddAlias(aliases, "eyel");
                AddAlias(aliases, "leye");
                break;
            case "eyeright":
                AddAlias(aliases, "righteye");
                AddAlias(aliases, "eyer");
                AddAlias(aliases, "reye");
                break;
            case "earleft":
                AddAlias(aliases, "leftear");
                AddAlias(aliases, "earl");
                AddAlias(aliases, "lear");
                break;
            case "earright":
                AddAlias(aliases, "rightear");
                AddAlias(aliases, "earr");
                AddAlias(aliases, "rear");
                break;
        }

        return aliases;
    }

    private void AddAlias(List<string> aliases, string alias)
    {
        string normalized = NormalizeName(alias);
        if (!string.IsNullOrEmpty(normalized) && !aliases.Contains(normalized))
        {
            aliases.Add(normalized);
        }
    }

    private string NormalizeName(string value)
    {
        return value
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .Replace("_", string.Empty)
            .ToLowerInvariant();
    }

    private List<string> GetMissingAppearanceReferences(Person_Apearance targetAppearance)
    {
        var missing = new List<string>();
        if (targetAppearance == null)
        {
            return missing;
        }

        var fields = typeof(Person_Apearance).GetFields(BindingFlags.Instance | BindingFlags.Public);
        for (int i = 0; i < fields.Length; i++)
        {
            FieldInfo field = fields[i];
            if (field.FieldType != typeof(GameObject) || !field.Name.StartsWith("gO_"))
            {
                continue;
            }

            if (field.GetValue(targetAppearance) == null)
            {
                missing.Add(field.Name);
            }
        }

        return missing;
    }

    private Pose MapStateToPose(PlayerController.PlayerState state)
    {
        switch (state)
        {
            case PlayerController.PlayerState.Waiting: return Pose.Standing;
            case PlayerController.PlayerState.Walking: return Pose.Walking;
            case PlayerController.PlayerState.Running: return Pose.Running;
            case PlayerController.PlayerState.Ducking: return Pose.Ducking;
            case PlayerController.PlayerState.Crawling: return Pose.Crawling;
            case PlayerController.PlayerState.Climbing: return Pose.Climbing;
            case PlayerController.PlayerState.Airborne:
            case PlayerController.PlayerState.Flying: return Pose.Jumping;
            case PlayerController.PlayerState.Recovering: return Pose.Hurting;
            case PlayerController.PlayerState.Grabbing: return Pose.Grabing;
            default: return Pose.Standing;
        }
    }

    private void UpdateSelectedConfig()
    {
        if (appearance == null)
        {
            selectedAnimationConfig = null;
            selectedCharacterConfig = null;
            return;
        }

        selectedAnimationConfig = null;
        selectedCharacterConfig = null;

        switch (selectedState)
        {
            case PlayerController.PlayerState.Waiting:
            case PlayerController.PlayerState.Ducking:
            case PlayerController.PlayerState.Recovering:
            case PlayerController.PlayerState.Grabbing:
                selectedAnimationConfig = appearance.waitingAnimationConfig;
                break;
            case PlayerController.PlayerState.Walking:
                selectedCharacterConfig = appearance.walkingAnimationConfig;
                break;
            case PlayerController.PlayerState.Running:
                selectedCharacterConfig = appearance.runningAnimationConfig;
                break;
            case PlayerController.PlayerState.Crawling:
                selectedCharacterConfig = appearance.crawlingAnimationConfig;
                break;
            case PlayerController.PlayerState.Climbing:
                selectedCharacterConfig = appearance.climbingAnimationConfig;
                break;
            case PlayerController.PlayerState.Airborne:
            case PlayerController.PlayerState.Flying:
                selectedCharacterConfig = appearance.flyingAnimationConfig;
                break;
        }
    }

    private void EnsureDefaultAppearance()
    {
        if (appearance == null || appearance.apearance == null || appearance.apearance.Length == 0)
            return;

        int safeIndex = Mathf.Clamp(DefaultPersonIndex, 0, appearance.apearance.Length - 1);
        if (appearance.CurrentPerson != safeIndex)
        {
            appearance.setPerson(safeIndex);
            EditorUtility.SetDirty(appearance);
        }
    }

    private void SaveSelectedConfig()
    {
        if (selectedCharacterConfig != null)
            EditorUtility.SetDirty(selectedCharacterConfig);
        if (appearance != null)
            EditorUtility.SetDirty(appearance);
        
        AssetDatabase.SaveAssets();
    }

    private Person_Apearance.PoseData GetPoseDataForState(PlayerController.PlayerState state)
    {
        if (appearance == null)
            return default(Person_Apearance.PoseData);

        switch (state)
        {
            case PlayerController.PlayerState.Waiting: return appearance.standingPose;
            case PlayerController.PlayerState.Walking: return appearance.walkingPose;
            case PlayerController.PlayerState.Running: return appearance.runningPose;
            case PlayerController.PlayerState.Ducking: return appearance.duckingPose;
            case PlayerController.PlayerState.Crawling: return appearance.crawlingPose;
            case PlayerController.PlayerState.Climbing: return appearance.climbingPose;
            case PlayerController.PlayerState.Airborne:
            case PlayerController.PlayerState.Flying: return appearance.jumpingPose;
            case PlayerController.PlayerState.Recovering: return appearance.hurtingPose;
            case PlayerController.PlayerState.Grabbing: return appearance.grabingPose;
            default: return appearance.standingPose;
        }
    }

    private void SetPoseDataForState(PlayerController.PlayerState state, Person_Apearance.PoseData data)
    {
        if (appearance == null) return;

        switch (state)
        {
            case PlayerController.PlayerState.Waiting:
                appearance.standingPose = data;
                break;
            case PlayerController.PlayerState.Walking:
                appearance.walkingPose = data;
                break;
            case PlayerController.PlayerState.Running:
                appearance.runningPose = data;
                break;
            case PlayerController.PlayerState.Ducking:
                appearance.duckingPose = data;
                break;
            case PlayerController.PlayerState.Crawling:
                appearance.crawlingPose = data;
                break;
            case PlayerController.PlayerState.Climbing:
                appearance.climbingPose = data;
                break;
            case PlayerController.PlayerState.Airborne:
            case PlayerController.PlayerState.Flying:
                appearance.jumpingPose = data;
                break;
            case PlayerController.PlayerState.Recovering:
                appearance.hurtingPose = data;
                break;
            case PlayerController.PlayerState.Grabbing:
                appearance.grabingPose = data;
                break;
            default:
                appearance.standingPose = data;
                break;
        }

        EditorUtility.SetDirty(appearance);
    }
}
#endif
