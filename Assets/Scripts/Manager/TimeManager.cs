using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public enum DayTime { None, Night, Sunrise, Morning, Noon, Afternoon, Sunset, Evening };
public enum Season { All, Spring, Summer, Fall, Winter };
public enum ZodiacSign { Rat, Ox, Tiger, Rabbit, Dragon, Snake, Horse, Goat, Monkey, Rooster, Dog, Pig };

public static class TimeManager
{
    private static bool isPaused;
    public static event Action OnHourPassed;
    public static event Action<DayTime> OnDayTimeChanged;
    public static event Action OnDayChanged;
    public static event Action OnMonthChanged;
    public static event Action OnYearChanged;
    public static event Action<ZodiacSign> OnZodiacYearChanged;

    private static MonoBehaviour coroutineRunner;
    private static Material BackgroundMaterial;
    private static Material MiddlegroundMaterial;
    private static Material ForegroundMaterial;
    private static Material TilemapMaterial;
    private static float lerpDuration = 30.0f;

    private const string CurrentTimeKey = "CurrentTime";
    private const string CurrentDayKey = "CurrentDay";
    private const string CurrentMonthKey = "CurrentMonth";
    private const string CurrentYearKey = "CurrentYear";
    private const string CurrentWeekDayKey = "CurrentWeekDay";

    private static int dayDuration = 24;
    private static int daysInWeek = 6;
    private static int weeksInMonth = 2;
    private static int daysInMonth = 12; // 6 days × 2 weeks
    private static int monthsInYear = 8; // 2 months per season × 4 seasons

    private const int wakeUpTime = 8;
    private const int sleepTime = 21;

    private const int lastResortSleepTime = 4;

    private static int currentTime;
    private static int calendarDay;
    private static int calendarMonth;
    private static int calendarYear;
    private static int currentWeekDay; // 0-5 (Monday-Saturday)
    private static int visaDaysLeft;

    private static int inGameTimeProgression = 0;

    private static DayTime dayTime;

    public static event Action OnDayAdvanced;


    // Zodiac signs array - cycles every 12 years
    private static readonly ZodiacSign[] zodiacCycle = new ZodiacSign[]
    {
        ZodiacSign.Rat, ZodiacSign.Ox, ZodiacSign.Tiger, ZodiacSign.Rabbit,
        ZodiacSign.Dragon, ZodiacSign.Snake, ZodiacSign.Horse, ZodiacSign.Goat,
        ZodiacSign.Monkey, ZodiacSign.Rooster, ZodiacSign.Dog, ZodiacSign.Pig
    };

    // Month names for 8-month calendar
    private static readonly string[] monthNames = new string[]
{
    "Late Winter",   // Month 1
    "Early Spring",  // Month 2
    "Late Spring",   // Month 3
    "Early Summer",  // Month 4
    "Late Summer",   // Month 5
    "Early Fall",    // Month 6
    "Late Fall",     // Month 7
    "Early Winter"   // Month 8
};

    public static DayTime CurrentDayTime => dayTime;
    public static int CurrentDay => calendarDay;
    public static int CurrentMonth => calendarMonth;
    public static int CurrentYear => calendarYear;
    public static int CurrentWeekDay => currentWeekDay;
    public static ZodiacSign CurrentZodiacYear => GetZodiacForYear(calendarYear);

    static TimeManager()
    {
        LoadLastGameTimestamp();
        dayTime = ResolveDayTimeForHour(currentTime);
    }

    public static void Initialize(MonoBehaviour runner, Material materialBackground,
     Material materialMiddleground, Material materialForeground, Material materialTilemap)
    {
        coroutineRunner = runner;
        BackgroundMaterial = materialBackground;
        MiddlegroundMaterial = materialMiddleground;
        ForegroundMaterial = materialForeground;
        TilemapMaterial = materialTilemap;
        ApplyCurrentDayTimeVisuals();
    }

    private static MonoBehaviour GetCoroutineRunner()
    {
        if (coroutineRunner != null)
            return coroutineRunner;

        if (StateManager.Instance != null)
        {
            coroutineRunner = StateManager.Instance;
            return coroutineRunner;
        }

        Debug.LogError("StateManager.Instance is null. Cannot start TimeManager coroutines.");
        return null;
    }

