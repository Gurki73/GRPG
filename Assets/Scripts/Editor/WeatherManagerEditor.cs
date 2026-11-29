#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WeatherManager))]
public class WeatherManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        WeatherManager weatherManager = (WeatherManager)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Lightning Test Controls", EditorStyles.boldLabel);
        
        if (GUILayout.Button("⚡ Trigger Lightning", GUILayout.Height(30)))
        {
            weatherManager.ManualLightningTest();
        }
        
        if (GUILayout.Button("🌩️ Storm Lightning Show", GUILayout.Height(30)))
        {
            // Trigger multiple strikes
            for (int i = 0; i < 3; i++)
            {
                weatherManager.ManualLightningTest();
            }
        }
        
        EditorGUILayout.Space();
        
        // Test alpha slider
        float alpha = EditorGUILayout.Slider("Test Alpha", 0f, 0f, 1f);
        if (alpha > 0f)
        {
            weatherManager.SetTestLightningAlpha(alpha);
        }
        else
        {
            weatherManager.ResetLightning();
        }
    }
}
#endif