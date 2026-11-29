using System.Collections;
using UnityEngine;

public class TimeMenue : MonoBehaviour
{
    private enum TimeMenuState { AlarmMode, CalendarMode }
    private TimeMenuState currentState;
    private bool Test = true;
    public GameObject go_ExitButton;
    public GameObject go_showMobileButton;
    public GameObject go_hideMobileButton;
    public GameObject go_mobileAlarm;
    public GameObject go_XButtom_bottom;
    public GameObject go_CircButton_bottom;
    public GameObject go_snoozeIcon_top;
    public GameObject go_snoozeIcon_bottom;
    public GameObject go_XButton_top;
    public GameObject go_CircButton_top;
    public GameObject go_wakeUpIcon_bottom;
    public GameObject go_wakeUpIcon_top;
    public GameObject go_mobileCalendar;
    public GameObject alarmClock; // Add a reference to the alarm clock GameObject

    private bool snoozeIsCirc;
    private bool snooze = false;
    private bool wakeUp = false;
    private bool stopAlarmAnimations = false;

    public GameObject Day;
    public GameObject Night;

    public GameObject go_Finger;
    public GameObject[] Years;
    public GameObject[] Month;
    public GameObject[] Days;

    public GameObject mecurry;
    public GameObject venus;
    public GameObject earth;
    public GameObject mars;
    public GameObject jupiter;
    public GameObject saturn;
    public GameObject uranus;
    public GameObject neptune;
    public GameObject pluto;
    public GameObject[] moons;

    public GameObject[] badLuck;
    public GameObject[] goodLuck;
    public GameObject[] luck;

    public GameObject hand;

    public string[] zodiacs = new string[12];

    void Start()
    {
        stopAlarmAnimations = true;

        zodiacs[0] = "Capricorn"; // earth 
        zodiacs[1] = "Aquarius";  // air   
        zodiacs[2] = "Pisces";    // water 
        zodiacs[3] = "Aries";     // fire       
        zodiacs[4] = "Taurus";    // earth  
        zodiacs[5] = "Genemi";    // air           
        zodiacs[6] = "Cancer";    // water 
        zodiacs[7] = "Leo";       // fire   
        zodiacs[8] = "Virgo";     // earth 
        zodiacs[9] = "Libra";     // air    
        zodiacs[10] = "Scorpio";  // water  
        zodiacs[11] = "Sagitarius";// fire  

        RingAlarm();
        showTime();

        // Start the animation coroutines
        StartCoroutine(MobileAlarmVibration());
        StartCoroutine(AlarmClockRotation());

        TimeManager.OnDayChanged += OnTimeChanged;
        TimeManager.OnMonthChanged += OnTimeChanged;
        TimeManager.OnYearChanged += OnTimeChanged;
    }

    private void OnTimeChanged()
    {
        // Only update if in calendar mode
        if (currentState == TimeMenuState.CalendarMode)
        {
            showTime();
        }
    }

