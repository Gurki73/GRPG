using UnityEngine;
using System;

public class SleepManager : MonoBehaviour
{
    public static SleepManager Instance { get; private set; }

    [Header("Alarm Clock Settings")]
    [SerializeField] private int wellRestedThreshold = 80;
    [SerializeField] private int tiredThreshold = 50;
    [SerializeField] private float wellRestedWakeTime = 3f;
    [SerializeField] private float tiredWakeTime = 5f;
    [SerializeField] private float exhaustedWakeTime = 7f;

    [Header("Snooze Penalties")]
    [SerializeField] private int wellRestedSnoozePenalty = 1; // +1 hour
    [SerializeField] private int tiredSnoozePenalty = 2;     // +2 hours
    [SerializeField] private int exhaustedSnoozePenalty = 3; // +3 hours

    [Header("Visual Effects")]
    [SerializeField] private Material smartphoneScreenMaterial;
    [SerializeField] private string blurShaderProperty = "_BlurAmount";
    [SerializeField] private string doubleVisionProperty = "_DoubleVision";
    [SerializeField] private string tripleVisionProperty = "_TripleVision";

    [Header("Audio")]
    [SerializeField] private AudioClip alarmSound;
    [SerializeField] private float alarmVolume = 1f;
    private AudioSource alarmAudioSource;

    public event Action<int> OnAlarmDismissed; // New wake time
    public event Action<int> OnSnoozePressed; // Hours until next alarm
    public event Action<int> OnTirednessLevelChanged; // For visual feedback

    private int currentTiredness;
    private bool isAlarmActive = false;
    private float wakeUpTimer = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;

