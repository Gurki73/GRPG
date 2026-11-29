using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System;
using Codice.Client.BaseCommands;

public class EnemyEditorWindow : EditorWindow
{
    private bool isDarkOnly = false;
    private Location Country;
    private enum NorthAmerica { canada, usa, greenland, middleAmerica }
    private enum SouthAmerica { amazonia, anden, orrinoco, patagonia }
    private enum Africa { centralAfrica, eastAfrica, madagascar, northAfrica, southAfrica, westAfrica }
    private enum Europe { centralEurope, eastEurope, greatBritan, southEurope, westEurope, caspian }
    private enum Asia { eastAsia, india, caucasus, nearEast, indochina }
    private enum Oceania { tropicalIsland, australia, melanesia }

    private NorthAmerica[] northAmerica;
    private SouthAmerica[] southAmerica;
    private Africa[] africa;
    private Europe[] europe;
    private Asia[] asia;
    private Oceania[] oceania;
    private EnemyStateData selectedStateData;
    private string newEnemyName = "";
    private string currentEnemyName = "";

    private bool showIdleState = true;
    private bool showMoveState = false;
    private bool showPatrolState = false;
    private bool showAttackState = false;
    private bool showPrepareState = false;
    private bool showVanishState = false;

    public bool SpawnOnGround;
    public bool SpawnOnTopGround;
    public bool SpawnOnBothGrounds;
    public bool SpawnOnPlatform;
    public bool SpawnOnSky;
    public bool SpawnOnDungeon;
    public bool SpawnOnCaveEntrance;
    public bool SpawnOnMidAir;

    public int level;
    public EnemyCollector collector;
    public Location location;
    public Weather weather;
    public bool darkOnly;
    public bool isTinted;

    // Colors
    private Color headerColor = new Color(0.2f, 0.2f, 0.2f);
    private Color generalRowColor = new Color(0.3f, 0.3f, 0.3f);
    private Color statesRowColor = new Color(0.4f, 0.4f, 0.4f);
    private Color backgroundColor = new Color(0.2f, 0.2f, 0.2f);
    private Color defaultColor = new Color(0.5f, 0.5f, 0.5f);

    private Texture2D headerTexture;
    private Texture2D generalRowTexture;
    private Texture2D statesRowTexture;

    [MenuItem("Tools/Enemy/Enemy Editor")]
    public static void ShowWindow()
    {
        GetWindow<EnemyEditorWindow>("Enemy Editor");
    }

    private void OnEnable()
    {
        // Initialize textures
        headerTexture = CreateTexture(1, 1, headerColor);
        generalRowTexture = CreateTexture(1, 1, generalRowColor);
        statesRowTexture = CreateTexture(1, 1, statesRowColor);
    }

    private void OnGUI()
    {
        float windowWidth = position.width;
        float windowHeight = position.height;
        float headerHeight = 40f;
        float nameHeight = 40f;
        float generalRowHeight = 150f;
        float statesRowHeight = windowHeight - generalRowHeight - headerHeight - nameHeight;
        float stateRowStart = headerHeight + generalRowHeight + nameHeight;

        DrawSection(new Rect(0, 0, windowWidth, headerHeight), headerTexture, DrawHeaderRow);

        DrawSection(new Rect(0 * windowWidth / 4f, headerHeight, windowWidth / 4f, generalRowHeight), generalRowTexture, showStateSelector);
        DrawSection(new Rect(1 * windowWidth / 4f, headerHeight, windowWidth / 4f, generalRowHeight), statesRowTexture, DisplayNarrativeData);
        DrawSection(new Rect(2 * windowWidth / 4f, headerHeight, windowWidth / 4f, generalRowHeight), generalRowTexture, DisplaySpawnData);
        DrawSection(new Rect(3 * windowWidth / 4f, headerHeight, windowWidth / 4f, generalRowHeight), statesRowTexture, DisplayAppearanceData);

        DrawSection(new Rect(0, generalRowHeight + headerHeight, windowWidth, nameHeight), headerTexture, DrawEnemyName);

        DrawSection(new Rect(0 * windowWidth / 6, stateRowStart, windowWidth / 6, statesRowHeight), statesRowTexture, ShowIdleState);
        DrawSection(new Rect(1 * windowWidth / 6, stateRowStart, windowWidth / 6, statesRowHeight), generalRowTexture, ShowMoveState);
        DrawSection(new Rect(2 * windowWidth / 6, stateRowStart, windowWidth / 6, statesRowHeight), statesRowTexture, ShowPrepareState);
        DrawSection(new Rect(3 * windowWidth / 6, stateRowStart, windowWidth / 6, statesRowHeight), generalRowTexture, ShowAttackState);
        DrawSection(new Rect(4 * windowWidth / 6, stateRowStart, windowWidth / 6, statesRowHeight), statesRowTexture, ShowPatrolState);
        DrawSection(new Rect(5 * windowWidth / 6, stateRowStart, windowWidth / 6, statesRowHeight), generalRowTexture, ShowVanishState);

        GUILayout.FlexibleSpace(); // To add space at the bottom
    }

