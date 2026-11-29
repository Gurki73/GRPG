#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class WeatherDataEditorWindow : EditorWindow
{
    private WeatherLookupTable weatherLookupTable;

    [MenuItem("Tools/Enviroment/Create Weather Lookup Table")]
    public static void ShowWindow()
    {
        GetWindow<WeatherDataEditorWindow>("Weather Data Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("Weather Data Editor", EditorStyles.boldLabel);

        weatherLookupTable = (WeatherLookupTable)EditorGUILayout.ObjectField("Weather Lookup Table", weatherLookupTable, typeof(WeatherLookupTable), false);

        if (GUILayout.Button("Create Example Weather Data"))
        {
            if (weatherLookupTable != null)
            {
                CreateWeatherData();
                EditorUtility.SetDirty(weatherLookupTable);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("Weather data created and saved.");
            }
            else
            {
                Debug.LogError("Please assign a Weather Lookup Table.");
            }
        }
    }

    private void CreateWeatherData()
    {
        // Ensure the weather dictionary exists and clear existing data
        if (weatherLookupTable.WeatherData == null)
            weatherLookupTable.WeatherData = new Dictionary<Location, Dictionary<int, WeatherCondition>>();

        weatherLookupTable.WeatherData.Clear();

        // Example locations
        var location1 = new Location { name = "Location1" };
        var location2 = new Location { name = "Location2" };

        var weatherConditions1 = CreateHardcodedWeatherForLocation1();
        var weatherConditions2 = CreateHardcodedWeatherForLocation2();

        weatherLookupTable.WeatherData.Add(location1, weatherConditions1);
        weatherLookupTable.WeatherData.Add(location2, weatherConditions2);
    }

    private Dictionary<int, WeatherCondition> CreateHardcodedWeatherForLocation1()
    {
        var conditions = new Dictionary<int, WeatherCondition>();
        for (int month = 1; month <= 12; month++)
        {
            conditions.Add(month, new WeatherCondition
            {
                WeatherProbabilities = GetMonthlyWeatherProbabilitiesForLocation1(month)
            });
        }
        return conditions;
    }

    private Dictionary<int, WeatherCondition> CreateHardcodedWeatherForLocation2()
    {
        var conditions = new Dictionary<int, WeatherCondition>();
        for (int month = 1; month <= 12; month++)
        {
            conditions.Add(month, new WeatherCondition
            {
                WeatherProbabilities = GetMonthlyWeatherProbabilitiesForLocation2(month)
            });
        }
        return conditions;
    }

    private Dictionary<Weather, float> GetMonthlyWeatherProbabilitiesForLocation1(int month)
    {
        switch (month)
        {
            case 1:
            case 2:
            case 3:
                return new Dictionary<Weather, float>
                {
                    { Weather.Sunny, 0.7f },
                    { Weather.Cloudy, 0.2f },
                    { Weather.Rainy, 0.1f }
                };
            case 4:
            case 5:
            case 6:
                return new Dictionary<Weather, float>
                {
                    { Weather.Rainy, 0.5f },
                    { Weather.Cloudy, 0.3f },
                    { Weather.Stormy, 0.2f }
                };
            case 7:
            case 8:
            case 9:
                return new Dictionary<Weather, float>
                {
                    { Weather.Sunny, 0.4f },
                    { Weather.Cloudy, 0.4f },
                    { Weather.Stormy, 0.2f }
                };
            default:
                return new Dictionary<Weather, float>
                {
                    { Weather.Cloudy, 0.5f },
                    { Weather.Sunny, 0.3f },
                    { Weather.Rainy, 0.2f }
                };
        }
    }

    private Dictionary<Weather, float> GetMonthlyWeatherProbabilitiesForLocation2(int month)
    {
        switch (month)
        {
            case 1:
            case 2:
                return new Dictionary<Weather, float>
                {
                    { Weather.Sunny, 0.3f },
                    { Weather.Rainy, 0.4f },
                    { Weather.Stormy, 0.3f }
                };
            case 3:
            case 4:
            case 5:
                return new Dictionary<Weather, float>
                {
                    { Weather.Rainy, 0.6f },
                    { Weather.Cloudy, 0.25f },
                    { Weather.Sunny, 0.15f }
                };
            case 6:
            case 7:
                return new Dictionary<Weather, float>
                {
                    { Weather.Sunny, 0.5f },
                    { Weather.Cloudy, 0.3f },
                    { Weather.Windy, 0.2f }
                };
            default:
                return new Dictionary<Weather, float>
                {
                    { Weather.Cloudy, 0.4f },
                    { Weather.Sunny, 0.4f },
                    { Weather.Rainy, 0.2f }
                };
        }
    }
}
#endif