    public static void UpdateTime(int timeIncrement)
    {

        if (isPaused) return;

        int previousTime = currentTime;
        currentTime += timeIncrement;
        currentTime = NormalizeHour(currentTime);
        PlayerPrefs.SetInt(CurrentTimeKey, currentTime);

        int previousHour = NormalizeHour(previousTime);
        int currentHour = currentTime;

        while (previousHour != currentHour)
        {
            previousHour = NormalizeHour(previousHour + 1);
            OnHourPassed?.Invoke();
        }

        UpdateDayTimeFromCurrentTime();

        switch (currentTime)
        {
            case wakeUpTime:
                // startMorningRoutine()
                break;
            case sleepTime:
                GoToSleep();
                break;
        }
        if (currentTime == lastResortSleepTime)
        {
            Debug.Log("Forcing sleep - player stayed up too late!");
            GoToSleep();
        }
    }

    public static void SetPaused(bool paused)
    {
        isPaused = paused;
    }

    public static void SetInGameTimeProgression(int timeProgression)
    {
        inGameTimeProgression = timeProgression;
    }
    // Overload to accept float multipliers (caller convenience)
    public static void SetInGameTimeProgression(float timeProgression)
    {
        inGameTimeProgression = UnityEngine.Mathf.RoundToInt(timeProgression);
    }

    public static DayTime GetDayTime()
    {
        return dayTime;
    }

    public static DayTime GetTimeOfDay()
    {
        return dayTime;
    }

    public static int GetCurrentDayIndexWeek()
    {
        return currentWeekDay;
    }

    public static string GetCurrentDayIndexWeekName()
    {
        string[] dayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        return dayNames[currentWeekDay % daysInWeek];
    }

    public static Season GetCurrentSeason()
    {
        // 8 months: 2 per season
        // Months 1-2: Winter, 3-4: Spring, 5-6: Summer, 7-8: Fall
        if (calendarMonth >= 1 && calendarMonth <= 2)
            return Season.Winter;
        else if (calendarMonth >= 3 && calendarMonth <= 4)
            return Season.Spring;
        else if (calendarMonth >= 5 && calendarMonth <= 6)
            return Season.Summer;
        else // months 7-8
            return Season.Fall;
    }

    public static string GetCurrentSeasonName()
    {
        return GetCurrentSeason().ToString();
    }

    public static string GetCurrentMonthName()
    {
        if (calendarMonth >= 1 && calendarMonth <= monthNames.Length)
            return monthNames[calendarMonth - 1];
        return "Unknown";
    }

    public static int GetMonthsInSeason(Season season)
    {
        return 2; // Each season has 2 months
    }

    public static int GetSeasonStartMonth(Season season)
    {
        switch (season)
        {
            case Season.Spring: return 1;
            case Season.Summer: return 3;
            case Season.Fall: return 5;
            case Season.Winter: return 7;
            default: return 1;
        }
    }

    public static ZodiacSign GetZodiacForYear(int year)
    {
        // Year 1 is Rat, Year 2 is Ox, etc.
        // Using modulo to handle years beyond 12
        int index = (year - 1) % 12;
        return zodiacCycle[index];
    }

    public static string GetZodiacNameForYear(int year)
    {
        return GetZodiacForYear(year).ToString();
    }

    public static string GetCurrentZodiacName()
    {
        return CurrentZodiacYear.ToString();
    }

    public static void ProgressDayTime()
    {
        if (coroutineRunner == null)
        {
            coroutineRunner = GetCoroutineRunner();
        }
        DayTime previousDayTime = dayTime;
        switch (dayTime)
        {
            case DayTime.Night:
                dayTime = DayTime.Sunrise;
                break;
            case DayTime.Sunrise:
                dayTime = DayTime.Morning;
                break;
            case DayTime.Morning:
                dayTime = DayTime.Noon;
                break;
            case DayTime.Noon:
                dayTime = DayTime.Afternoon;
                break;
            case DayTime.Afternoon:
                dayTime = DayTime.Sunset;
                break;
            case DayTime.Sunset:
                dayTime = DayTime.Evening;
                break;
            case DayTime.Evening:
                dayTime = DayTime.Night;
                break;
        }

        SyncClockWithDayTime();
        ApplyDayTimeTransition(previousDayTime, dayTime);
        OnDayTimeChanged?.Invoke(dayTime);
    }