    private void DrawSection(Rect area, Texture2D backgroundTexture, Action drawContent)
    {
        GUI.DrawTexture(area, backgroundTexture);
        GUILayout.BeginArea(area);
        drawContent();
        GUILayout.EndArea();
    }

    private Texture2D CreateTexture(int width, int height, Color color)
    {
        Texture2D texture = new Texture2D(width, height);
        for (int y = 0; y < texture.height; y++)
        {
            for (int x = 0; x < texture.width; x++)
            {
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();
        return texture;
    }

    private void DrawEnemyName()
    {
        EditorGUILayout.Space();

        GUIStyle centeredLabelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };

        if (!string.IsNullOrEmpty(currentEnemyName))
        {
            GUILayout.Label(currentEnemyName, centeredLabelStyle, GUILayout.ExpandWidth(true));
        }
        else
        {
            GUILayout.Label("No enemy selected", centeredLabelStyle, GUILayout.ExpandWidth(true));
        }
    }


    private void DrawHeaderRow()
    {
        EditorGUILayout.Space();
        GUILayout.BeginHorizontal();
        GUILayout.Label("Enemy Editor", EditorStyles.boldLabel);

        newEnemyName = EditorGUILayout.TextField("New Enemy Name:", newEnemyName);

        if (GUILayout.Button("Create New Enemy"))
        {
            if (!IsEnemyNameValid(newEnemyName))
            {
                EditorUtility.DisplayDialog("Invalid Input", "Enemy name cannot be empty.", "OK");
                return;
            }

            if (CheckIfEnemyAlreadyExists(newEnemyName))
            {
                EditorUtility.DisplayDialog("Duplicate Enemy", "An enemy with this name already exists.", "OK");
                return;
            }

            selectedStateData = CreateNewEnemy(newEnemyName);
            newEnemyName = string.Empty;
            ResetStateToggles();
        }

        EnemyStateData previousSelectedStateData = selectedStateData;
        selectedStateData = (EnemyStateData)EditorGUILayout.ObjectField("Selected State Data", selectedStateData, typeof(EnemyStateData), false);

        if (selectedStateData != previousSelectedStateData)
        {
            currentEnemyName = selectedStateData.name;

            Repaint();
        }


        if (GUILayout.Button("Update"))
        {
            RefreshStates();
        }
        GUILayout.EndHorizontal();
    }

    private void DrawGeneralDataColumn(string title, Action drawContent)
    {
        GUILayout.BeginVertical();
        GUILayout.Label(title, EditorStyles.boldLabel);
        drawContent();
        GUILayout.EndVertical();
    }

    private void DrawStatesRow()
    {
        var activeStates = new List<string>();
        if (showIdleState) activeStates.Add("Idle");
        if (showMoveState) activeStates.Add("Move");
        if (showPatrolState) activeStates.Add("Patrol");
        if (showAttackState) activeStates.Add("Attack");
        if (showPrepareState) activeStates.Add("Prepare");
        if (showVanishState) activeStates.Add("Vanish");

        int columnCount = activeStates.Count;
        if (columnCount == 0) return;

        float columnWidth = position.width / columnCount;

        GUILayout.BeginHorizontal();
        foreach (var state in activeStates)
        {
            GUILayout.BeginVertical(GUILayout.Width(columnWidth));
            GUILayout.Label(state, EditorStyles.boldLabel);
            ScriptableObject stateData = LoadStateDataForState(state);
            DrawStateFields(stateData);
            GUILayout.EndVertical();
        }
        GUILayout.EndHorizontal();
    }

    private void DisplayNarrativeData()
    {
        if (selectedStateData != null)
        {
            EditorGUILayout.BeginVertical();
            
            isDarkOnly = EditorGUILayout.Toggle("Darkm only", isDarkOnly);

            Country = (Location)EditorGUILayout.ObjectField("Single Country", Country, typeof(Location), false);
            if ( Country == null)
            {
              GUILayout.Label( "regions here");
            }


            EditorGUILayout.EndVertical();
        }
        else
        {
            GUILayout.Label("   Narrative Data", EditorStyles.boldLabel);
        }
    }

    private void showStateSelector()
    {
        if ( selectedStateData == null)
        {
            GUILayout.Label("   State data ");
            return;
        }
        showIdleState = EditorGUILayout.Toggle("   Idle", showIdleState);
        showMoveState = EditorGUILayout.Toggle("   Move", showMoveState);
        showPatrolState = EditorGUILayout.Toggle("   Patrol", showPatrolState);
        showAttackState = EditorGUILayout.Toggle("   Attack", showAttackState);
        showPrepareState = EditorGUILayout.Toggle("   Prepare", showPrepareState);
        showVanishState = EditorGUILayout.Toggle("   Vanish", showVanishState);
    }


    private void DisplayAppearanceData()
    {
        if (selectedStateData == null)
        {
            GUILayout.Label("   Appearance");
        }
        else
        {
            SerializedObject serializedObject = new SerializedObject(selectedStateData);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("enemyColor"), new GUIContent("Enemy Color"));
            serializedObject.ApplyModifiedProperties();
        }
    }

