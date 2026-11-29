using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BuildingSpawner))]
public class BuildingSpawnerEditor : Editor
{
    private BuildingData selectedBuilding;
    private BuildingData[] buildings = new BuildingData[0];
    private Vector2 previewScaleMultiplier = Vector2.one;

    private void OnEnable()
    {
        RefreshBuildings();
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Building Runtime Test", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Cycle through BuildingData assets, adjust footprint and preview in Play mode. " +
            "The preview does not occupy map tiles. Footprint edits affect future placements, not buildings already spawned. " +
            "Footprints remain at least 1x1 to preserve placement behavior.",
            MessageType.Info);
        EditorGUILayout.HelpBox(
            "Footprint edits change the selected BuildingData asset (Undo is supported). Preview scale is temporary and does not change spawned buildings.",
            MessageType.Warning);

        EditorGUI.BeginChangeCheck();
        previewScaleMultiplier = EditorGUILayout.Vector2Field("Preview-only scale", previewScaleMultiplier);
        bool previewScaleChanged = EditorGUI.EndChangeCheck();
        previewScaleMultiplier.x = Mathf.Max(0.01f, previewScaleMultiplier.x);
        previewScaleMultiplier.y = Mathf.Max(0.01f, previewScaleMultiplier.y);

        EditorGUILayout.BeginHorizontal();
        EditorGUI.BeginChangeCheck();
        selectedBuilding = (BuildingData)EditorGUILayout.ObjectField(
            "Building", selectedBuilding, typeof(BuildingData), false);
        bool selectionChanged = EditorGUI.EndChangeCheck();

        if (GUILayout.Button("Refresh", GUILayout.Width(65)))
            RefreshBuildings();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        using (new EditorGUI.DisabledScope(buildings.Length == 0))
        {
            if (GUILayout.Button("Previous"))
                SelectOffset(-1);
            if (GUILayout.Button("Next"))
                SelectOffset(1);
        }
        EditorGUILayout.EndHorizontal();

        bool assetChanged = DrawBuildingAdjustments();
        BuildingSpawner spawner = (BuildingSpawner)target;

        EditorGUILayout.BeginHorizontal();
        using (new EditorGUI.DisabledScope(!Application.isPlaying || selectedBuilding == null))
        {
            if (GUILayout.Button("Show / Update Preview"))
                spawner.ShowTestPreview(selectedBuilding, previewScaleMultiplier);
        }
        using (new EditorGUI.DisabledScope(!Application.isPlaying || !spawner.HasTestPreview))
        {
            if (GUILayout.Button("Clear Preview"))
                spawner.ClearTestPreview();
        }
        EditorGUILayout.EndHorizontal();

        bool previewInputsChanged = selectionChanged || assetChanged || previewScaleChanged;
        if (previewInputsChanged && Application.isPlaying && spawner.HasTestPreview)
        {
            if (selectedBuilding != null)
                spawner.ShowTestPreview(selectedBuilding, previewScaleMultiplier);
            else
                spawner.ClearTestPreview();
        }

        if (!Application.isPlaying)
            EditorGUILayout.HelpBox("Enter Play mode to show the visual test preview.", MessageType.None);
    }

    private bool DrawBuildingAdjustments()
    {
        if (selectedBuilding == null)
            return false;

        SerializedObject buildingObject = new SerializedObject(selectedBuilding);
        buildingObject.Update();

        EditorGUILayout.LabelField("Live BuildingData Adjustments", EditorStyles.boldLabel);
        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(buildingObject.FindProperty("tileSize"));
        bool changed = EditorGUI.EndChangeCheck();
        if (changed)
            buildingObject.ApplyModifiedProperties();

        return changed;
    }

    private void SelectOffset(int offset)
    {
        if (buildings.Length == 0)
            return;

        int index = System.Array.IndexOf(buildings, selectedBuilding);
        index = index < 0 ? 0 : (index + offset + buildings.Length) % buildings.Length;
        selectedBuilding = buildings[index];

        BuildingSpawner spawner = (BuildingSpawner)target;
        if (Application.isPlaying && spawner.HasTestPreview)
            spawner.ShowTestPreview(selectedBuilding, previewScaleMultiplier);
    }

    private void RefreshBuildings()
    {
        string[] assetGuids = AssetDatabase.FindAssets("t:BuildingData");
        buildings = new BuildingData[assetGuids.Length];

        for (int i = 0; i < assetGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(assetGuids[i]);
            buildings[i] = AssetDatabase.LoadAssetAtPath<BuildingData>(path);
        }

        System.Array.Sort(buildings, (left, right) =>
            string.Compare(left != null ? left.name : string.Empty,
                right != null ? right.name : string.Empty,
                System.StringComparison.OrdinalIgnoreCase));
    }
}
