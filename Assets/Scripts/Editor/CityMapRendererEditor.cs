using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CityMapRenderer))]
public class CityMapRendererEditor : Editor
{
    // Foldout state — persists across selection changes in the session
    private bool showGroundTiles = true;
    private bool showStreetTiles = false;
    private bool showStreetIntersect = false;
    private bool showSpecialTiles = false;
    private bool showDebugTiles = false;
    private bool showBridges = false;
    private bool showReferences = true;

    // Cached serialized properties (so we don't Find them every frame)
    private SerializedProperty tilemap;
    private SerializedProperty player;
    private SerializedProperty pauseMenu;
    private SerializedProperty biomeTileProvider;
    private SerializedProperty buildingMaterial;
    private SerializedProperty tileSelector;
    private SerializedProperty urbanContext;
    private SerializedProperty bridgeSkins;

    // Ground
    private SerializedProperty BackgroundTile_Gras, BackgroundTile_Leafes, sandTile, wetBeachTile, airportTile,
        harbourTile, BrickTile, oceanTile, riverTile, pondTile, SandTile, lavaTile,
        snowTile1, snowTile2, iceTil, buildingTile;

    // Streets
    private SerializedProperty streetTile, streetTile_straight_ew, streetTile_straight_ns,
        streetTile_bend_wn, streetTile_bend_ne, streetTile_bend_es, streetTile_bend_sw;

    // Intersections
    private SerializedProperty streetTile_crossing_1, streetTile_crossing_2,
        streetTile_tSection_swn, streetTile_tSection_wne,
        streetTile_tSection_nes, streetTile_tSection_esw;

    // Debug / misc
    private SerializedProperty tileBuild, tileOccupied, testTile;

    // Legacy bridge fields (kept for scene compat)
    private SerializedProperty BridgeAsia, BridgeEurope, BridgeNorthAmerica,
        BridgeSouthAmerica, BridgeAfrica, BridgeOceania;

