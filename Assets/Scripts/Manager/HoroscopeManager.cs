using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class HoroscopeManager : MonoBehaviour
{
    public static HoroscopeManager Instance { get; private set; }

    [Header("Planet Data")]
    [SerializeField] private List<Planet> planetData;

    [Header("Zodiac Data")]
    [SerializeField] private List<Zodiac> zodiacData;

    [Header("Current Positions")]
    [SerializeField] private Dictionary<Planet, float> planetPositions; // Degrees 0-360
    [SerializeField] private Dictionary<Zodiac.Zodiacs, float> dailyLuck;

    [Header("Visual References")]
    [SerializeField] private GameObject planetContainer; // For observatory UI

    private Dictionary<Planet.PlanetType, Planet> planetLookup;
    private Dictionary<Zodiac.Zodiacs, Zodiac> zodiacLookup;

    // Events
    public event Action OnHoroscopesGenerated;
    public event Action<Planet.PlanetType, float> OnPlanetMoved;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;

        BuildLookupTables();
        InitializePlanetPositions();
    }

    private void OnEnable()
    {
        TimeManager.OnDayAdvanced += GenerateDailyHoroscopes;
    }

    private void OnDisable()
    {
        TimeManager.OnDayAdvanced -= GenerateDailyHoroscopes;
    }

    private void Start()
    {
        GenerateDailyHoroscopes();
    }

    private void BuildLookupTables()
    {
        planetLookup = new Dictionary<Planet.PlanetType, Planet>();
        foreach (var planet in planetData)
        {
            if (!planetLookup.ContainsKey(planet.planetType))
                planetLookup[planet.planetType] = planet;
        }

        zodiacLookup = new Dictionary<Zodiac.Zodiacs, Zodiac>();
        foreach (var zodiac in zodiacData)
        {
            if (!zodiacLookup.ContainsKey(zodiac.zodiacSign))
                zodiacLookup[zodiac.zodiacSign] = zodiac;
        }
    }

    private void InitializePlanetPositions()
    {
        planetPositions = new Dictionary<Planet, float>();

        // Seed based on current date so it's deterministic
        int seed = TimeManager.CurrentDay + (TimeManager.CurrentYear * 100);
        System.Random rand = new System.Random(seed);

        foreach (var planet in planetData)
        {
            float position = (float)rand.Next(0, 360);
            planetPositions[planet] = position;
        }
    }

    public void GenerateDailyHoroscopes()
    {
        Debug.Log("=== GENERATING DAILY HOROSCOPES ===");

        // Advance all planets
        AdvancePlanets();

        // Calculate luck for each zodiac
        dailyLuck = new Dictionary<Zodiac.Zodiacs, float>();

        foreach (var zodiac in zodiacData)
        {
            float luck = CalculateZodiacLuck(zodiac);
            dailyLuck[zodiac.zodiacSign] = luck;

            // Debug
            Debug.Log($"{zodiac.zodiacSign}: {luck:F2} luck");
        }

        OnHoroscopesGenerated?.Invoke();
        Debug.Log("=== HOROSCOPES GENERATED ===");
    }

    private void AdvancePlanets()
    {
        foreach (var planet in planetData)
        {
            if (planetPositions.ContainsKey(planet))
            {
                float newPosition = planetPositions[planet] + planet.baseSpeed;
                if (newPosition >= 360f)
                    newPosition -= 360f;
                planetPositions[planet] = newPosition;
            }
        }
    }

    private float CalculateZodiacLuck(Zodiac zodiac)
    {
        float totalLuck = 0f;
        int factors = 0;

        // 1. Check ruling planet position
        Planet rulingPlanet = GetRulingPlanet(zodiac);
        if (rulingPlanet != null)
        {
            float rulingPos = planetPositions[rulingPlanet];
            Zodiac.Zodiacs rulingZodiac = GetZodiacFromDegree(rulingPos);
            float compatibility = GetZodiacCompatibility(zodiac.zodiacSign, rulingZodiac);
            totalLuck += compatibility * 1.5f; // Ruling planet has 1.5x weight
            factors++;
        }

        // 2. Venus influence (Love, Beauty)
        Planet venus = planetLookup[Planet.PlanetType.Venus];
        if (venus != null)
        {
            float venusPos = planetPositions[venus];
            Zodiac.Zodiacs venusZodiac = GetZodiacFromDegree(venusPos);
            float compatibility = GetZodiacCompatibility(zodiac.zodiacSign, venusZodiac);
            totalLuck += compatibility;
            factors++;
        }

        // 3. Mars influence (Combat, Energy)
        Planet mars = planetLookup[Planet.PlanetType.Mars];
        if (mars != null)
        {
            float marsPos = planetPositions[mars];
            Zodiac.Zodiacs marsZodiac = GetZodiacFromDegree(marsPos);
            float compatibility = GetZodiacCompatibility(zodiac.zodiacSign, marsZodiac);
            totalLuck += compatibility;
            factors++;
        }

        // 4. Mercury influence (Travel, Commerce)
        Planet mercury = planetLookup[Planet.PlanetType.Mercury];
        if (mercury != null)
        {
            float mercuryPos = planetPositions[mercury];
            Zodiac.Zodiacs mercuryZodiac = GetZodiacFromDegree(mercuryPos);
            float compatibility = GetZodiacCompatibility(zodiac.zodiacSign, mercuryZodiac);
            totalLuck += compatibility;
            factors++;
        }

        // 5. Jupiter influence (Wealth, Expansion)
        Planet jupiter = planetLookup[Planet.PlanetType.Jupiter];
        if (jupiter != null)
        {
            float jupiterPos = planetPositions[jupiter];
            Zodiac.Zodiacs jupiterZodiac = GetZodiacFromDegree(jupiterPos);
            float compatibility = GetZodiacCompatibility(zodiac.zodiacSign, jupiterZodiac);
            totalLuck += compatibility;
            factors++;
        }

        // 6. Saturn influence (Discipline, Challenges)
        Planet saturn = planetLookup[Planet.PlanetType.Saturn];
        if (saturn != null)
        {
            float saturnPos = planetPositions[saturn];
            Zodiac.Zodiacs saturnZodiac = GetZodiacFromDegree(saturnPos);
            float compatibility = GetZodiacCompatibility(zodiac.zodiacSign, saturnZodiac);
            totalLuck += compatibility;
            factors++;
        }

        // 7. Moon influence (Emotions, Health)
        Planet moon = planetLookup[Planet.PlanetType.Moon];
        if (moon != null)
        {
            float moonPos = planetPositions[moon];
            Zodiac.Zodiacs moonZodiac = GetZodiacFromDegree(moonPos);
            float compatibility = GetZodiacCompatibility(zodiac.zodiacSign, moonZodiac);
            totalLuck += compatibility;
            factors++;
        }

        return totalLuck / factors; // Average
    }

    private Planet GetRulingPlanet(Zodiac zodiac)
    {
        // Map zodiac to ruling planet
        switch (zodiac.zodiacSign)
        {
            case Zodiac.Zodiacs.Aries:
            case Zodiac.Zodiacs.Scorpio:
                return planetLookup[Planet.PlanetType.Mars];
            case Zodiac.Zodiacs.Taurus:
            case Zodiac.Zodiacs.Libra:
                return planetLookup[Planet.PlanetType.Venus];
            case Zodiac.Zodiacs.Gemini:
            case Zodiac.Zodiacs.Virgo:
                return planetLookup[Planet.PlanetType.Mercury];
            case Zodiac.Zodiacs.Cancer:
                return planetLookup[Planet.PlanetType.Moon];
            case Zodiac.Zodiacs.Leo:
                return planetLookup[Planet.PlanetType.Sun];
            case Zodiac.Zodiacs.Sagittarius:
                return planetLookup[Planet.PlanetType.Jupiter];
            case Zodiac.Zodiacs.Capricorn:
                return planetLookup[Planet.PlanetType.Saturn];
            case Zodiac.Zodiacs.Aquarius:
                return planetLookup[Planet.PlanetType.Uranus];
            case Zodiac.Zodiacs.Pisces:
                return planetLookup[Planet.PlanetType.Neptune];
            default:
                return null;
        }
    }

    private Zodiac.Zodiacs GetZodiacFromDegree(float degrees)
    {
        int signIndex = Mathf.FloorToInt(degrees / 30f);
        signIndex = signIndex % 12;

        // Map index to zodiac enum
        return (Zodiac.Zodiacs)signIndex;
    }

    private float GetZodiacCompatibility(Zodiac.Zodiacs sign1, Zodiac.Zodiacs sign2)
    {
        if (sign1 == sign2)
            return 1.5f; // Same sign - excellent

        Zodiac zodiac1 = zodiacLookup[sign1];
        Zodiac zodiac2 = zodiacLookup[sign2];

        // Use the built-in strongAgainst/weakAgainst system
        if (zodiac1.strongAgainst == sign2)
            return 1.2f; // Strong against - good
        if (zodiac1.weakAgainst == sign2)
            return 0.4f; // Weak against - bad

        // Check element compatibility
        if (zodiac1.element == zodiac2.element)
            return 1.2f; // Same element - good

        // Check complementary elements
        if ((zodiac1.element == Zodiac.Element.Fire && zodiac2.element == Zodiac.Element.Air) ||
            (zodiac1.element == Zodiac.Element.Air && zodiac2.element == Zodiac.Element.Fire))
            return 1.2f;
        if ((zodiac1.element == Zodiac.Element.Earth && zodiac2.element == Zodiac.Element.Water) ||
            (zodiac1.element == Zodiac.Element.Water && zodiac2.element == Zodiac.Element.Earth))
            return 1.2f;

        // Check opposing elements
        if ((zodiac1.element == Zodiac.Element.Fire && zodiac2.element == Zodiac.Element.Water) ||
            (zodiac1.element == Zodiac.Element.Water && zodiac2.element == Zodiac.Element.Fire))
            return 0.4f;
        if ((zodiac1.element == Zodiac.Element.Earth && zodiac2.element == Zodiac.Element.Air) ||
            (zodiac1.element == Zodiac.Element.Air && zodiac2.element == Zodiac.Element.Earth))
            return 0.4f;

        return 0.7f; // Neutral
    }

    // Public API methods
    public float GetLuckForZodiac(Zodiac.Zodiacs zodiac)
    {
        if (dailyLuck == null || !dailyLuck.ContainsKey(zodiac))
            return 0.7f; // Default neutral

        return dailyLuck[zodiac];
    }

    public float GetLuckForZodiacName(string zodiacName)
    {
        if (Enum.TryParse<Zodiac.Zodiacs>(zodiacName, true, out Zodiac.Zodiacs zodiac))
        {
            return GetLuckForZodiac(zodiac);
        }
        return 0.7f;
    }

    public float GetHoroscopeRating(string zodiacName, LuckCategory category)
    {
        if (Enum.TryParse<Zodiac.Zodiacs>(zodiacName, true, out Zodiac.Zodiacs zodiac))
        {
            return GetHoroscopeRating(zodiac, category);
        }
        return 0.7f;
    }

    public string GetHoroscopeDescription(string zodiacName)
    {
        if (Enum.TryParse<Zodiac.Zodiacs>(zodiacName, true, out Zodiac.Zodiacs zodiac))
        {
            return GetHoroscopeDescription(zodiac);
        }
        return "Horoscope data unavailable for this zodiac.";
    }

    public float GetHoroscopeRating(Zodiac.Zodiacs zodiac, LuckCategory category)
    {
        float baseLuck = GetLuckForZodiac(zodiac);

        // Get planet influence for this category
        float influence = 0f;

        switch (category)
        {
            case LuckCategory.Love:
                influence = GetPlanetInfluence(Planet.PlanetType.Venus, zodiac);
                break;
            case LuckCategory.Travel:
                influence = GetPlanetInfluence(Planet.PlanetType.Mercury, zodiac);
                break;
            case LuckCategory.Combat:
                influence = GetPlanetInfluence(Planet.PlanetType.Mars, zodiac);
                break;
            case LuckCategory.Wealth:
                influence = GetPlanetInfluence(Planet.PlanetType.Jupiter, zodiac);
                break;
            case LuckCategory.Crafting:
                influence = (GetPlanetInfluence(Planet.PlanetType.Venus, zodiac) +
                            GetPlanetInfluence(Planet.PlanetType.Mercury, zodiac)) / 2f;
                break;
            case LuckCategory.Health:
                influence = (GetPlanetInfluence(Planet.PlanetType.Moon, zodiac) +
                            GetPlanetInfluence(Planet.PlanetType.Saturn, zodiac)) / 2f;
                break;
            case LuckCategory.Social:
                influence = (GetPlanetInfluence(Planet.PlanetType.Sun, zodiac) +
                            GetPlanetInfluence(Planet.PlanetType.Venus, zodiac)) / 2f;
                break;
            case LuckCategory.Knowledge:
                influence = (GetPlanetInfluence(Planet.PlanetType.Mercury, zodiac) +
                            GetPlanetInfluence(Planet.PlanetType.Jupiter, zodiac)) / 2f;
                break;
            case LuckCategory.Adventure:
                influence = (GetPlanetInfluence(Planet.PlanetType.Mars, zodiac) +
                            GetPlanetInfluence(Planet.PlanetType.Jupiter, zodiac)) / 2f;
                break;
            case LuckCategory.Mystery:
                influence = (GetPlanetInfluence(Planet.PlanetType.Pluto, zodiac) +
                            GetPlanetInfluence(Planet.PlanetType.Neptune, zodiac)) / 2f;
                break;
        }

        return Mathf.Clamp(baseLuck + influence, 0.1f, 1.9f);
    }

    private float GetPlanetInfluence(Planet.PlanetType planetType, Zodiac.Zodiacs zodiac)
    {
        Planet planet = planetLookup[planetType];
        if (planet == null || !planetPositions.ContainsKey(planet))
            return 0f;

        float planetPos = planetPositions[planet];
        Zodiac.Zodiacs planetZodiac = GetZodiacFromDegree(planetPos);
        float compatibility = GetZodiacCompatibility(zodiac, planetZodiac);

        // Convert 0.4-1.5 range to -0.3 to +0.3 influence
        return (compatibility - 1f) * 0.6f;
    }

    public string GetHoroscopeDescription(Zodiac.Zodiacs zodiac)
    {
        float luck = GetLuckForZodiac(zodiac);

        if (luck >= 1.3f)
            return "The stars shine brightly upon you today!";
        else if (luck >= 1.1f)
            return "A favorable alignment brings good fortune.";
        else if (luck >= 0.9f)
            return "A balanced day with gentle cosmic energy.";
        else if (luck >= 0.7f)
            return "The planets offer caution and patience.";
        else
            return "Challenging alignments require resilience today.";
    }

    // Observatory/Player interaction methods
    public void MovePlanet(Planet.PlanetType planetType, int steps)
    {
        Planet planet = planetLookup[planetType];
        if (planet == null || !planetPositions.ContainsKey(planet))
            return;

        float newPosition = planetPositions[planet] + steps;
        if (newPosition >= 360f)
            newPosition -= 360f;
        if (newPosition < 0f)
            newPosition += 360f;

        planetPositions[planet] = newPosition;

        OnPlanetMoved?.Invoke(planetType, newPosition);

        // Regenerate horoscopes after manual movement
        GenerateDailyHoroscopes();
    }

    public void MovePlanetToZodiac(Planet.PlanetType planetType, Zodiac.Zodiacs targetZodiac)
    {
        Planet planet = planetLookup[planetType];
        if (planet == null)
            return;

        // Each zodiac is 30 degrees
        int targetDegree = (int)targetZodiac * 30;

        // Calculate steps needed (moving forward only)
        float currentPos = planetPositions[planet];
        int steps = targetDegree - (int)currentPos;
        if (steps < 0)
            steps += 360;

        MovePlanet(planetType, steps);
    }

    public float GetPlanetPosition(Planet.PlanetType planetType)
    {
        Planet planet = planetLookup[planetType];
        if (planet == null || !planetPositions.ContainsKey(planet))
            return 0f;

        return planetPositions[planet];
    }

    public Zodiac.Zodiacs GetPlanetZodiac(Planet.PlanetType planetType)
    {
        float position = GetPlanetPosition(planetType);
        return GetZodiacFromDegree(position);
    }

    /// <summary>
    /// Gets travel visa modifier based on Mercury's current position vs character's zodiac.
    /// Only Mercury matters for travel permissions/visa.
    /// Returns: +1 if Mercury is in a sign character is STRONG AGAINST
    ///          -1 if Mercury is in a sign character is WEAK AGAINST
    ///           0 if neutral
    /// This bonus/malus applies to the entire visa duration on day of arrival.
    /// </summary>
    public int GetMercuryTravelModifier(Zodiac.Zodiacs characterZodiac)
    {
        Planet mercury = planetLookup[Planet.PlanetType.Mercury];
        if (mercury == null || !planetPositions.ContainsKey(mercury))
            return 0;

        float mercuryPos = planetPositions[mercury];
        Zodiac.Zodiacs mercuryZodiac = GetZodiacFromDegree(mercuryPos);

        // Get character's zodiac data
        Zodiac characterZodiacData = zodiacLookup[characterZodiac];
        if (characterZodiacData == null)
            return 0;

        // Check if Mercury is in a sign character is strong against
        if (characterZodiacData.strongAgainst == mercuryZodiac)
        {
            Debug.Log($"[VISA BONUS] Mercury in {mercuryZodiac}: {characterZodiac} is STRONG AGAINST it! +1 day");
            return 1;
        }

        // Check if Mercury is in a sign character is weak against
        if (characterZodiacData.weakAgainst == mercuryZodiac)
        {
            Debug.Log($"[VISA MALUS] Mercury in {mercuryZodiac}: {characterZodiac} is WEAK AGAINST it! -1 day");
            return -1;
        }

        return 0;
    }
}