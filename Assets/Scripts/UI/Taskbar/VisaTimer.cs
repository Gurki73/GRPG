using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VisaTimer : MonoBehaviour
{
    public Image[] days;
    public Image[] days_expired;
    public Image[] days_cursor;
    public Sprite[] moonphases;
    public Image Countryflag;

    private int daysVisited = 0;
    private int visaDuration = 0;
    private int currentDay;
    private Coroutine blinkCoroutine; // Store reference to the coroutine

    public VisaTimer Instance;

    void OnEnable() // Fixed method signature
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void permitVisa(Location location, int duration) // Fixed method signature
    {
        // Stop any existing blinking
        StopBlinking();

        daysVisited = 0;
        visaDuration = duration;
        Countryflag.sprite = location.Flag;
        resetVisa();
        currentDay = TimeManager.GetCurrentDay();
        for (int i = 0; i < duration; i++)
        {
            days[i].enabled = true;
            int moonIndex = (currentDay + i) % 12;
            days[i].sprite = moonphases[moonIndex];
        }
        days_cursor[0].enabled = true;
    }

    public void updateVisaTimer()
    {
        daysVisited++;
        resetVisa();

        int moonIndex = (currentDay + daysVisited) % 12; // Fixed moonIndex calculation
        for (int i = 0; i < visaDuration - 1; i++)
        {
            days_expired[i].enabled = true;
            days[i].sprite = moonphases[moonIndex];
        }
        days_cursor[daysVisited].enabled = true;

        if (daysVisited == visaDuration)
        {
            // Stop any existing blink before starting new one
            StopBlinking();
            blinkCoroutine = StartCoroutine(blinkVisaExpired(days_cursor[daysVisited], true));
        }
    }

    private void resetVisa() // Fixed method signature
    {
        for (int i = 0; i < 4; i++)
        {
            days[i].enabled = false;
            days_expired[i].enabled = false;
            days_cursor[i].enabled = false;
        }
    }

    IEnumerator blinkVisaExpired(Image cursor, bool isExpired) // Fixed method signature
    {
        while (true)
        {
            cursor.enabled = !cursor.enabled;
            yield return new WaitForSeconds(0.5f);
        }
    }

    // New method to stop blinking
    private void StopBlinking()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
    }

    // Optional: Stop blinking when the object is disabled/destroyed
    void OnDisable()
    {
        StopBlinking();
    }
}
