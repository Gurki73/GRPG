using UnityEngine;
using UnityEngine.UI;

public class SafetyWarningUI : MonoBehaviour
{
    [Header("References")]
    public GameObject warningPanel;
    public Text warningText;
    public Button acknowledgeButton;
    public Button exitButton;

    private void Start()
    {
        if (acknowledgeButton != null)
        {
            acknowledgeButton.onClick.AddListener(OnAcknowledge);
        }

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnExit);
        }
    }

    private void OnAcknowledge()
    {
        // Find WeatherManager and acknowledge
        WeatherManager weatherManager = FindObjectOfType<WeatherManager>();
        if (weatherManager != null)
        {
            // Call the acknowledge method via reflection or public method
            weatherManager.SendMessage("AcknowledgeSafetyWarning", SendMessageOptions.DontRequireReceiver);
        }

        warningPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}