    private void DisplaySpawnData()
    {
        if (selectedStateData != null)
        {
            EditorGUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            SpawnOnCaveEntrance = EditorGUILayout.Toggle("   Entrance", SpawnOnCaveEntrance);
            collector = (EnemyCollector)EditorGUILayout.EnumPopup("Select Collector", collector);
            GUILayout.EndHorizontal();
            SpawnOnDungeon = EditorGUILayout.Toggle("   Dungeon", SpawnOnDungeon);
            SpawnOnGround = EditorGUILayout.Toggle("   Ground", SpawnOnGround);
            SpawnOnTopGround = EditorGUILayout.Toggle("   Hill", SpawnOnTopGround);
            SpawnOnMidAir = EditorGUILayout.Toggle("   Air", SpawnOnMidAir);
            SpawnOnPlatform = EditorGUILayout.Toggle("   Platform", SpawnOnPlatform);
            SpawnOnSky = EditorGUILayout.Toggle("   Sky", SpawnOnSky);
            EditorGUILayout.EndVertical();
        }
        else
        {
            GUILayout.Label("   Spawn Point Data", EditorStyles.boldLabel);
        }
    }

    private void showStateSelector(float labelWidth, float checkboxWidth, float spacing)
    {
        EditorGUILayout.EndHorizontal();
        GUILayout.Label("Spawn Point Environment", EditorStyles.boldLabel);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(25);
        DrawHorizontalLine();
        EditorGUILayout.BeginHorizontal();

        showIdleState = EditorGUILayout.Toggle(showIdleState, GUILayout.Width(checkboxWidth));
        GUILayout.Label("Idle State", GUILayout.Width(labelWidth));
        GUILayout.Space(spacing);

        showMoveState = EditorGUILayout.Toggle(showMoveState, GUILayout.Width(checkboxWidth));
        GUILayout.Label("Move State", GUILayout.Width(labelWidth));
        GUILayout.Space(spacing);

        showPatrolState = EditorGUILayout.Toggle(showPatrolState, GUILayout.Width(checkboxWidth));
        GUILayout.Label("Patrol State", GUILayout.Width(labelWidth));
        GUILayout.Space(spacing);

        showAttackState = EditorGUILayout.Toggle(showAttackState, GUILayout.Width(checkboxWidth));
        GUILayout.Label("Attack State", GUILayout.Width(labelWidth));
        GUILayout.Space(spacing);

        showPrepareState = EditorGUILayout.Toggle(showPrepareState, GUILayout.Width(checkboxWidth));
        GUILayout.Label("Prepare State", GUILayout.Width(labelWidth));
        GUILayout.Space(spacing);

        showVanishState = EditorGUILayout.Toggle(showVanishState, GUILayout.Width(checkboxWidth));
        GUILayout.Label("Vanish State", GUILayout.Width(labelWidth));
        GUILayout.Space(spacing);
        GUILayout.Space(spacing);
    }

