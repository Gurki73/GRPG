using UnityEngine;

public class DayNightSFX : MonoBehaviour
{
    [Header("Once-Per-Day SFX")]
    public AudioClip roosterClip;   // Plays once at sunrise
    public AudioClip bellClip;      // Plays once at noon
    public AudioClip foghorn;     // warns once short before sunset and monster will come

    [Header("Random SFX by DayTime")]
    public AudioClip[] morningClips;    // e.g., robins, sparrows
    public AudioClip[] afternoonClips;  // optional birds, wind
    public AudioClip[] eveningClips;    // crickets, night insects
    public AudioClip[] nightClips;      // owls, wolves

    [Header("Random SFX Settings")]
    [Range(0f, 1f)]
    public float chancePerHour = 0.2f; // probability of playing a random clip per hour

    // Track once-per-day SFX
    private bool roosterPlayedToday = false;
    private bool bellPlayedToday = false;
    private bool foghornPlayedToday = false;

    private void OnEnable()
    {
        TimeManager.OnDayTimeChanged += HandleDayTimeChanged;
    }

    private void OnDisable()
    {
        TimeManager.OnDayTimeChanged -= HandleDayTimeChanged;
    }

    private void HandleDayTimeChanged(DayTime currentTime)
    {
        if (currentTime == DayTime.Sunrise)
        {
            roosterPlayedToday = false;
            bellPlayedToday = false;
            foghornPlayedToday = false;
        }

        AudioManager audioManager = AudioManager.Instance;
        if (audioManager == null)
        {
            return;
        }

        switch (currentTime)
        {
            case DayTime.Sunrise:
                if (!roosterPlayedToday && roosterClip != null)
                {
                    audioManager.PlayAmbientSFX(roosterClip);
                    roosterPlayedToday = true;
                }
                break;
            case DayTime.Noon:
                if (!bellPlayedToday && bellClip != null)
                {
                    audioManager.PlayAmbientSFX(bellClip);
                    bellPlayedToday = true;
                }
                break;
            case DayTime.Evening:
                if (!foghornPlayedToday && foghorn != null)
                {
                    audioManager.PlayAmbientSFX(foghorn);
                    foghornPlayedToday = true;
                }
                break;
        }
    }

    private void TryPlayRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        if (Random.value <= chancePerHour)
        {
            AudioClip clip = clips[Random.Range(0, clips.Length)];
            AudioManager.Instance.PlaySFX(clip);
        }
    }
}

