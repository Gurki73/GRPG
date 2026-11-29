#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WeatherLookupTable))]
public class WeatherLookupTableEditor : Editor
{
    private bool showWeatherData = true;

    public override void OnInspectorGUI()
    {
        WeatherLookupTable table = (WeatherLookupTable)target;

        EditorGUILayout.Space();

        showWeatherData = EditorGUILayout.Foldout(showWeatherData, "Weather Data");
        if (showWeatherData)
        {
            EditorGUI.indentLevel++;
            if (table.WeatherData != null && table.WeatherData.Count > 0)
            {
                foreach (var location in table.WeatherData.Keys)
                {
                    EditorGUILayout.LabelField(location.name); // Assuming Location has a name field
                    EditorGUI.indentLevel++;
                    foreach (var month in table.WeatherData[location].Keys)
                    {
                        EditorGUILayout.LabelField($"Month {month}");
                        EditorGUI.indentLevel++;
                        var condition = table.WeatherData[location][month];
                        foreach (var weather in condition.WeatherProbabilities.Keys)
                        {
                            EditorGUILayout.LabelField($"{weather}: {condition.WeatherProbabilities[weather]}");
                        }
                        EditorGUI.indentLevel--;
                    }
                    EditorGUI.indentLevel--;
                }
            }
            else
            {
                EditorGUILayout.LabelField("No weather data found.");
            }
            EditorGUI.indentLevel--;
        }
    }
}
#endif
