
#if UNITY_EDITOR

using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CityGenerator))]
public class CityGeneratorTestEditor : Editor
{
    private static readonly string[] LocationFolders =
    {
        // "Assets/Scripts/UI/Locations/Africa",
        // "Assets/Scripts/UI/Locations/Asia",
        // "Assets/Scripts/UI/Locations/Europe",
        // "Assets/Scripts/UI/Locations/NorthAmerica",
        "Assets/Scripts/UI/Locations/SouthAmerica",
        // "Assets/Scripts/UI/Locations/Ozeania"
    };

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField(
            "City Generation Reliability",
            EditorStyles.boldLabel
        );

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "Enter Play Mode before running the tests. " +
                "The test uses the active CityGenerator and its scene components.",
                MessageType.Info
            );

            GUI.enabled = false;
        }

        if (GUILayout.Button("Run City Generation Tests", GUILayout.Height(35)))
        {
            RunTests((CityGenerator)target);
        }

        GUI.enabled = true;
    }

    private static void RunTests(CityGenerator generator)
    {
        List<Location> locations = DiscoverLocations();

        if (locations.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "City Generation Tests",
                "No eligible Location assets were found in the configured folders.",
                "OK"
            );
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "City Generation Tests",
            $"Found {locations.Count} candidate locations.\n\n" +
            "Each location will be generated sequentially, " +
            "without drawing the city.\n\nStart testing?",
            "Start",
            "Cancel"))
        {
            return;
        }

        List<CityGenerationTestResult> results =
            new List<CityGenerationTestResult>();

        try
        {
            for (int i = 0; i < locations.Count; i++)
            {
                Location location = locations[i];

                float progress = (float)i / locations.Count;

                bool cancel = EditorUtility.DisplayCancelableProgressBar(
                    "City Generation Tests",
                    $"Testing {location.name} ({i + 1}/{locations.Count})",
                    progress
                );

                if (cancel)
                    break;

                CityGenerationTestResult result =
                    generator.RunGenerationTest(location);

                results.Add(result);

                Debug.Log(
                    $"[City Test] {result.locationName} | " +
                    $"{result.Status} | " +
                    $"Attempts: {result.attempts} | " +
                    $"Seed: {result.initialSeed} -> {result.finalSeed} | " +
                    $"Time: {result.generationTimeMs} ms"
                );

                if (!result.success)
                {
                    Debug.LogError(
                        $"[City Test] FAILED: {result.locationName}\n" +
                        result.exception
                    );
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        ExportResults(results);
    }

    private static List<Location> DiscoverLocations()
    {
        var locations = new List<Location>();
        var processedPaths = new HashSet<string>();

        foreach (string folder in LocationFolders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                Debug.LogWarning(
                    $"[City Test] Location folder not found: {folder}"
                );
                continue;
            }

            string[] guids = AssetDatabase.FindAssets(
                "t:Location",
                new[] { folder }
            );

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid)
                    .Replace('\\', '/');

                // Only accept assets directly inside the configured folder.
                // Nested folders may contain regions or other location types.
                string parentFolder = Path.GetDirectoryName(path)
                    ?.Replace('\\', '/');

                if (parentFolder != folder)
                    continue;

                if (!processedPaths.Add(path))
                    continue;

                Location location =
                    AssetDatabase.LoadAssetAtPath<Location>(path);

                if (location == null)
                    continue;

                // Exclude world and sea locations.
                if (location.Conti == Continent.World ||
                    location.Conti == Continent.Sea)
                {
                    continue;
                }

                locations.Add(location);
            }
        }

        locations.Sort(
            (a, b) => string.Compare(
                a.name,
                b.name,
                System.StringComparison.OrdinalIgnoreCase
            )
        );

        return locations;
    }

    private static void ExportResults(
        List<CityGenerationTestResult> results)
    {
        if (results == null || results.Count == 0)
        {
            Debug.LogWarning("[City Test] No results to export.");
            return;
        }

        string path = EditorUtility.SaveFilePanel(
            "Export City Generation Test Results",
            Application.dataPath,
            "CityGenerationResults",
            "csv"
        );

        if (string.IsNullOrEmpty(path))
            return;

        var csv = new StringBuilder();

        csv.AppendLine(
            "Location,Status,Success,ValidationPassed,Attempts," +
            "InitialSeed,FinalSeed,GenerationTimeMs," +
            "ValidationMessage,Exception"
        );

        foreach (CityGenerationTestResult result in results)
        {
            csv.AppendLine(string.Join(",",
                EscapeCsv(result.locationName),
                EscapeCsv(result.Status),
                result.success.ToString(),
                result.validationPassed.ToString(),
                result.attempts.ToString(),
                result.initialSeed.ToString(),
                result.finalSeed.ToString(),
                result.generationTimeMs.ToString(),
                EscapeCsv(result.validationMessage),
                EscapeCsv(result.exception)
            ));
        }

        File.WriteAllText(path, csv.ToString(), Encoding.UTF8);

        int successful = 0;

        foreach (CityGenerationTestResult result in results)
        {
            if (result.success && result.validationPassed)
                successful++;
        }

        int failed = results.Count - successful;

        Debug.Log(
            $"[City Test] Finished.\n" +
            $"Tested: {results.Count}\n" +
            $"Successful: {successful}\n" +
            $"Failed: {failed}\n" +
            $"Report: {path}"
        );

        EditorUtility.DisplayDialog(
            "City Generation Tests Finished",
            $"Tested: {results.Count}\n" +
            $"Successful: {successful}\n" +
            $"Failed: {failed}\n\n" +
            $"CSV report saved successfully.",
            "OK"
        );
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}

#endif
