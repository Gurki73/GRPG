using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public enum NeedState
{
    Excellent,
    Good,
    Tired,
    Exhausted,
    Critical
}

public class TokenHealthBar : MonoBehaviour
{

    public Image BackgroundImage;

    [Header("Token Images")]
    [SerializeField] private List<Image> greenTokens = new List<Image>();
    [SerializeField] private List<Image> orangeTokens = new List<Image>();
    [SerializeField] private Image redToken;

    [Header("Settings")]
    [SerializeField] private int maxTokens = 8;
    [SerializeField] private int minTokens = 0;

    private Color greenColor = new Color(0.2f, 0.8f, 0.2f); // Bright Green
    private Color redColor = new Color(0.8f, 0.2f, 0.2f); // Bright Red
    private Color orangeColor = new Color(1f, 0.5f, 0f); // Bright Orange
    private Color greenYellowColor = new Color(0.8f, 0.8f, 0.2f); // Bright Green-Yellow


    private void Start()
    {
        // Initialize all tokens to disabled
        SetTokenCount(maxTokens);
    }

    /// <summary>
    /// Sets the number of active tokens based on the tiredness value (0-100)
    /// </summary>
    public void SetTiredness(int tirednessValue)
    {
        // Clamp value between 0 and 100
        tirednessValue = Mathf.Clamp(tirednessValue, 0, 100);

        // Calculate how many tokens should be active (0 to 8)
        int tokenCount = Mathf.RoundToInt((tirednessValue / 100f) * maxTokens);
        tokenCount = Mathf.Clamp(tokenCount, minTokens, maxTokens);

        SetTokenCount(tokenCount);
    }

    /// <summary>
    /// Directly sets the number of active tokens (0 to 8)
    /// </summary>
    public void SetTokenCount(int count)
    {
        count = Mathf.Clamp(count, minTokens, maxTokens);

        // First, disable all tokens
        DisableAllTokens();

        // Then enable the appropriate number of tokens
        for (int i = 0; i < count; i++)
        {
            if (i < greenTokens.Count)
            {
                greenTokens[i].enabled = true;
            }
            else if (i < greenTokens.Count + orangeTokens.Count)
            {
                int orangeIndex = i - greenTokens.Count;
                if (orangeIndex < orangeTokens.Count)
                {
                    orangeTokens[orangeIndex].enabled = true;
                }
            }
            else if (i < greenTokens.Count + orangeTokens.Count + 1 && redToken != null)
            {
                redToken.enabled = true;
            }
        }
    }

    private void DisableAllTokens()
    {
        // Disable all green tokens
        foreach (Image token in greenTokens)
        {
            if (token != null)
                token.enabled = false;
        }

        // Disable all orange tokens
        foreach (Image token in orangeTokens)
        {
            if (token != null)
                token.enabled = false;
        }

        // Disable red token
        if (redToken != null)
            redToken.enabled = false;
    }

    /// <summary>
    /// Convenience method to update based on your NeedState
    /// </summary>
    public void SetState(NeedState state)
    {
        switch (state)
        {
            case NeedState.Excellent:
                SetTokenCount(8);
                break;
            case NeedState.Good:
                SetTokenCount(6);
                break;
            case NeedState.Tired:
                SetTokenCount(4);
                break;
            case NeedState.Exhausted:
                SetTokenCount(2);
                break;
            case NeedState.Critical:
                SetTokenCount(1);
                break;
        }
    }
}
