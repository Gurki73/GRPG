using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Add this enum for lightning states
public enum LightningState
{
    Idle,
    Flashing,
    CoolingDown
}

[System.Serializable]
public class LightningSettings
{
    [Header("Flash Timing")]
    public float minFlashDuration = 0.02f;
    public float maxFlashDuration = 0.08f;
    public float minFadeDuration = 0.01f;
    public float maxFadeDuration = 0.03f;

    [Header("Frequency")]
    public float minTimeBetweenStrikes = 3f;
    public float maxTimeBetweenStrikes = 15f;
    public float stormyFrequencyMultiplier = 0.5f;

    [Header("Intensity")]
    [Range(0f, 1f)]
    public float minAlpha = 0.6f;
    [Range(0f, 1f)]
    public float maxAlpha = 0.95f;

    [Header("Testing")]
    public bool forceLightning = false;
    [Range(0f, 1f)]
    public float testAlpha = 0.8f;

    [Header("Debug")]
    public bool enableDebugLogs = true;
    public bool forceShowLightning = false;
}

public enum Weather
{
    Sunny, Rainy, Snowy, Foggy, Windy, Stormy, Cloudy, Hail, Blizzard, Thunderstorm, Drizzle, Overcast, Sleet, Heatwave, ColdSnap, Vulcano, Flood, Thaw, Tornado
}

[System.Serializable]
public class WeatherForecastData
{
    // Public fields accessed by UI/editor code elsewhere
    public Weather[] dailyForecast;
    public bool[] isPlayerModified;

    private Weather[] baseForecast;

    public WeatherForecastData(int days)
    {
        dailyForecast = new Weather[days];
        isPlayerModified = new bool[days];
        baseForecast = new Weather[days];
    }

    public Weather GetActiveWeather(int index) => dailyForecast[index];
    public Weather GetBaseWeather(int index) => baseForecast[index];
    public bool IsModified(int index) => isPlayerModified[index];


    public void ResetToBase(int index)
    {
        dailyForecast[index] = baseForecast[index];
        isPlayerModified[index] = false;
    }

    public void ResetAllToBase()
    {
        for (int i = 0; i < dailyForecast.Length; i++)
        {
            dailyForecast[i] = baseForecast[i];
            isPlayerModified[i] = false;
        }
    }

    public void SetBaseForecast(Weather[] forecast)
    {
        if (forecast == null || forecast.Length != baseForecast.Length)
        {
            Debug.LogError($"SetBaseForecast length mismatch: expected {baseForecast.Length}, got {forecast?.Length ?? 0}");
            return;
        }
        for (int i = 0; i < forecast.Length; i++)
        {
            baseForecast[i] = forecast[i];
            if (!isPlayerModified[i]) dailyForecast[i] = forecast[i];
        }
    }

    public bool HasModifiedDays(int startIndex, int count)
    {
        for (int i = startIndex; i < startIndex + count && i < isPlayerModified.Length; i++)
            if (isPlayerModified[i]) return true;
        return false;
    }
}