    private void OnEnable()
    {
        tilemap = serializedObject.FindProperty(nameof(CityMapRenderer.tilemap));
        player = serializedObject.FindProperty(nameof(CityMapRenderer.player));
        pauseMenu = serializedObject.FindProperty(nameof(CityMapRenderer.pauseMenu));
        biomeTileProvider = serializedObject.FindProperty(nameof(CityMapRenderer.biomeTileProvider));
        buildingMaterial = serializedObject.FindProperty(nameof(CityMapRenderer.buildingMaterial));
        tileSelector = serializedObject.FindProperty(nameof(CityMapRenderer.tileSelector));
        urbanContext = serializedObject.FindProperty(nameof(CityMapRenderer.urbanContext));
        bridgeSkins = serializedObject.FindProperty(nameof(CityMapRenderer.bridgeSkins));

        BackgroundTile_Gras = serializedObject.FindProperty(nameof(CityMapRenderer.BackgroundTile_Gras));
        BackgroundTile_Leafes = serializedObject.FindProperty(nameof(CityMapRenderer.BackgroundTile_Leafes));
        sandTile = serializedObject.FindProperty(nameof(CityMapRenderer.sandTile));
        wetBeachTile = serializedObject.FindProperty(nameof(CityMapRenderer.wetBeachTile));
        airportTile = serializedObject.FindProperty(nameof(CityMapRenderer.airportTile));
        harbourTile = serializedObject.FindProperty(nameof(CityMapRenderer.harbourTile));
        BrickTile = serializedObject.FindProperty(nameof(CityMapRenderer.BrickTile));
        oceanTile = serializedObject.FindProperty(nameof(CityMapRenderer.oceanTile));
        riverTile = serializedObject.FindProperty(nameof(CityMapRenderer.riverTile));
        pondTile = serializedObject.FindProperty(nameof(CityMapRenderer.pondTile));
        SandTile = serializedObject.FindProperty(nameof(CityMapRenderer.SandTile));
        lavaTile = serializedObject.FindProperty(nameof(CityMapRenderer.lavaTile));
        snowTile1 = serializedObject.FindProperty(nameof(CityMapRenderer.snowTile1));
        snowTile2 = serializedObject.FindProperty(nameof(CityMapRenderer.snowTile2));
        iceTil = serializedObject.FindProperty(nameof(CityMapRenderer.iceTil));
        buildingTile = serializedObject.FindProperty(nameof(CityMapRenderer.buildingTile));

        streetTile = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile));
        streetTile_straight_ew = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_straight_ew));
        streetTile_straight_ns = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_straight_ns));
        streetTile_bend_wn = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_bend_wn));
        streetTile_bend_ne = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_bend_ne));
        streetTile_bend_es = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_bend_es));
        streetTile_bend_sw = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_bend_sw));

        streetTile_crossing_1 = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_crossing_1));
        streetTile_crossing_2 = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_crossing_2));
        streetTile_tSection_swn = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_tSection_swn));
        streetTile_tSection_wne = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_tSection_wne));
        streetTile_tSection_nes = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_tSection_nes));
        streetTile_tSection_esw = serializedObject.FindProperty(nameof(CityMapRenderer.streetTile_tSection_esw));

        tileBuild = serializedObject.FindProperty(nameof(CityMapRenderer.tileBuild));
        tileOccupied = serializedObject.FindProperty(nameof(CityMapRenderer.tileOccupied));
        testTile = serializedObject.FindProperty(nameof(CityMapRenderer.testTile));

        BridgeAsia = serializedObject.FindProperty(nameof(CityMapRenderer.BridgeAsia));
        BridgeEurope = serializedObject.FindProperty(nameof(CityMapRenderer.BridgeEurope));
        BridgeNorthAmerica = serializedObject.FindProperty(nameof(CityMapRenderer.BridgeNorthAmerica));
        BridgeSouthAmerica = serializedObject.FindProperty(nameof(CityMapRenderer.BridgeSouthAmerica));
        BridgeAfrica = serializedObject.FindProperty(nameof(CityMapRenderer.BridgeAfrica));
        BridgeOceania = serializedObject.FindProperty(nameof(CityMapRenderer.BridgeOceania));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // --- References ---
        showReferences = EditorGUILayout.BeginFoldoutHeaderGroup(showReferences,
            new GUIContent("References", "Core scene references used by the renderer."));
        if (showReferences)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(tilemap, new GUIContent("Tilemap"));
            EditorGUILayout.PropertyField(player, new GUIContent("Player"));
            EditorGUILayout.PropertyField(pauseMenu, new GUIContent("Pause Menu"));
            EditorGUILayout.PropertyField(biomeTileProvider, new GUIContent("Biome Tile Provider"));
            EditorGUILayout.PropertyField(tileSelector, new GUIContent("Tile Selector"));
            EditorGUILayout.PropertyField(urbanContext, new GUIContent("Urban Context"));
            EditorGUILayout.PropertyField(buildingMaterial, new GUIContent("Building Material"));
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndFoldoutHeaderGroup();

        // --- Ground tiles ---
        showGroundTiles = EditorGUILayout.BeginFoldoutHeaderGroup(showGroundTiles,
            new GUIContent("Ground Tiles", "Base terrain tiles for biomes, water, sand, buildings, etc."));
        if (showGroundTiles)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(BackgroundTile_Gras, new GUIContent("Grass"));
            EditorGUILayout.PropertyField(BackgroundTile_Leafes, new GUIContent("Leaves"));
            EditorGUILayout.PropertyField(sandTile, new GUIContent("Sand (Beach)"));
            EditorGUILayout.PropertyField(wetBeachTile, new GUIContent("Wet Beach"));
            EditorGUILayout.PropertyField(SandTile, new GUIContent("Sand (Desert)"));
            EditorGUILayout.PropertyField(airportTile, new GUIContent("Airport"));
            EditorGUILayout.PropertyField(harbourTile, new GUIContent("Harbour"));
            EditorGUILayout.PropertyField(BrickTile, new GUIContent("Brick"));
            EditorGUILayout.PropertyField(oceanTile, new GUIContent("Ocean"));
            EditorGUILayout.PropertyField(riverTile, new GUIContent("River"));
            EditorGUILayout.PropertyField(pondTile, new GUIContent("Pond"));
            EditorGUILayout.PropertyField(lavaTile, new GUIContent("Lava"));
            EditorGUILayout.PropertyField(snowTile1, new GUIContent("Snow 1"));
            EditorGUILayout.PropertyField(snowTile2, new GUIContent("Snow 2"));
            EditorGUILayout.PropertyField(iceTil, new GUIContent("Ice"));
            EditorGUILayout.PropertyField(buildingTile, new GUIContent("Building"));
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndFoldoutHeaderGroup();

        // --- Streets ---
        showStreetTiles = EditorGUILayout.BeginFoldoutHeaderGroup(showStreetTiles,
            new GUIContent("Streets", "Straight pieces and bends."));
        if (showStreetTiles)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(streetTile, new GUIContent("Generic Street"));
            EditorGUILayout.PropertyField(streetTile_straight_ew, new GUIContent("Straight E–W"));
            EditorGUILayout.PropertyField(streetTile_straight_ns, new GUIContent("Straight N–S"));
            EditorGUILayout.PropertyField(streetTile_bend_wn, new GUIContent("Bend W–N"));
            EditorGUILayout.PropertyField(streetTile_bend_ne, new GUIContent("Bend N–E"));
            EditorGUILayout.PropertyField(streetTile_bend_es, new GUIContent("Bend E–S"));
            EditorGUILayout.PropertyField(streetTile_bend_sw, new GUIContent("Bend S–W"));
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndFoldoutHeaderGroup();

        // --- Intersections ---
        showStreetIntersect = EditorGUILayout.BeginFoldoutHeaderGroup(showStreetIntersect,
            new GUIContent("Street Intersections", "Crossings and T-sections."));
        if (showStreetIntersect)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(streetTile_crossing_1, new GUIContent("Crossing 1"));
            EditorGUILayout.PropertyField(streetTile_crossing_2, new GUIContent("Crossing 2"));
            EditorGUILayout.PropertyField(streetTile_tSection_swn, new GUIContent("T-Section S–W–N"));
            EditorGUILayout.PropertyField(streetTile_tSection_wne, new GUIContent("T-Section W–N–E"));
            EditorGUILayout.PropertyField(streetTile_tSection_nes, new GUIContent("T-Section N–E–S"));
            EditorGUILayout.PropertyField(streetTile_tSection_esw, new GUIContent("T-Section E–S–W"));
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndFoldoutHeaderGroup();

        // --- Special tiles ---
        showSpecialTiles = EditorGUILayout.BeginFoldoutHeaderGroup(showSpecialTiles,
            new GUIContent("Special / System Tiles", "Debug and marker tiles used internally."));
        if (showSpecialTiles)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(tileBuild, new GUIContent("Build Marker"));
            EditorGUILayout.PropertyField(tileOccupied, new GUIContent("Occupied Marker"));
            EditorGUILayout.PropertyField(testTile, new GUIContent("Test / Fallback"));
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndFoldoutHeaderGroup();

        // --- Bridges ---
        showBridges = EditorGUILayout.BeginFoldoutHeaderGroup(showBridges,
            new GUIContent("Bridges", "Per-continent bridge skins and alignment. Legacy sprite fields are kept for scene compatibility."));
        if (showBridges)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(bridgeSkins, new GUIContent("Bridge Skins"), true);
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Legacy Sprites (fallback only)", EditorStyles.miniBoldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(BridgeAsia, new GUIContent("Asia"));
            EditorGUILayout.PropertyField(BridgeEurope, new GUIContent("Europe"));
            EditorGUILayout.PropertyField(BridgeNorthAmerica, new GUIContent("North America"));
            EditorGUILayout.PropertyField(BridgeSouthAmerica, new GUIContent("South America"));
            EditorGUILayout.PropertyField(BridgeAfrica, new GUIContent("Africa"));
            EditorGUILayout.PropertyField(BridgeOceania, new GUIContent("Oceania"));
            EditorGUI.indentLevel--;
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndFoldoutHeaderGroup();

        serializedObject.ApplyModifiedProperties();
    }
}