    static IEnumerator UpdateFlowerTint(Color startColor, Color endColor)
    {
        float elapsedTime = 0f;
        float delay = 2f; // Add a delay to make the flowers change color a few seconds after the background.

        yield return new WaitForSeconds(delay);

        while (elapsedTime < lerpDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / lerpDuration);
            Color lerpedColor = Color.Lerp(startColor, endColor, t);
            ForegroundMaterial.SetColor("_FlowerTintColor", lerpedColor); // Apply to flower material

            yield return null;
        }
        ForegroundMaterial.SetColor("_FlowerTintColor", endColor);
    }

    public static bool HasValidVisa()
    {
        return visaDaysLeft > 0;
    }

    public static int GetVisaDaysLeft()
    {
        return visaDaysLeft;
    }

    public static void GoToSleep()
    {
        OnDayAdvanced?.Invoke();

        currentTime = wakeUpTime;
        PlayerPrefs.SetInt(CurrentTimeKey, currentTime);
        dayTime = ResolveDayTimeForHour(currentTime);

        // Advance the day
        calendarDay += 1;
        currentWeekDay = (currentWeekDay + 1) % daysInWeek;

        PlayerPrefs.SetInt(CurrentDayKey, calendarDay);
        PlayerPrefs.SetInt(CurrentWeekDayKey, currentWeekDay);
        visaDaysLeft -= 1;

        // Check if we've reached the end of the month (12 days)
        if (calendarDay > daysInMonth)
        {
            calendarDay = 1;
            PlayerPrefs.SetInt(CurrentDayKey, calendarDay);
            calendarMonth += 1;
            PlayerPrefs.SetInt(CurrentMonthKey, calendarMonth);
            OnMonthChanged?.Invoke();
        }

        // Check if we've reached the end of the year (8 months)
        if (calendarMonth > monthsInYear)
        {
            calendarMonth = 1;
            PlayerPrefs.SetInt(CurrentMonthKey, calendarMonth);
            calendarYear += 1;
            PlayerPrefs.SetInt(CurrentYearKey, calendarYear);
            OnYearChanged?.Invoke();
            OnZodiacYearChanged?.Invoke(CurrentZodiacYear);
        }

        // Zodiac cycle: reset year if it exceeds 12 (zodiac cycles every 12 years)
        if (calendarYear > 12)
        {
            calendarYear = 1;
            PlayerPrefs.SetInt(CurrentYearKey, calendarYear);
            OnZodiacYearChanged?.Invoke(CurrentZodiacYear);
        }

        OnDayChanged?.Invoke();
    }

    public static bool LoadLastGameTimestamp()
    {
        bool result = PlayerPrefs.HasKey(CurrentTimeKey);
        if (result) { currentTime = PlayerPrefs.GetInt(CurrentTimeKey); }

        result = PlayerPrefs.HasKey(CurrentDayKey);
        if (result) { calendarDay = PlayerPrefs.GetInt(CurrentDayKey); }

        result = PlayerPrefs.HasKey(CurrentMonthKey);
        if (result) { calendarMonth = PlayerPrefs.GetInt(CurrentMonthKey); }

        result = PlayerPrefs.HasKey(CurrentYearKey);
        if (result) { calendarYear = PlayerPrefs.GetInt(CurrentYearKey); }

        result = PlayerPrefs.HasKey(CurrentWeekDayKey);
        if (result) { currentWeekDay = PlayerPrefs.GetInt(CurrentWeekDayKey); }

        if (!result)
        {
            currentTime = 8;
            PlayerPrefs.SetInt(CurrentTimeKey, currentTime);
            calendarDay = 6;
            PlayerPrefs.SetInt(CurrentDayKey, calendarDay);
            calendarMonth = 5;
            PlayerPrefs.SetInt(CurrentMonthKey, calendarMonth);
            calendarYear = 1;
            PlayerPrefs.SetInt(CurrentYearKey, calendarYear);
            currentWeekDay = 0; // Monday
            PlayerPrefs.SetInt(CurrentWeekDayKey, currentWeekDay);
        }

        return result;
    }

    public static int GetCurrentTime()
    {
        return currentTime;
    }

    public static int GetCurrentDay()
    {
        return calendarDay;
    }

    private static void UpdateDayTimeFromCurrentTime()
    {
        DayTime resolvedDayTime = ResolveDayTimeForHour(currentTime);
        if (resolvedDayTime == dayTime)
        {
            return;
        }

        DayTime previousDayTime = dayTime;
        dayTime = resolvedDayTime;

        if (coroutineRunner != null)
        {
            ApplyDayTimeTransition(previousDayTime, dayTime);
        }

        OnDayTimeChanged?.Invoke(dayTime);
    }

    private static void SyncClockWithDayTime()
    {
        currentTime = GetStartHourForDayTime(dayTime);
        PlayerPrefs.SetInt(CurrentTimeKey, currentTime);
    }

    private static int GetStartHourForDayTime(DayTime value)
    {
        switch (value)
        {
            case DayTime.Night:
                return 0;
            case DayTime.Sunrise:
                return 6;
            case DayTime.Morning:
                return 8;
            case DayTime.Noon:
                return 12;
            case DayTime.Afternoon:
                return 15;
            case DayTime.Sunset:
                return 18;
            case DayTime.Evening:
                return 20;
            default:
                return wakeUpTime;
        }
    }

    private static DayTime ResolveDayTimeForHour(int hour)
    {
        hour = NormalizeHour(hour);

        if (hour < 6)
        {
            return DayTime.Night;
        }

        if (hour < 8)
        {
            return DayTime.Sunrise;
        }

        if (hour < 12)
        {
            return DayTime.Morning;
        }

        if (hour < 15)
        {
            return DayTime.Noon;
        }

        if (hour < 18)
        {
            return DayTime.Afternoon;
        }

        if (hour < 20)
        {
            return DayTime.Sunset;
        }

        return DayTime.Evening;
    }

    private static int NormalizeHour(int hour)
    {
        hour %= dayDuration;
        if (hour < 0)
        {
            hour += dayDuration;
        }

        return hour;
    }

    private static void ApplyCurrentDayTimeVisuals()
    {
        if (BackgroundMaterial == null || MiddlegroundMaterial == null || ForegroundMaterial == null || TilemapMaterial == null)
        {
            return;
        }

        switch (dayTime)
        {
            case DayTime.Night:
                BackgroundMaterial.color = ColorManager.NightColor_Background;
                MiddlegroundMaterial.color = ColorManager.NightColor_Middleground;
                ForegroundMaterial.SetColor("_FlowerTintColor", ColorManager.NightColor_Foreground);
                TilemapMaterial.SetColor("_TintColor", ColorManager.NightColor_Background);
                break;
            case DayTime.Sunrise:
                BackgroundMaterial.color = ColorManager.SunriseColor_Background;
                MiddlegroundMaterial.color = ColorManager.SunriseColor_Middleground;
                ForegroundMaterial.SetColor("_FlowerTintColor", ColorManager.SunriseColor_Foreground);
                TilemapMaterial.SetColor("_TintColor", ColorManager.SunriseColor_Background);
                break;
            case DayTime.Morning:
            case DayTime.Noon:
            case DayTime.Afternoon:
                BackgroundMaterial.color = ColorManager.DaylightColor_Background;
                MiddlegroundMaterial.color = ColorManager.DaylightColor_Middleground;
                ForegroundMaterial.SetColor("_FlowerTintColor", ColorManager.DaylightColor_Foreground);
                TilemapMaterial.SetColor("_TintColor", ColorManager.DaylightColor_Background);
                break;
            case DayTime.Sunset:
                BackgroundMaterial.color = ColorManager.SunsetColor_Background;
                MiddlegroundMaterial.color = ColorManager.SunsetColor_Middleground;
                ForegroundMaterial.SetColor("_FlowerTintColor", ColorManager.SunsetColor_Foreground);
                TilemapMaterial.SetColor("_TintColor", ColorManager.SunsetColor_Background);
                break;
            case DayTime.Evening:
                BackgroundMaterial.color = ColorManager.EveningColor_Background;
                MiddlegroundMaterial.color = ColorManager.EveningColor_Middleground;
                ForegroundMaterial.SetColor("_FlowerTintColor", ColorManager.EveningColor_Foreground);
                TilemapMaterial.SetColor("_TintColor", ColorManager.EveningColor_Background);
                break;
        }


    }

    private static void ApplyDayTimeTransition(DayTime previousDayTime, DayTime newDayTime)
    {
        if (BackgroundMaterial == null || MiddlegroundMaterial == null || ForegroundMaterial == null || TilemapMaterial == null)
        {
            return;
        }

        if (previousDayTime == DayTime.Night && newDayTime == DayTime.Sunrise)
        {
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.NightColor_Background, ColorManager.SunriseColor_Background, BackgroundMaterial));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.NightColor_Middleground, ColorManager.SunriseColor_Middleground, MiddlegroundMaterial));
            coroutineRunner.StartCoroutine(UpdateFlowerTint(ColorManager.NightColor_Foreground, ColorManager.SunriseColor_Foreground));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.NightColor_Background, ColorManager.SunriseColor_Background, TilemapMaterial));
            return;
        }

        if (previousDayTime == DayTime.Sunrise && newDayTime == DayTime.Morning)
        {
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.SunriseColor_Background, ColorManager.DaylightColor_Background, BackgroundMaterial));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.SunriseColor_Middleground, ColorManager.DaylightColor_Middleground, MiddlegroundMaterial));
            coroutineRunner.StartCoroutine(UpdateFlowerTint(ColorManager.SunriseColor_Foreground, ColorManager.DaylightColor_Foreground));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.SunriseColor_Background, ColorManager.DaylightColor_Background, TilemapMaterial));
            return;
        }

        if (previousDayTime == DayTime.Afternoon && newDayTime == DayTime.Sunset)
        {
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.DaylightColor_Background, ColorManager.SunsetColor_Background, BackgroundMaterial));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.DaylightColor_Middleground, ColorManager.SunsetColor_Middleground, MiddlegroundMaterial));
            coroutineRunner.StartCoroutine(UpdateFlowerTint(ColorManager.DaylightColor_Foreground, ColorManager.SunsetColor_Foreground));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.DaylightColor_Background, ColorManager.SunsetColor_Background, TilemapMaterial));
            return;
        }

        if (previousDayTime == DayTime.Sunset && newDayTime == DayTime.Evening)
        {
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.SunsetColor_Background, ColorManager.EveningColor_Background, BackgroundMaterial));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.SunsetColor_Middleground, ColorManager.EveningColor_Middleground, MiddlegroundMaterial));
            coroutineRunner.StartCoroutine(UpdateFlowerTint(ColorManager.SunsetColor_Foreground, ColorManager.EveningColor_Foreground));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.SunsetColor_Background, ColorManager.EveningColor_Background, TilemapMaterial));
            return;
        }

        if (previousDayTime == DayTime.Evening && newDayTime == DayTime.Night)
        {
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.EveningColor_Background, ColorManager.NightColor_Background, BackgroundMaterial));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.EveningColor_Middleground, ColorManager.NightColor_Middleground, MiddlegroundMaterial));
            coroutineRunner.StartCoroutine(UpdateFlowerTint(ColorManager.EveningColor_Foreground, ColorManager.NightColor_Foreground));
            coroutineRunner.StartCoroutine(LerpMaterialColor(ColorManager.EveningColor_Background, ColorManager.NightColor_Background, TilemapMaterial));
            return;
        }

        ApplyCurrentDayTimeVisuals();
    }

    static IEnumerator LerpMaterialColor(
    Color startColor,
    Color endColor,
    Material material)
    {
        float elapsedTime = 0f;

        while (elapsedTime < lerpDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / lerpDuration);

            Color lerpedColor = Color.Lerp(startColor, endColor, t);

            if (material.HasProperty("_TintColor"))
                material.SetColor("_TintColor", lerpedColor);
            else
                material.color = lerpedColor;

            yield return null;
        }

        if (material.HasProperty("_TintColor"))
            material.SetColor("_TintColor", endColor);
        else
            material.color = endColor;
    }
}