[System.Serializable]
public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance;

    [Header("Lightning Settings")]
    [SerializeField] private LightningSettings lightningSettings;
    [SerializeField] private SpriteRenderer lightningImage;
    [SerializeField] private bool enableLightning = true;

    private LightningState lightningState = LightningState.Idle;
    private float timeUntilNextStrike;
    private Coroutine lightningCoroutine;
    private bool isStormyOrThunderstorm = false;
    private int lightningStrikeCount = 0;

    private LightningSettings EnsureLightningSettings()
    {
        if (lightningSettings == null)
        {
            lightningSettings = new LightningSettings();
            Debug.LogWarning("[Lightning] LightningSettings was null, created a default instance.");
        }

        return lightningSettings;
    }

    private SpriteRenderer ResolveLightningImage()
    {
        if (lightningImage == null)
        {
            lightningImage = GetComponentInChildren<SpriteRenderer>(true);
        }

        return lightningImage;
    }

    private void LogDebug(string message, bool isWarning = false)
    {
        LightningSettings settings = EnsureLightningSettings();
        if (!settings.enableDebugLogs && !isWarning)
        {
            return;
        }

        if (isWarning)
        {
            Debug.LogWarning(message);
        }
        else
        {
            Debug.Log(message);
        }
    }

    private void OnValidate()
    {
        // This runs in Edit Mode when inspector changes
        // Handle inspector changes here, but don't trigger effects
        if (!Application.isPlaying)
        {
            // Only log in edit mode if we're doing setup
            if (lightningSettings != null && lightningSettings.enableDebugLogs)
            {
                Debug.Log($"[Lightning] Editor mode - Settings updated. Lightning will activate in Play Mode.");
            }
            return;
        }
    }


    [Header("Forecast Settings")]
    [SerializeField] private int daysPerYear = 96; // 8 months * 12 days

    [Header("Rare event tuning")]
    public int expectedVolcanoesPerYear = 1;
    public int expectedFloodsPerYear = 3;

    [Header("Base weights")]
    public float weightSunny = 1f;
    public float weightRainy = 0.8f;
    public float weightSnowy = 0.2f;
    public float weightCloudy = 0.6f;
    public float weightStormy = 0.05f;

    private WeatherForecastData currentForecast;
    private int currentDayIndex = 0;
    private int currentYear = 1;
    private Climate currentClimate = Climate.moderate;
    private Weather currentWeather = Weather.Sunny;

    [Header("location to climate")]
    public Location[] ClimateArtic;
    public Location[] ClimateModerate;
    public Location[] ClimateMediteranian;
    public Location[] TropicalClimate;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            Debug.Log("[Lightning] Start called in Edit Mode - ignoring");
            return;
        }

        EnsureLightningSettings();
        LogDebug("WeatherManager: Initializing Lightning System");

        if (lightningImage != null)
        {
            // Make sure the sprite renderer is properly set up
            Color c = lightningImage.color;
            c.a = 0f;
            lightningImage.color = c;
            lightningImage.gameObject.SetActive(false);

            LogDebug($"Lightning SpriteRenderer: {lightningImage.name}");
            LogDebug($"Sprite Color: {lightningImage.color}");
            LogDebug($"GameObject Active: {lightningImage.gameObject.activeSelf}");
        }
        else
        {
            LogDebug("WARNING: Lightning Image is not assigned!", true);
        }

        ResetLightningTimer();
        LogDebug($"Initial lightning timer set to: {timeUntilNextStrike:F2} seconds");
    }

    private void Update()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            return;
        }

        LightningSettings settings = EnsureLightningSettings();

        // DEBUG: Force lightning visible for testing
        if (settings.forceShowLightning && lightningImage != null)
        {
            lightningImage.gameObject.SetActive(true);

            Color c = lightningImage.color;
            c.a = 1f;
            lightningImage.color = c;
            LogDebug("🔦 FORCE SHOW LIGHTNING enabled - Lightning should be visible!");
            return;
        }

        if (!enableLightning || lightningImage == null)
        {
            if (lightningImage == null && Input.GetKeyDown(KeyCode.L))
            {
                LogDebug("WARNING: Cannot trigger lightning - Lightning Image is null!", true);
            }
            return;
        }

        // Check if current weather supports lightning
        bool wasStormy = isStormyOrThunderstorm;
        isStormyOrThunderstorm = (currentWeather == Weather.Stormy ||
                                  currentWeather == Weather.Thunderstorm);

        // Log weather state changes
        if (wasStormy != isStormyOrThunderstorm)
        {
            if (isStormyOrThunderstorm)
            {
                LogDebug($"⚡ Weather changed to {currentWeather} - Lightning activated!");
            }
            else
            {
                LogDebug($"Weather changed to {currentWeather} - Lightning deactivated");
                ResetLightning();
            }
        }

        // Manual test trigger via keyboard
        if (Input.GetKeyDown(KeyCode.L))
        {
            LogDebug("🔑 'L' key pressed - Manually triggering lightning");
            TriggerLightning();
            return;
        }

        // Manual test trigger via button (handled by public method)
        if (settings.forceLightning)
        {
            LogDebug("🔘 Force lightning button triggered via inspector");
            TriggerLightning();
            settings.forceLightning = false;
            return;
        }

        // Only process lightning during stormy weather
        if (!isStormyOrThunderstorm)
        {
            if (lightningState != LightningState.Idle)
            {
                LogDebug($"Weather not stormy, resetting lightning (State: {lightningState})");
                StopAllCoroutines();
                HideLightning();
                lightningState = LightningState.Idle;
            }
            return;
        }

        // Lightning timer logic
        if (lightningState == LightningState.Idle)
        {
            timeUntilNextStrike -= Time.deltaTime;
            if (timeUntilNextStrike <= 0f)
            {
                LogDebug($"⏰ Timer triggered - Next lightning strike after {timeUntilNextStrike:F2}s");
                TriggerLightning();
            }
        }
    }


    // Public properties used across project
    public Weather CurrentWeather => currentWeather;
    public int CurrentDayIndex => currentDayIndex;
    public int CurrentYear => currentYear;
    public Climate CurrentClimate => currentClimate;
    public WeatherForecastData ForecastData => currentForecast;

    // Generate a new forecast for a year and climate
    public void GenerateYearlyForecast(Climate climate, int year)
    {
        currentClimate = climate;
        currentYear = year;
        var baseForecast = new Weather[daysPerYear];
        for (int i = 0; i < daysPerYear; i++)
        {
            float p = Random.value;
            baseForecast[i] = SampleBaseForClimate(climate, p);
            if (Random.value < 0.12f)
                baseForecast[i] = GetRandomNeighbor(baseForecast[i]);
        }

        currentForecast = new WeatherForecastData(daysPerYear);
        currentForecast.SetBaseForecast(baseForecast);
        currentDayIndex = 0;
        currentWeather = currentForecast.GetActiveWeather(0);

        InsertRareEvents();
    }

    private Weather SampleBaseForClimate(Climate climate, float p)
    {
        float s = weightSunny, r = weightRainy, sn = weightSnowy, c = weightCloudy, st = weightStormy;
        switch (climate)
        {
            case Climate.Arctic:
                sn *= 4; s *= 0.3f; c *= 1.2f; break;
            case Climate.mediterane:
                r *= 1.4f; s *= 1.1f; st *= 1.2f; break;
            case Climate.tropic:
                r *= 2f; s *= 0.1f; break;
            case Climate.moderate:
            default:
                break;
        }
        float total = s + r + sn + c + st;
        float t = p * total;
        if (t < s) return Weather.Sunny; t -= s;
        if (t < r) return Weather.Rainy; t -= r;
        if (t < sn) return Weather.Snowy; t -= sn;
        if (t < c) return Weather.Cloudy; return Weather.Stormy;
    }

    private Weather GetRandomNeighbor(Weather w)
    {
        switch (w)
        {
            case Weather.Sunny: return Random.value < 0.6f ? Weather.Cloudy : Weather.Windy;
            case Weather.Rainy: return Random.value < 0.6f ? Weather.Drizzle : Weather.Stormy;
            case Weather.Snowy: return Weather.Sleet;
            default: return Weather.Cloudy;
        }
    }

    private void InsertRareEvents()
    {
        // Volcanoes
        for (int i = 0; i < expectedVolcanoesPerYear; i++)
        {
            int d = Random.Range(0, daysPerYear);
            currentForecast.dailyForecast[d] = Weather.Vulcano;
            currentForecast.isPlayerModified[d] = false;
        }

        // Floods on rainy/stormy days
        int wanted = Mathf.Clamp(expectedFloodsPerYear, 0, 10);
        int placed = 0, attempts = 0;
        while (placed < wanted && attempts < 200)
        {
            attempts++;
            int d = Random.Range(0, daysPerYear);
            if (currentForecast.dailyForecast[d] == Weather.Rainy || currentForecast.dailyForecast[d] == Weather.Stormy)
            {
                currentForecast.dailyForecast[d] = Weather.Flood;
                currentForecast.isPlayerModified[d] = false;
                placed++;
            }
        }
    }

    // Compatibility APIs used by UI and other systems
    public Weather[] GetForecast(int days)
    {
        var outArr = new Weather[days];
        for (int i = 0; i < days; i++)
        {
            int idx = currentDayIndex + i;
            if (idx >= 0 && idx < currentForecast.dailyForecast.Length) outArr[i] = currentForecast.GetActiveWeather(idx);
            else outArr[i] = currentForecast.GetActiveWeather(currentForecast.dailyForecast.Length - 1);
        }
        return outArr;
    }

    public void ModifyForecast(int dayIndex, Weather newWeather)
    {
        if (currentForecast == null) return;
        if (dayIndex < 0 || dayIndex >= currentForecast.dailyForecast.Length) return;
        currentForecast.dailyForecast[dayIndex] = newWeather;
        currentForecast.isPlayerModified[dayIndex] = true;
        if (dayIndex == currentDayIndex) currentWeather = newWeather;
    }

    public void ResetForecastDay(int dayIndex)
    {
        if (currentForecast == null) return;
        if (dayIndex < 0 || dayIndex >= currentForecast.dailyForecast.Length) return;
        currentForecast.ResetToBase(dayIndex);
        if (dayIndex == currentDayIndex) currentWeather = currentForecast.GetActiveWeather(dayIndex);
    }

    public void ResetAllForecast()
    {
        if (currentForecast == null) return;
        currentForecast.ResetAllToBase();
        currentWeather = currentForecast.GetActiveWeather(currentDayIndex);
    }

    public bool IsDayModified(int dayIndex) => currentForecast?.IsModified(dayIndex) ?? false;

    public void DetermineWeather(int month)
    {
        if (currentForecast != null && currentDayIndex >= 0 && currentDayIndex < currentForecast.dailyForecast.Length)
            currentWeather = currentForecast.GetActiveWeather(currentDayIndex);
    }

    public void AdvanceDay()
    {
        if (currentForecast == null) return;
        currentDayIndex++;
        if (currentDayIndex >= currentForecast.dailyForecast.Length)
        {
            currentYear++;
            GenerateYearlyForecast(currentClimate, currentYear);
        }
        currentWeather = currentForecast.GetActiveWeather(currentDayIndex);
    }

    public void TriggerLightning()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Lightning] TriggerLightning called in Edit Mode - ignoring");
            return;
        }

        LightningSettings settings = EnsureLightningSettings();

        lightningStrikeCount++;
        Debug.Log($"[Lightning] ⚡ LIGHTNING STRIKE #{lightningStrikeCount} triggered at {Time.time:F2}s");
        Debug.Log($"[Lightning]    Current Weather: {currentWeather}, State: {lightningState}");

        if (lightningImage == null)
        {
            Debug.LogError("[Lightning] ERROR: Lightning Image is null!");
            return;
        }

        // Additional checks
        Debug.Log($"[Lightning]    SpriteRenderer Name: {lightningImage.name}");
        Debug.Log($"[Lightning]    SpriteRenderer Enabled: {lightningImage.enabled}");
        Debug.Log($"[Lightning]    GameObject Active: {lightningImage.gameObject.activeSelf}");

        if (lightningCoroutine != null)
        {
            Debug.Log($"[Lightning]    Stopping existing lightning coroutine (was in state: {lightningState})");
            StopCoroutine(lightningCoroutine);
        }

        lightningCoroutine = StartCoroutine(ShowLightning());
    }

    private IEnumerator ShowLightning()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            yield break;
        }

        LightningSettings settings = EnsureLightningSettings();

        lightningState = LightningState.Flashing;
        Debug.Log($"[Lightning]    ⚡ Lightning flash started (State: Flashing)");

        // CRITICAL: Make sure the image is active and visible
        if (lightningImage == null)
        {
            Debug.LogError("[Lightning] Lightning Image became null!");
            yield break;
        }

        // Force the image to be active
        lightningImage.gameObject.SetActive(true);
        lightningImage.enabled = true;

        Debug.Log($"[Lightning]    Lightning image activated: {lightningImage.gameObject.activeSelf}");
        Debug.Log($"[Lightning]    Image enabled: {lightningImage.enabled}");
        Debug.Log($"[Lightning]    Image Color before: {lightningImage.color}");

        // Randomize the flash pattern
        int flashCount = Random.Range(1, 4);
        float baseAlpha = Random.Range(settings.minAlpha, settings.maxAlpha);
        Debug.Log($"[Lightning]    Flash pattern: {flashCount} flashes, peak alpha: {baseAlpha:F2}");

        for (int i = 0; i < flashCount; i++)
        {
            float flashDuration = Random.Range(settings.minFlashDuration,
                                              settings.maxFlashDuration);
            float fadeDuration = Random.Range(settings.minFadeDuration,
                                             settings.maxFadeDuration);

            Debug.Log($"[Lightning]    Flash {i + 1}/{flashCount}: FadeIn: {fadeDuration:F3}s, Hold: {flashDuration:F3}s");

            // Fade in quickly
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, baseAlpha, elapsed / fadeDuration);
                SetLightningAlpha(alpha);
                yield return null;
            }

            // Hold at peak for flash duration
            SetLightningAlpha(baseAlpha);
            Debug.Log($"[Lightning]    Flash {i + 1} PEAK: Alpha = {baseAlpha:F2}, Color: {lightningImage.color}");
            yield return new WaitForSeconds(flashDuration);

            // Fade out
            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(baseAlpha, 0f, elapsed / fadeDuration);
                SetLightningAlpha(alpha);
                yield return null;
            }

            // Brief pause between flashes
            if (i < flashCount - 1)
            {
                float pauseDuration = Random.Range(0.02f, 0.06f);
                SetLightningAlpha(0f);
                Debug.Log($"[Lightning]    Pausing between flashes: {pauseDuration:F3}s");
                yield return new WaitForSeconds(pauseDuration);
            }
        }

        // Ensure lightning is fully hidden
        HideLightning();
        lightningState = LightningState.CoolingDown;
        Debug.Log($"[Lightning]    Lightning flash complete (State: CoolingDown)");

        // Small cooldown before next strike
        float cooldown = Random.Range(0.2f, 0.8f);
        Debug.Log($"[Lightning]    Cooldown: {cooldown:F2}s before next strike");
        yield return new WaitForSeconds(cooldown);

        lightningState = LightningState.Idle;
        ResetLightningTimer();
        lightningCoroutine = null;
        Debug.Log($"[Lightning]    Lightning ready for next strike (State: Idle)");
    }

    private void SetLightningAlpha(float alpha)
    {
        if (!Application.isPlaying)
        {
            return;
        }

        SpriteRenderer lightningImage = ResolveLightningImage();
        if (lightningImage != null)
        {
            float clampedAlpha = Mathf.Clamp01(alpha);
            Color c = lightningImage.color;
            c.a = clampedAlpha;
            lightningImage.color = c;

            // CRITICAL: Force the renderer to be active if alpha > 0
            if (clampedAlpha > 0.01f)
            {
                if (!lightningImage.gameObject.activeSelf)
                {
                    Debug.LogWarning($"[Lightning]    ⚠️ GameObject was inactive but alpha > 0 - Activating!");
                    lightningImage.gameObject.SetActive(true);
                }
                if (!lightningImage.enabled)
                {
                    Debug.LogWarning($"[Lightning]    ⚠️ Renderer was disabled but alpha > 0 - Enabling!");
                    lightningImage.enabled = true;
                }
            }
        }
        else
        {
            Debug.LogError("[Lightning] ERROR: Cannot set alpha - lightningImage is null!");
        }
    }

    private void HideLightning()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            return;
        }

        SetLightningAlpha(0f);

        if (lightningImage != null)
        {
            lightningImage.gameObject.SetActive(false);
            Debug.Log($"[Lightning]    Lightning hidden (GameObject deactivated)");
        }
    }

    private void ResetLightningTimer()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            return;
        }

        LightningSettings settings = EnsureLightningSettings();
        float baseDelay = Random.Range(settings.minTimeBetweenStrikes,
                                      settings.maxTimeBetweenStrikes);

        if (isStormyOrThunderstorm)
        {
            timeUntilNextStrike = baseDelay * settings.stormyFrequencyMultiplier;
            Debug.Log($"[Lightning]    Timer reset: {timeUntilNextStrike:F2}s (Stormy - {baseDelay:F2}s * {settings.stormyFrequencyMultiplier:F2})");
        }
        else
        {
            timeUntilNextStrike = baseDelay;
            Debug.Log($"[Lightning]    Timer reset: {timeUntilNextStrike:F2}s (Normal)");
        }
    }

    public void ManualLightningTest()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Lightning] ManualLightningTest called in Edit Mode - Please enter Play Mode to test");
            return;
        }

        Debug.Log("[Lightning] 🔘 MANUAL LIGHTNING TEST triggered via public method");
        Debug.Log($"[Lightning]    Current Weather: {currentWeather}");
        Debug.Log($"[Lightning]    Lightning Enabled: {enableLightning}");
        Debug.Log($"[Lightning]    Lightning Image: {(lightningImage != null ? lightningImage.name : "NULL")}");

        if (lightningImage != null)
        {
            TriggerLightning();
        }
        else
        {
            Debug.LogError("[Lightning] ERROR: Lightning Image is not assigned!");
        }
    }

    public void SetTestLightningAlpha(float alpha)
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Lightning] SetTestLightningAlpha called in Edit Mode - Please enter Play Mode to test");
            return;
        }

        Debug.Log($"[Lightning] 🎛️ Setting test alpha to: {alpha:F2}");

        if (lightningImage != null)
        {
            // Force enable for testing
            lightningImage.gameObject.SetActive(true);
            lightningImage.enabled = true;
            SetLightningAlpha(alpha);

            if (alpha > 0f)
            {
                Debug.Log($"[Lightning]    Lightning visible with alpha: {alpha:F2}");
                Debug.Log($"[Lightning]    Image Color: {lightningImage.color}");
                Debug.Log($"[Lightning]    Image Active: {lightningImage.gameObject.activeSelf}");
                Debug.Log($"[Lightning]    Image Enabled: {lightningImage.enabled}");
            }
            else
            {
                Debug.Log($"[Lightning]    Lightning hidden (alpha: 0)");
                lightningImage.gameObject.SetActive(false);
            }
        }
        else
        {
            Debug.LogError("[Lightning] ERROR: Cannot set alpha - lightningImage is null!");
        }
    }

    public void ResetLightning()
    {
        // Only run in Play Mode
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Lightning] ResetLightning called in Edit Mode - Please enter Play Mode to test");
            return;
        }

        Debug.Log("[Lightning] 🔄 RESET LIGHTNING called");

        StopAllCoroutines();
        HideLightning();
        lightningState = LightningState.Idle;
        lightningCoroutine = null;
        ResetLightningTimer();

        Debug.Log($"[Lightning]    Lightning reset complete - State: {lightningState}");
    }
}