using UnityEngine;
using UnityEngine.UI;

public class TimerAndDayTimeDisplay : MonoBehaviour
{
    private float displayedGameTime;
    private float dayTimeProgress;

    public GameObject TimerText;
    public GameObject dayTime_Night;
    public GameObject dayTime_Sunrise;
    public GameObject dayTime_Morning;
    public GameObject dayTime_Noon;
    public GameObject dayTime_Afternoon;
    public GameObject dayTime_Sunset;
    public GameObject dayTime_Evening;

    private DayTime currentDayTime;
    private RectTransform taskbarRect;
    private Text DisplayTimeText;
    private const float dayTimeThresholds = 30.0f;

    private static TimerAndDayTimeDisplay instance;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        taskbarRect = transform.GetComponent<RectTransform>();
        SetTaskbarHeight();
        DisplayTimeText = TimerText.GetComponent<Text>();
        currentDayTime = TimeManager.GetDayTime();
        displayedGameTime = 0.0f;
        dayTimeProgress = 0.0f;
        updateTimer();
        UpdateDayTimeDisplay();
    }
    void Update()
    {
        if (GameManager.Instance.GetModus() != Modus.gameplay) return;

        displayedGameTime += Time.deltaTime;
        dayTimeProgress += Time.deltaTime;

        if (dayTimeProgress > dayTimeThresholds)
        {
            dayTimeProgress = 0.0f;
            TimeManager.ProgressDayTime();
            currentDayTime = TimeManager.GetDayTime();
            UpdateDayTimeDisplay();
        }

        updateTimer();

    }
    private void OnEnable()
    {
        SetTaskbarActiveRecursive(transform, true);
    }

    private void SetTaskbarActiveRecursive(Transform parent, bool isActive)
    {
        foreach (Transform child in parent)
        {
            if (child.CompareTag("Taskbar"))
            {
                child.gameObject.SetActive(isActive);
            }

            SetTaskbarActiveRecursive(child, isActive);
        }
    }
    private void updateTimer()
    {
        int minutes = Mathf.FloorToInt(displayedGameTime / 60f);
        int seconds = Mathf.FloorToInt(displayedGameTime % 60f);
        int milliseconds = Mathf.FloorToInt((displayedGameTime * 1000f) % 1000f);

        string timerText = string.Format("{0:00}:{1:00}.{2:0}", minutes, seconds, milliseconds / 100);
        DisplayTimeText.text = timerText;
    }
    private void SetTaskbarHeight()
    {
        float taskbarHeightInPixels = CONST.GetTaskbarHeight();
        taskbarRect.sizeDelta = new Vector2(SpriteManager.GetScreenSize().x, taskbarHeightInPixels);
        taskbarRect.anchoredPosition = new Vector2(0f, taskbarHeightInPixels / 2);
    }
    void UpdateDayTimeDisplay()
    {
        dayTime_Afternoon.SetActive(currentDayTime == DayTime.Afternoon);
        dayTime_Evening.SetActive(currentDayTime == DayTime.Evening);
        dayTime_Morning.SetActive(currentDayTime == DayTime.Morning);
        dayTime_Night.SetActive(currentDayTime == DayTime.Night);
        dayTime_Noon.SetActive(currentDayTime == DayTime.Noon);
        dayTime_Sunrise.SetActive(currentDayTime == DayTime.Sunrise);
        dayTime_Sunset.SetActive(currentDayTime == DayTime.Sunset);
    }
}
