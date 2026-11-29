using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LightningTester : MonoBehaviour
{
    [Header("References")]
    public WeatherManager weatherManager;
    public Image lightningImage;
    public Text statusText;
    public Text logText;

    [Header("Test Controls")]
    public bool showDebugPanel = true;
    public bool testModeEnabled = false;

    [Header("Quick Test Settings")]
    [Range(0f, 1f)]
    public float manualAlpha = 0.8f;
    public bool triggerLightning = false;
    public bool forceShowLightning = false;
    public Weather testWeather = Weather.Stormy;
    public bool setStormyWeather = false;

    private string lastLogMessage = "";
    private float logTimer = 0f;
    private bool isForcedVisible = false;

    private void Start()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            Debug.Log("[LightningTester] Start called in Edit Mode - ignoring");
            return;
        }

        Debug.Log("[LightningTester] Test harness initialized");
        Debug.Log($"[LightningTester] WeatherManager: {(weatherManager != null ? "Assigned" : "NULL")}");
        Debug.Log($"[LightningTester] LightningImage: {(lightningImage != null ? "Assigned" : "NULL")}");
    }

    private void Update()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            return;
        }

        if (!testModeEnabled) return;

        // NEW: Force show lightning for debugging
        if (forceShowLightning)
        {
            if (lightningImage != null && !isForcedVisible)
            {
                Debug.Log("[LightningTester] 🔦 FORCE SHOW LIGHTNING enabled");
                lightningImage.gameObject.SetActive(true);
                Color c = lightningImage.color;
                c.a = 1f;
                lightningImage.color = c;
                isForcedVisible = true;
                LogAction("🔦 Force Show Lightning: ON");
            }
        }
        else if (isForcedVisible)
        {
            // Turn off forced visibility
            if (lightningImage != null)
            {
                lightningImage.gameObject.SetActive(false);
                Color c = lightningImage.color;
                c.a = 0f;
                lightningImage.color = c;
                isForcedVisible = false;
                LogAction("🔦 Force Show Lightning: OFF");
            }
        }

        // Quick test trigger via keyboard
        if (Input.GetKeyDown(KeyCode.L))
        {
            Debug.Log("[LightningTester] 'L' key pressed - Triggering lightning through WeatherManager");
            if (weatherManager != null)
            {
                weatherManager.ManualLightningTest();
                LogAction("⚡ Lightning triggered via 'L' key");
            }
            else
            {
                Debug.LogError("[LightningTester] WeatherManager is null!");
                LogAction("❌ ERROR: WeatherManager not assigned!");
            }
        }

        // NEW: 'F' key to force show lightning
        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("[LightningTester] 'F' key pressed - Toggling force show lightning");
            forceShowLightning = !forceShowLightning;
            if (forceShowLightning)
            {
                LogAction("🔦 Force Show enabled (press 'F' again to disable)");
            }
            else
            {
                LogAction("🔦 Force Show disabled");
            }
        }

        // Set stormy weather for testing
        if (setStormyWeather && weatherManager != null)
        {
            Debug.Log("[LightningTester] Set Stormy Weather button triggered");
            weatherManager.ManualLightningTest();
            LogAction("🌩️ Stormy weather test triggered");
            setStormyWeather = false;
        }

        // Manual alpha control
        if (Input.GetKey(KeyCode.Alpha1))
        {
            Debug.Log($"[LightningTester] Alpha control key pressed - Setting alpha to {manualAlpha:F2}");
            weatherManager?.SetTestLightningAlpha(manualAlpha);
            LogAction($"🎛️ Alpha set to {manualAlpha:F2}");
        }

        // Trigger lightning button
        if (triggerLightning)
        {
            Debug.Log("[LightningTester] Trigger Lightning button pressed");
            if (weatherManager != null)
            {
                weatherManager.ManualLightningTest();
                LogAction("⚡ Lightning triggered via button");
            }
            else
            {
                Debug.LogError("[LightningTester] WeatherManager is null!");
                LogAction("❌ ERROR: WeatherManager not assigned!");
            }
            triggerLightning = false;
        }
    }

    private void LogAction(string message)
    {
        // Only log in Play Mode
        if (!Application.isPlaying)
        {
            return;
        }

        lastLogMessage = $"[{Time.time:F1}s] {message}";
        Debug.Log($"[LightningTester] {lastLogMessage}");
        logTimer = 5f; // Show for 5 seconds
    }

    private void OnGUI()
    {
        if (!showDebugPanel) return;

        GUILayout.BeginArea(new Rect(10, 10, 350, 600), GUI.skin.box);
        GUILayout.Label("⚡ Lightning Tester", GUILayout.Height(30));

        // Show Play Mode status
        GUILayout.Label($"Play Mode: {(Application.isPlaying ? "✅ Running" : "⏸️ Not Running")}");

        if (!Application.isPlaying)
        {
            GUILayout.Label("⚠️ Enter Play Mode to test lightning", GUILayout.Height(30));
            GUILayout.EndArea();
            return;
        }

        // Status information (only in Play Mode)
        GUILayout.Label($"Weather: {weatherManager?.CurrentWeather ?? Weather.Sunny}");
        GUILayout.Label($"Image Active: {(lightningImage != null ? lightningImage.gameObject.activeSelf : false)}");
        GUILayout.Label($"Image Alpha: {(lightningImage != null ? lightningImage.color.a.ToString("F2") : "N/A")}");
        GUILayout.Label($"Force Show: {forceShowLightning}");

        GUILayout.Space(10);

        // NEW: Force Show button
        if (GUILayout.Button(forceShowLightning ? "🔦 Force Show: ON" : "🔦 Force Show: OFF", GUILayout.Height(30)))
        {
            Debug.Log($"[LightningTester] Force Show button clicked - Setting to {!forceShowLightning}");
            forceShowLightning = !forceShowLightning;
            if (forceShowLightning)
            {
                LogAction("🔦 Force Show: ON - Lightning should be fully visible!");
            }
            else
            {
                LogAction("🔦 Force Show: OFF");
            }
        }

        GUILayout.Space(5);

        // Test buttons with logging
        if (GUILayout.Button("⚡ Trigger Lightning", GUILayout.Height(40)))
        {
            Debug.Log("[LightningTester] 'Trigger Lightning' button clicked");
            if (weatherManager != null)
            {
                weatherManager.ManualLightningTest();
                LogAction("⚡ Lightning triggered via button");
            }
            else
            {
                Debug.LogError("[LightningTester] WeatherManager is null!");
                LogAction("❌ ERROR: WeatherManager not assigned!");
            }
        }

        if (GUILayout.Button("🌩️ Storm Lightning Show (3x)", GUILayout.Height(40)))
        {
            Debug.Log("[LightningTester] 'Storm Lightning Show' button clicked");
            if (weatherManager != null)
            {
                LogAction("🌩️ Starting storm lightning show (3 strikes)");
                StartCoroutine(MultipleLightningTest());
            }
            else
            {
                Debug.LogError("[LightningTester] WeatherManager is null!");
                LogAction("❌ ERROR: WeatherManager not assigned!");
            }
        }

        GUILayout.Space(10);

        // Alpha slider with logging
        GUILayout.Label("Manual Alpha Control");
        float newAlpha = GUILayout.HorizontalSlider(manualAlpha, 0f, 1f);
        if (newAlpha != manualAlpha)
        {
            manualAlpha = newAlpha;
            Debug.Log($"[LightningTester] Alpha slider changed to: {manualAlpha:F2}");
            if (weatherManager != null)
            {
                weatherManager.SetTestLightningAlpha(manualAlpha);
                LogAction($"🎛️ Alpha set to {manualAlpha:F2}");
            }
            else
            {
                Debug.LogError("[LightningTester] WeatherManager is null!");
                LogAction("❌ ERROR: WeatherManager not assigned!");
            }
        }

        GUILayout.Space(10);

        // Quick weather presets
        GUILayout.Label("Quick Weather Presets");
        if (GUILayout.Button("🌤️ Reset Lightning"))
        {
            Debug.Log("[LightningTester] 'Reset Lightning' button clicked");
            if (weatherManager != null)
            {
                weatherManager.ResetLightning();
                LogAction("🔄 Lightning reset");
            }
            else
            {
                Debug.LogError("[LightningTester] WeatherManager is null!");
                LogAction("❌ ERROR: WeatherManager not assigned!");
            }
        }

        GUILayout.Space(10);

        // Log display
        GUILayout.Label("--- Recent Action ---");
        GUIStyle logStyle = new GUIStyle(GUI.skin.label);
        logStyle.wordWrap = true;
        logStyle.normal.textColor = Color.yellow;

        if (Time.time - logTimer < 5f && !string.IsNullOrEmpty(lastLogMessage))
        {
            GUILayout.Label(lastLogMessage, logStyle);
        }
        else
        {
            GUILayout.Label("Ready for actions...", GUI.skin.label);
        }

        GUILayout.Space(10);

        // Help text
        GUILayout.Label("Keyboard Shortcuts:", GUILayout.Height(20));
        GUILayout.Label("  'L' - Trigger Lightning", GUILayout.Height(18));
        GUILayout.Label("  'F' - Toggle Force Show", GUILayout.Height(18));
        GUILayout.Label("  '1' - Set Alpha (hold)", GUILayout.Height(18));

        GUILayout.EndArea();
    }

    private IEnumerator MultipleLightningTest()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            yield break;
        }

        if (weatherManager != null)
        {
            for (int i = 0; i < 3; i++)
            {
                Debug.Log($"[LightningTester] Storm strike {i + 1}/3");
                weatherManager.ManualLightningTest();
                LogAction($"⚡ Storm strike {i + 1}/3");
                yield return new WaitForSeconds(Random.Range(0.5f, 1.5f));
            }
            LogAction("✅ Storm lightning show complete!");
        }
        else
        {
            Debug.LogError("[LightningTester] WeatherManager is null!");
            LogAction("❌ ERROR: WeatherManager not assigned!");
        }
    }
}