    private void DrawStateColumns()
    {
        var activeStates = new List<string>();
        if (showIdleState) activeStates.Add("Idle");
        if (showMoveState) activeStates.Add("Move");
        if (showPatrolState) activeStates.Add("Patrol");
        if (showAttackState) activeStates.Add("Attack");
        if (showPrepareState) activeStates.Add("Prepare");
        if (showVanishState) activeStates.Add("Vanish");

        int columnCount = activeStates.Count;
        if (columnCount == 0) return;

        EditorGUILayout.BeginHorizontal();
        float columnWidth = position.width / columnCount;
        foreach (var state in activeStates)
        {
            GUILayout.Label(state, EditorStyles.boldLabel, GUILayout.Width(columnWidth));
        }
        EditorGUILayout.EndHorizontal();

        // Draw the state data in columns
        EditorGUILayout.BeginHorizontal();
        foreach (var state in activeStates)
        {
            GUILayout.BeginVertical(GUILayout.Width(columnWidth));

            ScriptableObject stateData = LoadStateDataForState(state);

            DrawStateFields(stateData);

            GUILayout.EndVertical();
        }
        EditorGUILayout.EndHorizontal();
    }


    private ScriptableObject LoadStateDataForState(string stateName)
    {
        if (selectedStateData == null) return null;

        var stateDataTypes = new Dictionary<string, Tuple<string, Type>>
    {
        { "Idle", new Tuple<string, Type>(EnemyStateAssetPaths.IdleStateDataFolder, typeof(IdleStateData)) },
        { "Move", new Tuple<string, Type>(EnemyStateAssetPaths.MoveStateDataFolder, typeof(MoveStateData)) },
        { "Patrol", new Tuple<string, Type>(EnemyStateAssetPaths.PatrolStateDataFolder, typeof(PatrolStateData)) },
        { "Attack", new Tuple<string, Type>(EnemyStateAssetPaths.AttackStateDataFolder, typeof(AttackStateData)) },
        { "Prepare", new Tuple<string, Type>(EnemyStateAssetPaths.PrepareStateDataFolder, typeof(PrepareStateData)) },
        { "Vanish", new Tuple<string, Type>(EnemyStateAssetPaths.VanishStateDataFolder, typeof(VanishStateData)) }
    };

        if (stateDataTypes.TryGetValue(stateName, out var stateDataType))
        {
            string assetName = $"enemy_{currentEnemyName}_{stateName}State.asset";
            string folderPath = stateDataType.Item1;
            string fullPath = folderPath + assetName;

            ScriptableObject stateData = AssetDatabase.LoadAssetAtPath<ScriptableObject>(fullPath);

            return stateData;
        }

        return null;
    }


