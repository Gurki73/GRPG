using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class BodyPartUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image partIcon;
    [SerializeField] private TextMeshProUGUI partNameText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Transform tokenContainer;
    [SerializeField] private GameObject tokenPrefab;
    [SerializeField] private Image statusGlow;

    [Header("Token Colors")]
    [SerializeField] private Color healthyColor = Color.green;
    [SerializeField] private Color dangerColor = new Color(1f, 0.5f, 0f);
    [SerializeField] private Color criticalColor = Color.red;
    [SerializeField] private Color destroyedColor = Color.black;

    private BodyPart bodyPart;
    private List<Image> tokens = new List<Image>();
    private System.Action<BodyPart.PartType> onPartClicked;

    public BodyPart.PartType PartType => bodyPart != null ? bodyPart.type : BodyPart.PartType.Head;

    public void Setup(BodyPart part)
    {
        bodyPart = part;

        // Subscribe to events
        bodyPart.OnPartDamaged += OnPartDamaged;
        bodyPart.OnPartDestroyed += OnPartDestroyed;
        bodyPart.OnPartHealed += OnPartHealed;

        // Update UI
        UpdateName();
        UpdateTokens(part.currentHealth, part.maxHealth);
        UpdateStatus();

        // Add click listener
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(() => OnPartClicked());
        }
    }

    private void UpdateName()
    {
        if (partNameText != null && bodyPart != null)
        {
            partNameText.text = bodyPart.partName;
        }
    }

    public void UpdateTokens(int currentHealth, int maxHealth)
    {
        // Clear existing tokens
        foreach (var token in tokens)
        {
            Destroy(token.gameObject);
        }
        tokens.Clear();

        // Create new tokens
        for (int i = 0; i < maxHealth; i++)
        {
            GameObject tokenObj = Instantiate(tokenPrefab, tokenContainer);
            Image tokenImage = tokenObj.GetComponent<Image>();

            // Determine token color
            Color tokenColor;
            if (i >= currentHealth)
            {
                // Empty slot (destroyed)
                tokenColor = destroyedColor;
            }
            else if (i < currentHealth - 2)
            {
                // Green for healthy
                tokenColor = healthyColor;
            }
            else if (i < currentHealth - 1)
            {
                // Orange for danger
                tokenColor = dangerColor;
            }
            else
            {
                // Red for critical
                tokenColor = criticalColor;
            }

            tokenImage.color = tokenColor;
            tokens.Add(tokenImage);
        }

        // Update health text
        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
        }
    }

    private void UpdateStatus()
    {
        if (statusGlow == null || bodyPart == null) return;

        if (bodyPart.isDestroyed)
        {
            statusGlow.color = destroyedColor;
            statusGlow.gameObject.SetActive(true);
        }
        else if (bodyPart.IsCritical())
        {
            statusGlow.color = criticalColor;
            statusGlow.gameObject.SetActive(true);
        }
        else if (bodyPart.IsInDanger())
        {
            statusGlow.color = dangerColor;
            statusGlow.gameObject.SetActive(true);
        }
        else
        {
            statusGlow.gameObject.SetActive(false);
        }
    }

    private void OnPartDamaged(BodyPart part)
    {
        UpdateTokens(part.currentHealth, part.maxHealth);
        UpdateStatus();
    }

    private void OnPartDestroyed(BodyPart part)
    {
        UpdateTokens(0, part.maxHealth);
        UpdateStatus();
    }

    private void OnPartHealed(BodyPart part)
    {
        UpdateTokens(part.currentHealth, part.maxHealth);
        UpdateStatus();
    }

    private void OnPartClicked()
    {
        if (bodyPart != null)
        {
            // ToDo research attention bhind the reason to include this function
        }
    }
}