        alarmAudioSource = gameObject.AddComponent<AudioSource>();
        alarmAudioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        TimeManager.OnDayAdvanced += StartAlarmClock;
    }

    void OnDisable()
    {
        TimeManager.OnDayAdvanced -= StartAlarmClock;
    }

    void Update()
    {
        if (isAlarmActive)
        {
            // Player tries to wake up - check input
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Submit"))
            {
                TryWakeUp();
            }

            // Snooze button (press S key)
            if (Input.GetKeyDown(KeyCode.S))
            {
                PressSnooze();
            }
        }
    }

    // ===== ALARM CLOCK START =====
    private void StartAlarmClock()
    {
        Debug.Log("=== ⏰ ALARM CLOCK ===");

        currentTiredness = GetCurrentTiredness();
        float wakeTimeRequired = GetWakeTimeRequired(currentTiredness);
        int snoozePenalty = GetSnoozePenalty(currentTiredness);

        string tirednessLevel = GetTirednessLevel(currentTiredness);

        Debug.Log($"😴 Tiredness: {currentTiredness} ({tirednessLevel})");
        Debug.Log($"⏰ Wake time needed: {wakeTimeRequired}s");
        Debug.Log($"⏰ Snooze penalty: {snoozePenalty} hours");

        // Apply visual effects
        ApplyVisualEffects(currentTiredness);

        // Play alarm
        if (alarmSound != null)
        {
            alarmAudioSource.clip = alarmSound;
            alarmAudioSource.volume = alarmVolume;
            alarmAudioSource.loop = true;
            alarmAudioSource.Play();
        }

        isAlarmActive = true;
        wakeUpTimer = 0f;

        // Notify UI
        OnTirednessLevelChanged?.Invoke(currentTiredness);

        Debug.Log("⏰ ALARM RINGING! Press [SPACE] to wake up!");
        Debug.Log("Press [S] to snooze!");
        Debug.Log("========================================");
    }

    // ===== WAKE UP ATTEMPT =====
    private void TryWakeUp()
    {
        if (!isAlarmActive) return;

        float wakeTimeRequired = GetWakeTimeRequired(currentTiredness);

        // Check if enough time has passed since alarm started
        if (wakeUpTimer >= wakeTimeRequired)
        {
            // SUCCESS! Wake up!
            DismissAlarm();
            Debug.Log("✅ WOKE UP! Refreshed and ready!");
            OnAlarmDismissed?.Invoke(8); // Wake at 8am

            // Remove visual effects
            RemoveVisualEffects();

            // Stop alarm sound
            alarmAudioSource.Stop();

            isAlarmActive = false;
        }
        else
        {
            // TOO EARLY! Can't wake up yet
            float timeLeft = wakeTimeRequired - wakeUpTimer;
            Debug.Log($"⏰ Too early! Need {timeLeft:F1} more seconds to wake up!");
            // Play a "can't wake up" sound
        }
    }

    // ===== SNOOZE =====
    private void PressSnooze()
    {
        if (!isAlarmActive) return;

        int snoozePenalty = GetSnoozePenalty(currentTiredness);

        // Snooze only works if enough time has passed
        float wakeTimeRequired = GetWakeTimeRequired(currentTiredness);
        if (wakeUpTimer < wakeTimeRequired * 0.5f)
        {
            Debug.Log($"⏰ Too early to snooze! Need to wait {wakeTimeRequired * 0.5f - wakeUpTimer:F1}s");
            return;
        }

        Debug.Log($"⏰ SNOOZE! Alarm will ring again in {snoozePenalty} hours!");

        // Reset alarm timer (start over)
        wakeUpTimer = 0f;

        // Notify UI
        OnSnoozePressed?.Invoke(snoozePenalty);

        // Reduce alarm volume slightly
        alarmAudioSource.volume = alarmVolume * 0.7f;

        // Notify player of new alarm time
        int newWakeTime = 8 + snoozePenalty;
        Debug.Log($"⏰ New wake time: {newWakeTime}:00");
    }

    // ===== DISMISS ALARM =====
    private void DismissAlarm()
    {
        isAlarmActive = false;
        alarmAudioSource.Stop();
        RemoveVisualEffects();
    }

    // ===== VISUAL EFFECTS =====
    private void ApplyVisualEffects(int tiredness)
    {
        if (smartphoneScreenMaterial == null) return;

        float blurAmount = 0f;
        float doubleVision = 0f;
        float tripleVision = 0f;

        if (tiredness >= wellRestedThreshold)
        {
            // Well rested - normal vision
            blurAmount = 0f;
            doubleVision = 0f;
            tripleVision = 0f;
            Debug.Log("👁️ Vision: Normal");
        }
        else if (tiredness >= tiredThreshold)
        {
            // A bit tired - double vision
            blurAmount = 0.1f;
            doubleVision = 0.5f;
            tripleVision = 0f;
            Debug.Log("👁️ Vision: Double Vision");
        }
        else
        {
            // Exhausted - triple vision
            blurAmount = 0.2f;
            doubleVision = 0.5f;
            tripleVision = 0.8f;
            Debug.Log("👁️ Vision: Triple Vision");
        }

        // Apply to material
        smartphoneScreenMaterial.SetFloat(blurShaderProperty, blurAmount);
        smartphoneScreenMaterial.SetFloat(doubleVisionProperty, doubleVision);
        smartphoneScreenMaterial.SetFloat(tripleVisionProperty, tripleVision);
    }

    private void RemoveVisualEffects()
    {
        if (smartphoneScreenMaterial == null) return;

        smartphoneScreenMaterial.SetFloat(blurShaderProperty, 0f);
        smartphoneScreenMaterial.SetFloat(doubleVisionProperty, 0f);
        smartphoneScreenMaterial.SetFloat(tripleVisionProperty, 0f);
    }

    // ===== HELPERS =====
    private float GetWakeTimeRequired(int tiredness)
    {
        if (tiredness >= wellRestedThreshold)
            return wellRestedWakeTime;
        else if (tiredness >= tiredThreshold)
            return tiredWakeTime;
        else
            return exhaustedWakeTime;
    }

    private int GetSnoozePenalty(int tiredness)
    {
        if (tiredness >= wellRestedThreshold)
            return wellRestedSnoozePenalty;
        else if (tiredness >= tiredThreshold)
            return tiredSnoozePenalty;
        else
            return exhaustedSnoozePenalty;
    }

    private string GetTirednessLevel(int tiredness)
    {
        if (tiredness >= wellRestedThreshold) return "Well Rested";
        if (tiredness >= tiredThreshold) return "Tired";
        return "Exhausted";
    }

    private int GetCurrentTiredness()
    {
        if (currentPlayer != null)
        {
            // return currentPlayer.GetTiredness();
            return 3;
        }
        return 50; // Default
    }

    private Person currentPlayer;

    private Person GetCurrentPlayer()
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
}