    private void RefreshStates()
    {
        if (!IsEnemyNameValid(currentEnemyName))
        {
            EditorUtility.DisplayDialog("Invalid Input", "Enemy name is empty or whitespace.", "OK");
            return;
        }

        var stateDataTypes = new Dictionary<string, Tuple<string, Type>>
    {
        { "Idle", new Tuple<string, Type>(EnemyStateAssetPaths.IdleStateDataFolder, typeof(IdleStateData)) },
        { "Move", new Tuple<string, Type>(EnemyStateAssetPaths.MoveStateDataFolder, typeof(MoveStateData)) },
        { "Patrol", new Tuple<string, Type>(EnemyStateAssetPaths.PatrolStateDataFolder, typeof(PatrolStateData)) },
        { "Attack", new Tuple<string, Type>(EnemyStateAssetPaths.AttackStateDataFolder, typeof(AttackStateData)) },
        { "Prepare", new Tuple<string, Type>(EnemyStateAssetPaths.PrepareStateDataFolder, typeof(PrepareStateData)) },
        { "Vanish", new Tuple<string, Type>(EnemyStateAssetPaths.VanishStateDataFolder, typeof(VanishStateData)) }
    };

        foreach (var state in stateDataTypes)
        {
            bool showState = false;
            switch (state.Key)
            {
                case "Idle": showState = showIdleState; break;
                case "Move": showState = showMoveState; break;
                case "Patrol": showState = showPatrolState; break;
                case "Attack": showState = showAttackState; break;
                case "Prepare": showState = showPrepareState; break;
                case "Vanish": showState = showVanishState; break;
            }

            if (showState)
            {
                string assetName = $"enemy_{currentEnemyName}_{state.Key}State.asset";
                string path = $"{state.Value.Item1}{assetName}";
                var stateData = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);

                if (stateData == null)
                {
                    CreateStateAsset(path, state.Key);
                }
            }
        }
    }

    private bool CheckIfStateAssetExists(string path)
    {
        bool result = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path) != null;
        return result;
    }

    // private bool CheckIfEnemyAlreadyExists(string enemyName)
    // {
    //     string path = EnemyStateAssetPaths.GetEnemyAssetPath(enemyName);
    //     return AssetDatabase.LoadAssetAtPath<EnemyStateData>(path) != null;
    // }

    private void CreateStateAsset(string path, string assetType)
    {
        string fullPath = $"{path}";
        ScriptableObject asset = null;

        if (!CheckIfStateAssetExists(fullPath))
        {
            switch (assetType)
            {
                case "Idle":
                    asset = ScriptableObject.CreateInstance<IdleStateData>();
                    break;
                case "Move":
                    asset = ScriptableObject.CreateInstance<MoveStateData>();
                    break;
                case "Patrol":
                    asset = ScriptableObject.CreateInstance<PatrolStateData>();
                    break;
                case "Attack":
                    asset = ScriptableObject.CreateInstance<AttackStateData>();
                    break;
                case "Prepare":
                    asset = ScriptableObject.CreateInstance<PrepareStateData>();
                    break;
                case "Vanish":
                    asset = ScriptableObject.CreateInstance<VanishStateData>();
                    break;
                default:
                    return;
            }

            AssetDatabase.CreateAsset(asset, fullPath);
            AssetDatabase.SaveAssets();

            AssetDatabase.Refresh();
        }
        else
        {
            asset = Resources.Load<ScriptableObject>(fullPath);
        }

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
    }

    private void DisplayStateData(EnemyStateData stateData)
    {
        if (stateData == null) return;

        EditorGUILayout.BeginVertical();

        EditorGUILayout.EndVertical();
    }

    private void ShowIdleState()
    {
        if ( selectedStateData == null )
        {
            GUILayout.Label("   Idle Stae ");
            return;
        }
        ScriptableObject scriptableObject = LoadStateDataForState("Idle");
        SerializedObject serializedObject = new SerializedObject(scriptableObject);

        if (serializedObject == null)
        {
            GUILayout.Label(" No Idle State ");
            return;
        }

        SerializedProperty hasRigidBody = serializedObject.FindProperty("hasRigidBody");
        SerializedProperty triggeredBy = serializedObject.FindProperty("TriggerdBy");
        SerializedProperty triggeredState = serializedObject.FindProperty("TriggeredState");
        SerializedProperty collider = serializedObject.FindProperty("Collider");
        SerializedProperty animation = serializedObject.FindProperty("Animation");

        serializedObject.Update();
        EditorGUILayout.PropertyField(hasRigidBody);
        EditorGUILayout.PropertyField(triggeredBy, true);
        EditorGUILayout.PropertyField(triggeredState, true);
        EditorGUILayout.PropertyField(collider);
        EditorGUILayout.PropertyField(animation);
        serializedObject.ApplyModifiedProperties();
    }

    private void ShowMoveState()
    {
        if ( selectedStateData == null )
        {
            GUILayout.Label("   Move Stae ");
            return;
        }
        ScriptableObject scriptableObject = LoadStateDataForState("Move");
        SerializedObject serializedObject = new SerializedObject(scriptableObject);

        if (serializedObject == null)
        {
            GUILayout.Label(" No Move State ");
            return;
        }

        EditorGUILayout.LabelField("Move State Data", EditorStyles.boldLabel);
        SerializedProperty direction = serializedObject.FindProperty("direction");
        SerializedProperty sinusOverlay = serializedObject.FindProperty("sinusOverlay");
        SerializedProperty speed = serializedObject.FindProperty("speed");
        SerializedProperty hasRigidBodyMove = serializedObject.FindProperty("hasRigidBody");
        SerializedProperty moves = serializedObject.FindProperty("Moves");
        SerializedProperty triggerdByMove = serializedObject.FindProperty("TriggerdBy");
        SerializedProperty triggeredStateMove = serializedObject.FindProperty("TriggeredState");
        SerializedProperty colliderMove = serializedObject.FindProperty("Collider");
        SerializedProperty animationMove = serializedObject.FindProperty("Animation");

        serializedObject.Update();
        GUILayout.BeginVertical();
        EditorGUILayout.PropertyField(direction);
        EditorGUILayout.PropertyField(sinusOverlay);
        EditorGUILayout.PropertyField(speed);
        EditorGUILayout.PropertyField(hasRigidBodyMove);
        EditorGUILayout.PropertyField(moves);
        EditorGUILayout.PropertyField(triggerdByMove, true);
        EditorGUILayout.PropertyField(triggeredStateMove, true);
        EditorGUILayout.PropertyField(colliderMove);
        EditorGUILayout.PropertyField(animationMove);
        GUILayout.EndVertical();
        serializedObject.ApplyModifiedProperties();
    }

    private void ShowPatrolState()
    {
        if ( selectedStateData == null )
        {
            GUILayout.Label("   Patrol Stae ");
            return;
        }
        ScriptableObject scriptableObject = LoadStateDataForState("Patrol");
        SerializedObject serializedObject = new SerializedObject(scriptableObject);

        if (serializedObject == null)
        {
            GUILayout.Label(" No Patrol State ");
            return;
        }

        EditorGUILayout.LabelField("Patol State Data", EditorStyles.boldLabel);
    }
    private void ShowAttackState()
    {
        if ( selectedStateData == null )
        {
            GUILayout.Label("   Attack Stae ");
            return;
        }
        ScriptableObject scriptableObject = LoadStateDataForState("Attack");
        SerializedObject serializedObject = new SerializedObject(scriptableObject);

        if (serializedObject == null)
        {
            GUILayout.Label(" No Attack State ");
            return;
        }

        EditorGUILayout.LabelField("Attack State Data", EditorStyles.boldLabel);
    }
    private void ShowPrepareState()
    {
        if ( selectedStateData == null )
        {
            GUILayout.Label("   Prepare Stae ");
            return;
        }
        ScriptableObject scriptableObject = LoadStateDataForState("Prepare");
        SerializedObject serializedObject = new SerializedObject(scriptableObject);

        if (serializedObject == null)
        {
            GUILayout.Label(" No Prepare State ");
            return;
        }

        EditorGUILayout.LabelField("Prepare State Data", EditorStyles.boldLabel);
    }
    private void ShowVanishState()
    {
        if ( selectedStateData == null )
        {
            GUILayout.Label("   Vanish Stae ");
            return;
        }

        ScriptableObject scriptableObject = LoadStateDataForState("Vanish");
        SerializedObject serializedObject = new SerializedObject(scriptableObject);

        if (serializedObject == null)
        {
            GUILayout.Label(" No Vanish State ");
            return;
        }

        EditorGUILayout.LabelField("Vanish State Data", EditorStyles.boldLabel);
    }

    private void DrawHorizontalLine()
    {
        Texture2D lineTexture = new Texture2D(1, 1);
        lineTexture.SetPixel(0, 0, Color.gray);
        lineTexture.Apply();

        Rect lineRect = new Rect(0, 0, position.width, 1);
        GUI.DrawTexture(lineRect, lineTexture);
    }

    private bool IsEnemyNameValid(string enemyName)
    {
        return !string.IsNullOrWhiteSpace(enemyName);
    }

    private bool CheckIfEnemyAlreadyExists(string enemyName)
    {
        string path = EnemyStateAssetPaths.GetEnemyAssetPath(enemyName);
        return AssetDatabase.LoadAssetAtPath<EnemyStateData>(path) != null;
    }

    private void ResetStateToggles()
    {
        showIdleState = false;
        showMoveState = false;
        showPatrolState = false;
        showAttackState = false;
        showPrepareState = false;
        showVanishState = false;
    }

    private EnemyStateData CreateNewEnemy(string enemyName)
    {
        var enemyAsset = ScriptableObject.CreateInstance<EnemyStateData>();
        string path = EnemyStateAssetPaths.GetEnemyAssetPath(enemyName);
        AssetDatabase.CreateAsset(enemyAsset, path);
        AssetDatabase.SaveAssets();

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = enemyAsset;

        string assetName = enemyAsset.name;
        currentEnemyName = enemyName;

        return enemyAsset;
    }

    private void DrawStateFields(ScriptableObject stateData)
    {
        if (stateData == null) return;

        SerializedObject serializedObject = new SerializedObject(stateData);
        SerializedProperty iterator = serializedObject.GetIterator();
        iterator.NextVisible(true);

        while (iterator.NextVisible(false))
        {
            EditorGUILayout.PropertyField(iterator, true);
        }

        serializedObject.ApplyModifiedProperties();
    }
}



