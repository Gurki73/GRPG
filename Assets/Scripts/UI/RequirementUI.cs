// RequirementUI.cs
using UnityEngine;
using UnityEngine.UI;

public class RequirementUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;

    [SerializeField] private Image checkmarkIcon;
    [SerializeField] private Color metColor = Color.green;
    [SerializeField] private Color unmetColor = Color.red;
    [SerializeField] private Color optionalColor = Color.gray;

    public void Setup(string text, bool isMet, bool isOptional, Color? customColor = null)
    {
        // requirementText.text = text;

        if (isOptional)
        {
            checkmarkIcon.color = optionalColor;
            // requirementText.color = optionalColor;
        }
        else
        {
            checkmarkIcon.color = customColor ?? (isMet ? metColor : unmetColor);
            // requirementText.color = customColor ?? (isMet ? metColor : unmetColor);
        }
    }
}

// ActionButtonUI.cs
public class ActionButtonUI : MonoBehaviour
{
    [SerializeField] private Button actionButton;

    [SerializeField] private Image actionIcon;
    [SerializeField] private GameObject unavailableOverlay;

    public event System.Action<PreviewAction> OnActionClicked;

    private PreviewAction currentAction;

    public void Setup(PreviewAction action, bool isAvailable)
    {
        currentAction = action;

        // actionNameText.text = action.actionName;
        actionIcon.sprite = action.actionIcon;

        if (action.timeRequired > 0)
        {
            // actionTimeText.text = $"{action.timeRequired:F1}h";
        }
        else
        {
            // actionTimeText.text = "⚡";
        }

        actionButton.interactable = isAvailable;
        unavailableOverlay.SetActive(!isAvailable);

        if (!isAvailable && !string.IsNullOrEmpty(action.actionDescription))
        {
            // unavailableReasonText.text = action.actionDescription;
        }

        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        OnActionClicked?.Invoke(currentAction);
    }
}

// TagUI.cs
public class TagUI : MonoBehaviour
{

    [SerializeField] private Image tagBackground;

    public void Setup(string text, Color color)
    {
        // tagText.text = text;
        tagBackground.color = color;
    }
}