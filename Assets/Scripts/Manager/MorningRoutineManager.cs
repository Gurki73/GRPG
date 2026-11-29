using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MorningRoutineManager : MonoBehaviour
{
    public static MorningRoutineManager Instance;

    // Public data classes
    public class MorningBriefingData
    {
        public string date;
        public string month;
        public string season;
        public int year;
        public string zodiac;
        public Weather weather;
        public float horoscopeLuck;
        public string horoscopeDescription;
        public Dictionary<string, float> categoryLuck;
        public List<string> warnings;
        public List<string> newInfo;
    }

    public class MorningDecisionData
    {
        // We'll add properties later
    }

    void Awake()
    {
        if (Instance != null)
            Destroy(gameObject);
        else
            Instance = this;
    }

    void Update()
    {
        // Press T to test the morning routine (only in debug builds)
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.T))
        {
            TestMorningRoutine();
        }
        if (Input.GetKeyDown(KeyCode.Y)) // New key for sleep test
        {
            TestSleep();
        }
#endif
    }

    public MorningBriefingData CompileBriefingData()
    {
        var data = new MorningBriefingData();

        // Date info
        data.date = $"{TimeManager.GetCurrentDayIndexWeekName()} - Day {TimeManager.CurrentDay}";
        data.month = TimeManager.GetCurrentMonthName();
        data.season = TimeManager.GetCurrentSeasonName();
        data.year = TimeManager.CurrentYear;
        data.zodiac = TimeManager.GetCurrentZodiacName();

        // Weather
        if (WeatherManager.Instance != null)
            data.weather = WeatherManager.Instance.CurrentWeather;

        // Horoscope
        if (HoroscopeManager.Instance != null)
        {
            string currentZodiacName = TimeManager.GetCurrentZodiacName();
            data.horoscopeLuck = HoroscopeManager.Instance.GetLuckForZodiacName(currentZodiacName);
            data.horoscopeDescription = HoroscopeManager.Instance.GetHoroscopeDescription(currentZodiacName);

            // Get category-specific luck
            data.categoryLuck = new Dictionary<string, float>
            {
                ["love"] = HoroscopeManager.Instance.GetHoroscopeRating(currentZodiacName, LuckCategory.Love),
                ["travel"] = HoroscopeManager.Instance.GetHoroscopeRating(currentZodiacName, LuckCategory.Travel),
                ["combat"] = HoroscopeManager.Instance.GetHoroscopeRating(currentZodiacName, LuckCategory.Combat),
                ["wealth"] = HoroscopeManager.Instance.GetHoroscopeRating(currentZodiacName, LuckCategory.Wealth),
                ["crafting"] = HoroscopeManager.Instance.GetHoroscopeRating(currentZodiacName, LuckCategory.Crafting),
                ["health"] = HoroscopeManager.Instance.GetHoroscopeRating(currentZodiacName, LuckCategory.Health)
            };
        }
        else
        {
            data.horoscopeLuck = 0.7f;
            data.horoscopeDescription = "Horoscope data unavailable.";
            data.categoryLuck = new Dictionary<string, float>
            {
                ["love"] = 0.7f,
                ["travel"] = 0.7f,
                ["combat"] = 0.7f,
                ["wealth"] = 0.7f,
                ["crafting"] = 0.7f,
                ["health"] = 0.7f
            };
        }

        // Warnings
        data.warnings = GetWarnings();

        // New info
        data.newInfo = GetNewInfo();

        return data;
    }

    public void StartMorningRoutine()
    {
        Debug.Log("Morning Routine Started!");
        // Phase 1: Simulation
        // TimeManager.GoToSleep(); // We'll uncomment this later

        // Phase 2: Briefing
        var briefingData = CompileBriefingData();
        // ShowBriefingUI(briefingData);

        // Phase 3: Decisions
        // (UI waits for player input)
    }

    public void OnAdventureStarted(MorningDecisionData decisions)
    {
        // ApplyDecisions(decisions);
        // StateManager.Instance.PopState();
        Debug.Log("Adventure Started!");
    }

    public void TestMorningRoutine()
    {
        Debug.Log("=== TESTING MORNING ROUTINE ===");

        // Check if we have WeatherManager
        if (WeatherManager.Instance != null)
        {
            Weather todayWeather = WeatherManager.Instance.CurrentWeather;
            Debug.Log($"Today's weather: {todayWeather}");
        }
        else
        {
            Debug.LogWarning("WeatherManager instance not found!");
        }

        // Check TimeManager
        Debug.Log($"Current Day: {TimeManager.CurrentDay}");
        Debug.Log($"Day Name: {TimeManager.GetCurrentDayIndexWeekName()}");
        Debug.Log($"Current Month: {TimeManager.GetCurrentMonthName()}");
        Debug.Log($"Current Season: {TimeManager.GetCurrentSeasonName()}");
        Debug.Log($"Current Zodiac: {TimeManager.GetCurrentZodiacName()}");

        // Check HoroscopeManager
        if (HoroscopeManager.Instance != null)
        {
            string currentZodiacName = TimeManager.GetCurrentZodiacName();
            float luck = HoroscopeManager.Instance.GetLuckForZodiacName(currentZodiacName);
            Debug.Log($"Today's Horoscope ({currentZodiacName}): {luck:F2} - {HoroscopeManager.Instance.GetHoroscopeDescription(currentZodiacName)}");

            // Show category luck
            string[] categories = { "love", "travel", "combat", "wealth", "crafting", "health" };
            foreach (string category in categories)
            {
                Debug.Log($"  {category}: checking...");
            }
        }
        else
        {
            Debug.LogWarning("HoroscopeManager instance not found!");
        }

        int activeCharIndex = 0;
        if (WorldStateManager.Instance != null)
        {
            activeCharIndex = WorldStateManager.Instance.getActiveCharacter();
            Debug.Log($"Active Character Index: {activeCharIndex}");
        }

        // Check HoroscopeManager
        if (HoroscopeManager.Instance != null)
        {
            string currentZodiacName = TimeManager.GetCurrentZodiacName();
            float luck = HoroscopeManager.Instance.GetLuckForZodiacName(currentZodiacName);
            Debug.Log($"Today's Horoscope ({currentZodiacName}): {luck:F2}");

            // Try to get party member zodiac if we can
            if (WorldStateManager.Instance != null && WorldStateManager.Instance.partyMembers != null)
            {
                // Check if we have party members
                var party = WorldStateManager.Instance.partyMembers;
                if (activeCharIndex < party.Length)
                {
                    Person activePerson = party[activeCharIndex];
                    if (activePerson != null)
                    {
                        Debug.Log($"Active Party Member: {activePerson.name}");
                        // If Person has a zodiac field, we can use it
                        // But we need to check what's available in Person class
                    }
                }
            }
        }

        Debug.Log("=== END TEST ===");
    }

    public void TestSleep()
    {
        Debug.Log("=== BEFORE SLEEP ===");
        Debug.Log($"Day: {TimeManager.CurrentDay}");
        Debug.Log($"Month: {TimeManager.GetCurrentMonthName()}");
        Debug.Log($"Season: {TimeManager.GetCurrentSeasonName()}");
        Debug.Log($"Time: {TimeManager.GetCurrentTime()}:00");

        // Call GoToSleep
        TimeManager.GoToSleep();

        Debug.Log("=== AFTER SLEEP ===");
        Debug.Log($"Day: {TimeManager.CurrentDay}");
        Debug.Log($"Month: {TimeManager.GetCurrentMonthName()}");
        Debug.Log($"Season: {TimeManager.GetCurrentSeasonName()}");
        Debug.Log($"Time: {TimeManager.GetCurrentTime()}:00");
    }

    private List<string> GetWarnings()
    {
        var warnings = new List<string>();

        // Check visa
        if (!TimeManager.HasValidVisa())
            warnings.Add("⚠️ VISA EXPIRED! Get to an embassy!");
        else if (TimeManager.GetVisaDaysLeft() <= 3)
            warnings.Add($"⚠️ Visa expires in {TimeManager.GetVisaDaysLeft()} days!");

        return warnings;
    }

    private List<string> GetNewInfo()
    {
        var info = new List<string>();

        // Check for events, mail, etc.
        // This will be filled in later

        return info;
    }

    private bool TryGetWesternZodiacFromTime(out Zodiac.Zodiacs westernZodiac)
    {
        string zodiacName = TimeManager.GetCurrentZodiacName();
        return System.Enum.TryParse<Zodiac.Zodiacs>(zodiacName, true, out westernZodiac);
    }
}