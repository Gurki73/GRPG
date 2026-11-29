using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CameraHandler))]
public class CameraHandlerEditor : Editor
{
    private CameraHandler handler;

    private void OnEnable()
    {
        handler = (CameraHandler)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Camera Status", EditorStyles.boldLabel);

        EditorGUI.BeginDisabledGroup(true);
        // Show current active mode
        EditorGUILayout.TextField("Active Camera Mode:", handler.GetCurrentModeName());
        // Show current follow target
        EditorGUILayout.ObjectField("Current Follow Target:", handler.PlayerPosition, typeof(Transform), true);
        EditorGUI.EndDisabledGroup();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Quick Actions", EditorStyles.boldLabel);

        // Button to refresh camera mode
        if (GUILayout.Button("Refresh Camera Mode"))
        {
            handler.RefreshCameraMode();
        }

        EditorGUILayout.Space();

        // Quick follow target selection by tag
        EditorGUILayout.LabelField("Quick Follow Target Selection", EditorStyles.miniBoldLabel);

        if (GUILayout.Button("Find & Follow Player (Tag)"))
        {
            handler.SetFollowTargetByTag("Player");
        }

        if (GUILayout.Button("Find & Follow MainCamera (Tag)"))
        {
            handler.SetFollowTargetByTag("MainCamera");
        }

        // Custom follow target field with drag-and-drop
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Drag & Drop Follow Target", EditorStyles.miniBoldLabel);
        Transform newTarget = (Transform)EditorGUILayout.ObjectField("New Follow Target:", null, typeof(Transform), true);
        if (newTarget != null && newTarget != handler.PlayerPosition)
        {
            handler.PlayerPosition = newTarget;
            Debug.Log($"Follow target changed to: {newTarget.name}");
        }

        // Warning if no follow target assigned
        if (handler.PlayerPosition == null)
        {
            EditorGUILayout.HelpBox("No follow target assigned! Camera follow will not work.", MessageType.Warning);
        }

        // Check if rigidbody is missing on follow target
        if (handler.PlayerPosition != null)
        {
            Rigidbody2D rb = handler.PlayerPosition.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                EditorGUILayout.HelpBox($"Follow target '{handler.PlayerPosition.name}' has no Rigidbody2D component! Camera follow might not work correctly.", MessageType.Warning);
            }
        }
    }
}