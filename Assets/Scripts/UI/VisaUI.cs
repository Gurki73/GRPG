using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class VisaUI : MonoBehaviour
{
    [Header("References")]
    public VisaUI instance;
    public Image[] days; // 6 days only
    public Image[] moonphases; // 6 moonphases only

    [Header("Colors")]
    public Color rejectedColor;
    public Color acceptedColor;

    [Header("Icons")]
    public Image[] rejectedIcons;
    public Image[] acceptedIcons;
    public Image[] reasons;
    public Image[] zodiacs;

    [Header("Flags & Faces")]
    public Image CountryFlag;
    public Image westernZodiac;
    public Image chineseZodiac;
    public GameObject Face;

    [Header("Sprites")]
    public Sprite[] allMoonPhases; // 6 phases for 6 days
    public Sprite[] reasonZodiacs;
    public Sprite[] reasonsElemental;
    public Sprite reasonCultural;
    public Sprite reasonPaidVisa;
    public Sprite[] zodiacElemts;

    [Header("Zodiac Configuration")]
    // Order: Capricorn(0), Aquarius(1), Pisces(2), Aries(3), Taurus(4), Gemini(5), 
    // Cancer(6), Leo(7), Virgo(8), Libra(9), Scorpio(10), Sagittarius(11)
    private readonly string[] westernZodiacOrder = new string[]
    {
        "Capricorn", "Aquarius", "Pisces", "Aries", "Taurus", "Gemini",
        "Cancer", "Leo", "Virgo", "Libra", "Scorpio", "Sagittarius"
    };

    // Elements: Earth=0, Air=1, Water=2, Fire=3
    private readonly Zodiac.Element[] elementMapping = new Zodiac.Element[]
    {
        Zodiac.Element.Earth,  // Capricorn
        Zodiac.Element.Air,    // Aquarius
        Zodiac.Element.Water,  // Pisces
        Zodiac.Element.Fire,   // Aries
        Zodiac.Element.Earth,  // Taurus
        Zodiac.Element.Air,    // Gemini
        Zodiac.Element.Water,  // Cancer
        Zodiac.Element.Fire,   // Leo
        Zodiac.Element.Earth,  // Virgo
        Zodiac.Element.Air,    // Libra
        Zodiac.Element.Water,  // Scorpio
        Zodiac.Element.Fire    // Sagittarius
    };

    private Location _location;
    private int baseVisaDuration = 2;
    private int modifiedDuration = 2;
    private string[] dayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void permitVisa(Location location)
    {
        _location = location;
        ShowVisa();
    }

    public void ShowVisa()
    {
        if (_location == null)
        {
            Debug.LogWarning("No location set for visa!");
            return;
        }

        // 1. Update country flag
        UpdateCountryFlag();

        // 2. Update zodiacs
        UpdateZodiacs();

        // 3. Calculate visa duration with modifiers
        CalculateVisaDuration();

        // 4. Display the week (6 days starting from current day)
        DisplayWeek();

        // 5. Color permitted/rejected days
        ColorDays();
    }

    private void UpdateCountryFlag()
    {
        if (CountryFlag != null && _location.Flag != null)
        {
            CountryFlag.sprite = _location.Flag;
        }
    }

    private void UpdateZodiacs()
    {
        Person currentPerson = GetCurrentPartyMember();
        if (currentPerson == null)
        {
            Debug.LogWarning("No current party member found!");
            return;
        }

        if (westernZodiac != null && currentPerson.Western != null)
        {
            westernZodiac.sprite = currentPerson.Western.img;
        }

        if (chineseZodiac != null && currentPerson.Chinese != null)
        {
            chineseZodiac.sprite = currentPerson.Chinese.img;
        }
    }

    private Person GetCurrentPartyMember()
    {
        if (WorldStateManager.Instance != null)
        {
            int activeIndex = WorldStateManager.Instance.getActiveCharacter();
            if (WorldStateManager.Instance.partyMembers != null &&
                activeIndex < WorldStateManager.Instance.partyMembers.Length)
            {
                return WorldStateManager.Instance.partyMembers[activeIndex];
            }
        }
        return null;
    }

    private void CalculateVisaDuration()
    {
        modifiedDuration = baseVisaDuration;

        Person currentPerson = GetCurrentPartyMember();
        if (currentPerson == null)
        {
            Debug.LogWarning("Cannot calculate visa modifiers - no party member!");
            return;
        }

        // Cultural theme - unlimited visa
        if (_location.theme == Theme.Cultural)
        {
            modifiedDuration = 999;
            Debug.Log("Cultural theme: Unlimited visa!");
            return;
        }

        // Paid visa extension for Bureaucratic or Farming themes
        if (_location.theme == Theme.Bureaucratic || _location.theme == Theme.Farming)
        {
            if (HasPaidVisaExtension())
            {
                modifiedDuration += 1;
                Debug.Log("Paid visa extension: +1 day");
            }
        }

        // *** MERCURY-BASED HOROSCOPE MODIFIER ***
        // Connected to HoroscopeManager: checks if Mercury is strong/weak against character's zodiac
        // Applies +1 or -1 day bonus/malus to ENTIRE visa duration based on day of arrival
        int horoscopeModifier = GetMercuryHoroscopeModifier(currentPerson);
        modifiedDuration += horoscopeModifier;

        // Birth zodiac alignment with city element
        if (HasBirthZodiacAlignment(currentPerson))
        {
            modifiedDuration += 1;
            Debug.Log("Birth zodiac aligned with city element: +1 day");
        }

        // Clamp between 1 and 4 days
        modifiedDuration = Mathf.Clamp(modifiedDuration, 1, 4);

        Debug.Log($"Final visa duration: {modifiedDuration} days");
    }

    private bool HasPaidVisaExtension()
    {
        // Implement based on your game's purchase system
        return false;
    }

    /// <summary>
    /// Gets visa modifier based on Mercury's position vs character's zodiac.
    /// Returns +1 if Mercury is in a sign the character is STRONG AGAINST
    /// Returns -1 if Mercury is in a sign the character is WEAK AGAINST
    /// Only Mercury matters for travel permissions - applied on day of arrival
    /// </summary>
    private int GetMercuryHoroscopeModifier(Person currentPerson)
    {
        if (HoroscopeManager.Instance == null)
            return 0;

        Zodiac.Zodiacs characterZodiac = GetCharacterZodiac(currentPerson);
        int modifier = HoroscopeManager.Instance.GetMercuryTravelModifier(characterZodiac);

        return modifier;
    }

    private Zodiac.Zodiacs GetCharacterZodiac(Person currentPerson)
    {
        // Try western zodiac first
        if (currentPerson.Western != null)
        {
            string zodiacName = currentPerson.Western.zodiacSign.ToString();
            if (Enum.TryParse<Zodiac.Zodiacs>(zodiacName, true, out Zodiac.Zodiacs zodiac))
                return zodiac;
        }

        // Fallback to Chinese zodiac
        if (currentPerson.Chinese != null)
        {
            /*
            string zodiacName = currentPerson.Chinese.zodiacSign.ToString();
            if (Enum.TryParse<Zodiac.Zodiacs>(zodiacName, true, out Zodiac.Zodiacs zodiac))
                return zodiac;
            */
        }

        return Zodiac.Zodiacs.Aries; // Default fallback
    }

    private bool IsMercuryFriendly(Zodiac.Zodiacs mercurySign)
    {
        return mercurySign == Zodiac.Zodiacs.Gemini ||
               mercurySign == Zodiac.Zodiacs.Virgo ||
               mercurySign == Zodiac.Zodiacs.Aquarius ||
               mercurySign == Zodiac.Zodiacs.Sagittarius;
    }

    private bool IsMercuryOpposed(Zodiac.Zodiacs mercurySign)
    {
        return mercurySign == Zodiac.Zodiacs.Sagittarius ||
               mercurySign == Zodiac.Zodiacs.Pisces ||
               mercurySign == Zodiac.Zodiacs.Leo ||
               mercurySign == Zodiac.Zodiacs.Scorpio;
    }

    private bool HasBirthZodiacAlignment(Person person)
    {
        if (person.Western == null || _location == null)
            return false;

        Zodiac.Element personElement = person.Western.element;
        Zodiac.Element locationElement = GetLocationElement(_location.theme);

        bool isAligned = personElement == locationElement;

        if (isAligned)
        {
            Debug.Log($"Zodiac alignment: {personElement} matches {locationElement}");
        }

        return isAligned;
    }

    private Zodiac.Element GetLocationElement(Theme theme)
    {
        switch (theme)
        {
            case Theme.Farming:
            case Theme.Recycling:
            case Theme.Industrial:
                return Zodiac.Element.Earth;

            case Theme.Travel:
            case Theme.Learning:
            case Theme.WeatherControl:
                return Zodiac.Element.Air;

            case Theme.Cooking:
            case Theme.Health:
            case Theme.Animals:
                return Zodiac.Element.Water;

            case Theme.Sport:
            case Theme.Music:
            case Theme.Holiday:
                return Zodiac.Element.Fire;

            default:
                return Zodiac.Element.None;
        }
    }

    private void DisplayWeek()
    {
        // We only show 6 days total - starting from current day
        int currentWeekDay = TimeManager.CurrentWeekDay; // 0-5 (Monday-Saturday)
        int totalDaysToShow = 6; // Only one week

        for (int i = 0; i < totalDaysToShow && i < days.Length; i++)
        {
            // Calculate the actual day index in the week (0-5)
            int dayIndex = (currentWeekDay + i) % 6;

            // Update moon phase for this day
            if (i < moonphases.Length)
            {
                UpdateMoonPhase(moonphases[i], dayIndex);
            }

            // Update day background based on visa permissions
            // i represents how many days from current day (0 = today, 1 = tomorrow, etc.)
            bool isPermitted = IsDayPermitted(i);
            if (i < days.Length)
            {
                days[i].color = isPermitted ? acceptedColor : rejectedColor;
            }

            // Update reason icons for modified days
            if (i < reasons.Length)
            {
                UpdateReasonIcon(reasons[i], i);
            }
        }
    }

    private void UpdateMoonPhase(Image moonPhaseImage, int dayIndex)
    {
        if (moonPhaseImage == null || allMoonPhases == null || allMoonPhases.Length == 0)
            return;

        // Day 0-5: Different moon phases (waxing)
        if (dayIndex < allMoonPhases.Length)
        {
            moonPhaseImage.sprite = allMoonPhases[dayIndex];
        }

        // No mirroring for moon phases - we always show the current day's phase
        // Ensure scale is positive (no mirroring)
        Vector3 scale = moonPhaseImage.transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        moonPhaseImage.transform.localScale = scale;
    }

    private bool IsDayPermitted(int dayOffset)
    {
        // Cultural theme: all days permitted
        if (_location.theme == Theme.Cultural)
            return true;

        // Check if this day is within the visa duration
        // dayOffset 0 = today, 1 = tomorrow, etc.
        return dayOffset < modifiedDuration;
    }

    private void UpdateReasonIcon(Image reasonImage, int dayIndex)
    {
        if (reasonImage == null)
            return;

        // Only show reason icons for days that are within the visa duration
        // and have special modifiers
        if (dayIndex >= modifiedDuration)
        {
            reasonImage.gameObject.SetActive(false);
            return;
        }

        // Check if this day has a special reason
        string reasonType = GetDayReason(dayIndex);

        if (!string.IsNullOrEmpty(reasonType))
        {
            reasonImage.gameObject.SetActive(true);

            switch (reasonType)
            {
                case "Mercury":
                    if (reasonZodiacs != null && reasonZodiacs.Length > 0)
                        reasonImage.sprite = reasonZodiacs[0];
                    break;
                case "Elemental":
                    if (reasonsElemental != null && reasonsElemental.Length > 0)
                        reasonImage.sprite = reasonsElemental[0];
                    break;
                case "Cultural":
                    if (reasonCultural != null)
                        reasonImage.sprite = reasonCultural;
                    break;
                case "PaidVisa":
                    if (reasonPaidVisa != null)
                        reasonImage.sprite = reasonPaidVisa;
                    break;
                default:
                    reasonImage.gameObject.SetActive(false);
                    break;
            }
        }
        else
        {
            reasonImage.gameObject.SetActive(false);
        }
    }

    private string GetDayReason(int dayIndex)
    {
        // Only show reason on first day - that's when visa duration was determined
        if (dayIndex == 0)
        {
            Person currentPerson = GetCurrentPartyMember();
            if (currentPerson == null)
                return "";

            // Check if Mercury had influence (bonus or malus applied to entire visa)
            if (HoroscopeManager.Instance != null)
            {
                Zodiac.Zodiacs characterZodiac = GetCharacterZodiac(currentPerson);
                int mercuryModifier = HoroscopeManager.Instance.GetMercuryTravelModifier(characterZodiac);

                if (mercuryModifier != 0)
                {
                    return "Mercury"; // Shows Mercury icon to indicate planetary influence on arrival
                }
            }

            // Check elemental alignment
            if (HasBirthZodiacAlignment(currentPerson))
            {
                return "Elemental";
            }

            // Check paid visa
            if (HasPaidVisaExtension())
            {
                return "PaidVisa";
            }
        }

        // Check cultural theme
        if (_location.theme == Theme.Cultural)
        {
            return "Cultural";
        }

        return "";
    }

    private void ColorDays()
    {
        // Days array already colored in DisplayWeek()
        // Update accepted/rejected icons
        for (int i = 0; i < days.Length; i++)
        {
            bool isPermitted = IsDayPermitted(i);

            if (i < acceptedIcons.Length && acceptedIcons[i] != null)
            {
                acceptedIcons[i].gameObject.SetActive(isPermitted);
            }

            if (i < rejectedIcons.Length && rejectedIcons[i] != null)
            {
                rejectedIcons[i].gameObject.SetActive(!isPermitted);
            }
        }
    }

    // Public method to refresh visa display
    public void RefreshVisa()
    {
        if (_location != null)
        {
            ShowVisa();
        }
    }
}