    void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        TimeManager.OnDayChanged -= OnTimeChanged;
        TimeManager.OnMonthChanged -= OnTimeChanged;
        TimeManager.OnYearChanged -= OnTimeChanged;
    }

    private void Update()
    {
        if (Test)
        {
            switch (currentState)
            {
                case TimeMenuState.AlarmMode:
                    HandleAlarmModeInput();
                    break;
                case TimeMenuState.CalendarMode:
                    HandleCalendarModeInput();
                    break;
            }
        }
    }

    private void HandleAlarmModeInput()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            snooze = !snoozeIsCirc;
            wakeUp = snoozeIsCirc;
            stopAlarm(snooze);
        }
        if (Input.GetKeyDown(KeyCode.O))
        {
            snooze = snoozeIsCirc;
            wakeUp = !snoozeIsCirc;
            stopAlarm(snooze);
        }
    }

    private void HandleCalendarModeInput()
    {
        // Add input handling for calendar mode here
    }


    private void stopAlarm(bool snooze)
    {
        stopAlarmAnimations = true;

        Vector3 fingerPosition = new Vector3(-800f, -150f, 0f);
        Vector3 fingerTop = new Vector3(-600f, 205f, 0f);
        Vector3 fingerBottom = new Vector3(-600f, 105f, 0f);
        Vector3 target;

        if (snooze)
        {
            target = (go_CircButton_bottom.activeSelf && snoozeIsCirc) ? fingerBottom : fingerTop;
            StartCoroutine(StopAlarmCoroutine(fingerPosition, target, snooze));
        }
        else
        {
            target = (!go_CircButton_bottom.activeSelf && snoozeIsCirc) ? fingerBottom : fingerTop;
            StartCoroutine(StopAlarmCoroutine(fingerPosition, target, snooze));
        }
    }

    private IEnumerator StopAlarmCoroutine(Vector3 fingerPosition, Vector3 target, bool snooze)
    {
        yield return StartCoroutine(MoveFinger(fingerPosition, target));

        if (snooze)
        {
            go_wakeUpIcon_bottom.SetActive(false);
            go_wakeUpIcon_top.SetActive(false);
            go_CircButton_bottom.SetActive(go_CircButton_bottom.activeSelf && snoozeIsCirc);
            go_CircButton_top.SetActive(go_CircButton_top.activeSelf && snoozeIsCirc);
            go_XButtom_bottom.SetActive(go_XButtom_bottom.activeSelf && !snoozeIsCirc);
            go_XButton_top.SetActive(go_XButton_top.activeSelf && !snoozeIsCirc);

            // Additional actions
            // animate overslept
            // randomize planets
            // play audio snore
        }
        else
        {
            // Stop planets 
            go_mobileAlarm.SetActive(false);
            go_mobileCalendar.SetActive(true);
            go_ExitButton.SetActive(true);
            go_hideMobileButton.SetActive(true);

            currentState = TimeMenuState.CalendarMode;

            showTime();

            // Additional actions
            // calc horoscope
        }
    }


    public void RingAlarm()
    {
        currentState = TimeMenuState.AlarmMode;

        go_ExitButton.SetActive(false);
        go_hideMobileButton.SetActive(false);
        go_showMobileButton.SetActive(false);
        go_mobileAlarm.SetActive(true);
        go_mobileCalendar.SetActive(false);

        bool circAtBottom = UnityEngine.Random.Range(0f, 1f) > 0.3f;
        bool snoozeAtBottom = UnityEngine.Random.Range(0f, 1f) > 0.7f;

        go_CircButton_bottom.SetActive(circAtBottom);
        go_CircButton_top.SetActive(!circAtBottom);
        go_XButtom_bottom.SetActive(!circAtBottom);
        go_XButton_top.SetActive(circAtBottom);

        go_wakeUpIcon_bottom.SetActive(!snoozeAtBottom);
        go_wakeUpIcon_top.SetActive(snoozeAtBottom);
        go_snoozeIcon_top.SetActive(!snoozeAtBottom);
        go_snoozeIcon_bottom.SetActive(snoozeAtBottom);

        snoozeIsCirc = circAtBottom == snoozeAtBottom;
    }

    public void showTime()
    {
        clearAllCursors();
        clearLuck();
        clearMoons();
        ShowCurrentDateCursors();
    }

    private void ShowCurrentDateCursors()
    {
        // Get current date values from TimeManager
        int currentDay = TimeManager.CurrentDay;        // 1-12
        int currentMonth = TimeManager.CurrentMonth;    // 1-8
        int currentYear = TimeManager.CurrentYear;      // 1-12 (zodiac cycle)

        // Activate only the current day cursor
        if (currentDay >= 1 && currentDay <= Days.Length)
        {
            Days[currentDay - 1].SetActive(true);
        }

        // Activate only the current month cursor
        if (currentMonth >= 1 && currentMonth <= Month.Length)
        {
            Month[currentMonth - 1].SetActive(true);
        }

        // Activate only the current year cursor
        if (currentYear >= 1 && currentYear <= Years.Length)
        {
            Years[currentYear - 1].SetActive(true);
        }
    }

    private void clearMoons()
    {
        foreach (GameObject moon in moons) { moon.SetActive(false); }
    }

    private void clearLuck()
    {
        foreach (GameObject bad in badLuck) { bad.SetActive(false); }
        foreach (GameObject good in goodLuck) { good.SetActive(false); }
    }

    private void clearAllCursors()
    {
        Night.SetActive(false);
        Day.SetActive(false);

        foreach (GameObject gO in Years)
        {
            gO.SetActive(false);
        }
        foreach (GameObject gO in Month)
        {
            gO.SetActive(false);
        }
        foreach (GameObject gO in Days)
        {
            gO.SetActive(false);
        }
    }

    private IEnumerator MobileAlarmVibration()
    {
        Vector3 originalPosition = go_mobileAlarm.transform.localPosition;
        Vector3 leftPosition = originalPosition + new Vector3(-5.1f, 0, 0);
        Vector3 rightPosition = originalPosition + new Vector3(5.1f, 0, 0);

        while (!stopAlarmAnimations)
        {
            yield return StartCoroutine(MoveObject(go_mobileAlarm, originalPosition, rightPosition, 0.1f));
            yield return StartCoroutine(MoveObject(go_mobileAlarm, rightPosition, leftPosition, 0.1f));
            yield return StartCoroutine(MoveObject(go_mobileAlarm, leftPosition, originalPosition, 0.1f));
            yield return new WaitForSeconds(2.5f);
        }
    }

    private IEnumerator AlarmClockRotation()
    {
        Quaternion originalRotation = alarmClock.transform.rotation;
        Quaternion leftRotation = originalRotation * Quaternion.Euler(0, 0, 15);
        Quaternion rightRotation = originalRotation * Quaternion.Euler(0, 0, -15);

        while (!stopAlarmAnimations)
        {
            yield return StartCoroutine(RotateObject(alarmClock, originalRotation, leftRotation, 0.3f));
            yield return StartCoroutine(RotateObject(alarmClock, leftRotation, rightRotation, 0.3f));
            yield return StartCoroutine(RotateObject(alarmClock, rightRotation, originalRotation, 0.3f));
            yield return new WaitForSeconds(2.5f);
        }
    }

    private IEnumerator MoveObject(GameObject obj, Vector3 startPos, Vector3 endPos, float duration)
    {
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            obj.transform.localPosition = Vector3.Lerp(startPos, endPos, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        obj.transform.localPosition = endPos;
    }

    private IEnumerator RotateObject(GameObject obj, Quaternion startRot, Quaternion endRot, float duration)
    {
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            obj.transform.rotation = Quaternion.Lerp(startRot, endRot, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        obj.transform.rotation = endRot;
    }

    private IEnumerator MoveFinger(Vector3 start, Vector3 target)
    {
        float duration = 0.5f; // Adjust the duration as needed
        float elapsedTime = 0f;

        // Move to target
        while (elapsedTime < duration)
        {
            go_Finger.transform.localPosition = Vector3.Lerp(start, target, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        go_Finger.transform.localPosition = target;

        // Wait for a moment at the target
        yield return new WaitForSeconds(0.2f);

        // Move back to the original position
        elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            go_Finger.transform.localPosition = Vector3.Lerp(target, start, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        go_Finger.transform.localPosition = start;

        yield return null;
    }


}
