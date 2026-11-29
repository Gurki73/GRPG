using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class BuildingPreviewSystem : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject previewPanel;
    [SerializeField] private Image buildingImage;
    [SerializeField] private TextMeshProUGUI buildingNameText;
    [SerializeField] private TextMeshProUGUI buildingDescriptionText;
    [SerializeField] private Transform rankStarsContainer;
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private TextMeshProUGUI tierBadgeText;
    [SerializeField] private Transform requirementsContainer;
    [SerializeField] private GameObject requirementPrefab;
    [SerializeField] private Transform actionsContainer;
    [SerializeField] private GameObject actionButtonPrefab;
    [SerializeField] private TextMeshProUGUI timeStatusText;
    [SerializeField] private Image timeStatusIcon;
    [SerializeField] private Transform tagsContainer;
    [SerializeField] private GameObject tagPrefab;

    [Header("Colors")]
    [SerializeField] private Color openColor = Color.green;
    [SerializeField] private Color closedColor = Color.red;
    [SerializeField] private Color closingSoonColor = Color.yellow;
    [SerializeField] private Color requirementMetColor = Color.green;
    [SerializeField] private Color requirementUnmetColor = Color.red;
    [SerializeField] private Color optionalRequirementColor = Color.gray;

    [Header("Animation")]
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float slideDuration = 0.4f;
    [SerializeField] private AnimationCurve slideCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    // Private fields
    private BuildingData currentBuilding;
    private BuildingInstance currentInstance;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Coroutine previewCoroutine;
    private Dictionary<BuildingType, List<PreviewAction>> actionCache = new Dictionary<BuildingType, List<PreviewAction>>();

    // Events
    public System.Action<BuildingData> OnBuildingSelected;
    public System.Action<PreviewAction> OnActionExecuted;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        rectTransform = GetComponent<RectTransform>();

        if (previewPanel != null)
            previewPanel.SetActive(false);

        // Build action cache from existing building types
        BuildActionCache();
    }

    private void BuildActionCache()
    {
        // Pre-build action lists based on BuildingType
        // This saves runtime processing
        actionCache.Clear();

        foreach (BuildingType type in System.Enum.GetValues(typeof(BuildingType)))
        {
            actionCache[type] = GetDefaultActionsForType(type);
        }
    }

    #region Public Methods

    public void ShowPreview(BuildingData building, BuildingInstance instance = null)
    {
        if (building == null) return;

        currentBuilding = building;
        currentInstance = instance;

        if (previewCoroutine != null)
            StopCoroutine(previewCoroutine);

        previewCoroutine = StartCoroutine(ShowPreviewCoroutine(building));
    }

    public void HidePreview()
    {
        if (previewCoroutine != null)
            StopCoroutine(previewCoroutine);

        previewCoroutine = StartCoroutine(HidePreviewCoroutine());
    }

    public bool IsBuildingAccessible(BuildingData building)
    {
        if (building == null) return false;

        // Check all requirements
        foreach (var req in building.previewRequirements)
        {
            if (!CheckRequirement(req))
                return false;
        }

        // Check time schedule
        if (building.previewSchedule != PreviewSchedule.Always)
        {
            if (!IsBuildingOpen(building))
                return false;
        }

        return true;
    }

    public List<PreviewAction> GetAvailableActions(BuildingData building)
    {
        List<PreviewAction> available = new List<PreviewAction>();

        // Get actions from building or default
        List<PreviewAction> actions = building.previewActions.Count > 0 ?
            building.previewActions : GetDefaultActionsForType(building.buildingType);

        foreach (var action in actions)
        {
            if (IsActionAvailable(action))
                available.Add(action);
        }

        return available;
    }

    #endregion

    #region Preview Coroutines

    private IEnumerator ShowPreviewCoroutine(BuildingData building)
    {
        previewPanel.SetActive(true);

        // Reset state
        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = new Vector2(0, 100);

        // Update all UI elements
        UpdateBuildingInfo(building);
        UpdateRequirements(building);
        UpdateActions(building);
        UpdateTimeStatus(building);
        UpdateTags(building);

        // Animate in
        float elapsed = 0f;
        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = slideCurve.Evaluate(elapsed / slideDuration);

            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(100f, 0f, t));

            yield return null;
        }

        canvasGroup.alpha = 1f;
        rectTransform.anchoredPosition = Vector2.zero;
        previewCoroutine = null;

        OnBuildingSelected?.Invoke(building);
    }

    private IEnumerator HidePreviewCoroutine()
    {
        float elapsed = 0f;
        float duration = 0.3f;
        Vector2 startPos = rectTransform.anchoredPosition;
        float startAlpha = canvasGroup.alpha;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
            rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(startPos.y, -100f, t));

            yield return null;
        }

        previewPanel.SetActive(false);
        previewCoroutine = null;
    }

    #endregion

    #region UI Updates

    private void UpdateBuildingInfo(BuildingData building)
    {
        // Name
        if (buildingNameText != null)
            buildingNameText.text = building.buildingName;

        // Description
        if (buildingDescriptionText != null)
            buildingDescriptionText.text = building.description;

        // Image
        if (buildingImage != null)
            buildingImage.sprite = building.sprite;

        // Rank stars (based on rarity or tier)
        UpdateRankStars(building);

        // Tier badge
        UpdateTierBadge(building);
    }

    private void UpdateRankStars(BuildingData building)
    {
        if (rankStarsContainer == null || starPrefab == null) return;

        // Clear existing stars
        foreach (Transform child in rankStarsContainer)
            Destroy(child.gameObject);

        int starCount = 0;

        // Determine star count based on rarity or tier
        switch (building.uniqueness)
        {
            case RarityTier.Filler: starCount = 0; break;
            case RarityTier.Common: starCount = 1; break;
            case RarityTier.Rare: starCount = 2; break;
            case RarityTier.UniqueType: starCount = 3; break;
            case RarityTier.UniqueGlobal: starCount = 3; break;
        }

        // Override with tier for specific building types
        if (building.buildingType == BuildingType.Restaurant)
        {
            starCount = (int)building.restaurantTier + 1;
        }
        else if (building.buildingType == BuildingType.Accommodation)
        {
            // Accommodation tiers map to stars differently
            switch (building.accommodationTier)
            {
                case AccommodationTier.Free: starCount = 0; break;
                case AccommodationTier.Cheap: starCount = 1; break;
                case AccommodationTier.Expensive: starCount = 2; break;
                case AccommodationTier.Luxury: starCount = 3; break;
            }
        }

        // Create stars
        for (int i = 0; i < 3; i++)
        {
            GameObject star = Instantiate(starPrefab, rankStarsContainer);
            Image starImage = star.GetComponent<Image>();
            if (starImage != null)
            {
                if (i < starCount)
                    starImage.color = Color.yellow;
                else
                    starImage.color = Color.gray;
            }
        }
    }

    private void UpdateTierBadge(BuildingData building)
    {
        if (tierBadgeText == null) return;

        string tierText = "";
        Color tierColor = Color.white;

        switch (building.buildingType)
        {
            case BuildingType.Accommodation:
                tierText = building.accommodationTier.ToString();
                switch (building.accommodationTier)
                {
                    case AccommodationTier.Free: tierColor = Color.gray; break;
                    case AccommodationTier.Cheap: tierColor = Color.blue; break;
                    case AccommodationTier.Expensive: tierColor = Color.yellow; break;
                    case AccommodationTier.Luxury: tierColor = Color.magenta; break;
                }
                break;

            case BuildingType.Restaurant:
                tierText = building.restaurantTier.ToString();
                switch (building.restaurantTier)
                {
                    case RestaurantTier.OneStar: tierColor = Color.gray; break;
                    case RestaurantTier.TwoStar: tierColor = Color.yellow; break;
                    case RestaurantTier.ThreeStar: tierColor = Color.magenta; break;
                }
                break;

            default:
                tierText = "";
                break;
        }

        tierBadgeText.text = tierText;
        tierBadgeText.color = tierColor;
        tierBadgeText.gameObject.SetActive(!string.IsNullOrEmpty(tierText));
    }

    private void UpdateRequirements(BuildingData building)
    {
        if (requirementsContainer == null || requirementPrefab == null) return;

        // Clear existing requirements
        foreach (Transform child in requirementsContainer)
            Destroy(child.gameObject);

        if (building.previewRequirements == null || building.previewRequirements.Count == 0)
        {
            // Show "No requirements" message
            GameObject req = Instantiate(requirementPrefab, requirementsContainer);
            var reqUI = req.GetComponent<RequirementUI>();
            if (reqUI != null)
                reqUI.Setup("No special requirements", true, false);
            return;
        }

        foreach (var requirement in building.previewRequirements)
        {
            bool isMet = CheckRequirement(requirement);

            GameObject req = Instantiate(requirementPrefab, requirementsContainer);
            var reqUI = req.GetComponent<RequirementUI>();
            if (reqUI != null)
            {
                reqUI.Setup(
                    requirement.description,
                    isMet,
                    requirement.isOptional,
                    isMet ? requirementMetColor : requirementUnmetColor
                );
            }
        }
    }

    private void UpdateActions(BuildingData building)
    {
        if (actionsContainer == null || actionButtonPrefab == null) return;

        // Clear existing actions
        foreach (Transform child in actionsContainer)
            Destroy(child.gameObject);

        List<PreviewAction> availableActions = GetAvailableActions(building);

        if (availableActions == null || availableActions.Count == 0)
        {
            // Show "No actions available" message
            return;
        }

        foreach (var action in availableActions)
        {
            GameObject button = Instantiate(actionButtonPrefab, actionsContainer);
            var actionUI = button.GetComponent<ActionButtonUI>();
            if (actionUI != null)
            {
                bool isAvailable = IsActionAvailable(action);
                actionUI.Setup(action, isAvailable);
                actionUI.OnActionClicked += OnActionClicked;
            }
        }
    }

    private void UpdateTimeStatus(BuildingData building)
    {
        if (timeStatusText == null || timeStatusIcon == null) return;

        if (building.previewSchedule == PreviewSchedule.Always)
        {
            timeStatusText.text = "Always Open";
            timeStatusText.color = openColor;
            timeStatusIcon.color = openColor;
            return;
        }

        bool isOpen = IsBuildingOpen(building);
        string status = GetTimeStatusText(building);

        timeStatusText.text = status;
        timeStatusText.color = isOpen ? openColor : closedColor;
        timeStatusIcon.color = isOpen ? openColor : closedColor;
    }

    private void UpdateTags(BuildingData building)
    {
        if (tagsContainer == null || tagPrefab == null) return;

        // Clear existing tags
        foreach (Transform child in tagsContainer)
            Destroy(child.gameObject);

        // Add environment tags
        foreach (var envTag in building.environmentTags)
        {
            GameObject tag = Instantiate(tagPrefab, tagsContainer);
            var tagUI = tag.GetComponent<TagUI>();
            if (tagUI != null)
                tagUI.Setup(envTag.ToString(), GetEnvironmentTagColor(envTag));
        }

        // Add theme tags
        foreach (var theme in building.themes)
        {
            GameObject tag = Instantiate(tagPrefab, tagsContainer);
            var tagUI = tag.GetComponent<TagUI>();
            if (tagUI != null)
                tagUI.Setup(theme.ToString(), GetThemeColor(theme));
        }
    }

    #endregion

    #region Requirement Checks

    private bool CheckRequirement(PreviewRequirement requirement)
    {
        switch (requirement.type)
        {
            case PreviewRequirement.RequirementType.Item:
                return CheckItemRequirement(requirement);

            case PreviewRequirement.RequirementType.Charm:
                return CheckCharmRequirement(requirement);

            case PreviewRequirement.RequirementType.Clothing:
                return CheckClothingRequirement(requirement);

            case PreviewRequirement.RequirementType.BodyPart:
                return CheckBodyPartRequirement(requirement);

            case PreviewRequirement.RequirementType.Visa:
                return CheckVisaRequirement(requirement);

            case PreviewRequirement.RequirementType.TimeOfDay:
                return CheckTimeRequirement(requirement);

            case PreviewRequirement.RequirementType.DayIndexWeek:
                return CheckDayRequirement(requirement);

            case PreviewRequirement.RequirementType.Season:
                return CheckSeasonRequirement(requirement);

            case PreviewRequirement.RequirementType.Weather:
                return CheckWeatherRequirement(requirement);

            default:
                return true;
        }
    }

    private bool CheckItemRequirement(PreviewRequirement req)
    {
        if (req.requiredItem == null) return true;
        return InGameItemManager.HasItem(req.requiredItem);
    }


    private bool CheckCharmRequirement(PreviewRequirement req)
    {
        int charIndex = WorldStateManager.Instance.getActiveCharacter();
        int charm = CharacterManager.Instance.getCharm(charIndex);
        return charm >= req.minimumCharm && charm <= req.maximumCharm;
    }

    private bool CheckClothingRequirement(PreviewRequirement req)
    {
        if (WorldStateManager.Instance == null)
            return true;

        int charIndex = WorldStateManager.Instance.getActiveCharacter();
        Person character = null;

        if (StateManager.Instance != null)
        {
            GameObject characterGO = StateManager.Instance.GetCurrentPlayer();
            if (characterGO != null)
            {
                var appearance = characterGO.GetComponent<Person_Apearance>();
                if (appearance != null)
                    character = appearance.getPerson();
            }
        }

        if (character == null && WorldStateManager.Instance.partyMembers != null)
        {
            Person[] party = WorldStateManager.Instance.partyMembers;
            if (charIndex >= 0 && charIndex < party.Length)
                character = party[charIndex];
        }

        if (character == null)
            return true;

        if (req.requiresAnyCloth)
            return character.IsWearingAnyCloth();

        if (req.requiresFullOutfit)
            return character.IsWearingFullOutfit();

        if (req.requiresClothingCategory)
            return character.IsWearingCategory(req.requiredClothingCategory);

        if (req.requiredItem is ClothItem clothItem)
            return character.HasEquippedClothCategory(clothItem.clothingType);

        return true;
    }

    private bool CheckBodyPartRequirement(PreviewRequirement req)
    {
        // Use TaskbarController instead of TaskbarManager
        if (TaskbarController.Instance == null) return true;

        var injurySystem = TaskbarController.Instance.GetInjurySystem();
        if (injurySystem == null) return true;

        BodyPart part = injurySystem.GetPart(req.requiredBodyPart);
        return part != null && !part.isDestroyed;
    }

    private bool CheckVisaRequirement(PreviewRequirement req)
    {
        if (!req.requiresVisa) return true;
        return TimeManager.HasValidVisa();
    }

    private bool CheckTimeRequirement(PreviewRequirement req)
    {
        if (req.availableStart == DayTime.None) return true;
        DayTime current = TimeManager.GetTimeOfDay();
        return current >= req.availableStart &&
               (req.availableEnd == DayTime.None || current <= req.availableEnd);
    }

    private bool CheckDayRequirement(PreviewRequirement req)
    {
        if (req.availableDays == null || req.availableDays.Length == 0) return true;
        int current = TimeManager.GetCurrentDayIndexWeek();
        return System.Array.Exists(req.availableDays, d => d == current);
    }

    private bool CheckSeasonRequirement(PreviewRequirement req)
    {
        if (req.availableSeasons == null || req.availableSeasons.Length == 0) return true;
        Season current = TimeManager.GetCurrentSeason();
        return System.Array.Exists(req.availableSeasons, s => s == current);
    }

    private bool CheckWeatherRequirement(PreviewRequirement req)
    {
        if (req.allowedWeather == null || req.allowedWeather.Length == 0) return true;

        // Weather currentWeather = WeatherManager.Instance?.GetCurrentWeather() ?? Weather.Sunny;
        // return System.Array.Exists(req.allowedWeather, w => w == currentWeather);
        return true;
    }

    private bool CheckRankRequirement(PreviewRequirement req)
    {
        // Check based on building type
        int currentRank = 0;

        if (currentBuilding.buildingType == BuildingType.Restaurant)
        {
            currentRank = (int)currentBuilding.restaurantTier + 1;
        }
        else if (currentBuilding.buildingType == BuildingType.Accommodation)
        {
            switch (currentBuilding.accommodationTier)
            {
                case AccommodationTier.Free: currentRank = 0; break;
                case AccommodationTier.Cheap: currentRank = 1; break;
                case AccommodationTier.Expensive: currentRank = 2; break;
                case AccommodationTier.Luxury: currentRank = 3; break;
            }
        }

        return currentRank >= req.minimumRank;
    }

    #endregion

    #region Time & Schedule

    private bool IsBuildingOpen(BuildingData building)
    {
        if (building.previewSchedule == PreviewSchedule.Always)
            return true;

        return building.previewSchedule.IsOpenAt(TimeManager.GetTimeOfDay());
    }

    private string GetTimeStatusText(BuildingData building)
    {
        if (building.previewSchedule == PreviewSchedule.Always)
            return "Always Open";

        if (!IsBuildingOpen(building))
            return $"Closed ({building.previewSchedule})";

        return $"Open ({building.previewSchedule})";
    }

    #endregion

    #region Action Management

    private bool IsActionAvailable(PreviewAction action)
    {
        // Check item requirement
        if (action.requiresItem && action.requiredItem != null)
        {
            if (InventoryManager.Instance == null ||
                !InventoryManager.Instance.HasItem(action.requiredItem, action.requiredQuantity))
                return false;
        }

        // Check body part requirement
        if (action.requiredBodyPart != BodyPart.PartType.Head)
        {
            if (TaskbarController.Instance == null) return false;

            var injurySystem = TaskbarController.Instance.GetInjurySystem();
            if (injurySystem != null)
            {
                BodyPart part = injurySystem.GetPart(action.requiredBodyPart);
                if (part != null && action.bodyPartMustBeHealthy && part.isDestroyed)
                    return false;
            }
        }

        return true;
    }

    private List<PreviewAction> GetDefaultActionsForType(BuildingType type)
    {
        List<PreviewAction> actions = new List<PreviewAction>();

        switch (type)
        {
            case BuildingType.Home:
                actions.Add(new PreviewAction
                {
                    actionName = "Sleep",
                    actionDescription = "Rest and recover health",
                    timeRequired = 8f
                });

                break;

            case BuildingType.Accommodation:
                switch (currentBuilding?.accommodationTier ?? AccommodationTier.Cheap)
                {
                    case AccommodationTier.Free:
                        actions.Add(new PreviewAction
                        {
                            actionName = "Rest",
                            actionDescription = "Basic rest (no health recovery)",
                            timeRequired = 6f
                        });
                        break;
                    case AccommodationTier.Cheap:
                        actions.Add(new PreviewAction
                        {
                            actionName = "Sleep",
                            actionDescription = "Rest and recover some health",
                            timeRequired = 8f
                        });
                        break;
                    case AccommodationTier.Expensive:
                        actions.Add(new PreviewAction
                        {
                            actionName = "Luxury Sleep",
                            actionDescription = "Full health recovery + buff",
                            timeRequired = 8f
                        });
                        break;
                    case AccommodationTier.Luxury:
                        actions.Add(new PreviewAction
                        {
                            actionName = "Royal Treatment",
                            actionDescription = "Full recovery + permanent buff",
                            timeRequired = 8f
                        });
                        break;
                }
                break;

            case BuildingType.Restaurant:
                actions.Add(new PreviewAction
                {
                    actionName = "Eat",
                    actionDescription = "Enjoy a meal",
                    timeRequired = 1f
                });
                if (currentBuilding?.restaurantTier >= RestaurantTier.TwoStar)
                {
                    actions.Add(new PreviewAction
                    {
                        actionName = "Cooking Lesson",
                        actionDescription = "Learn new recipe",
                        timeRequired = 2f,
                        requiresSkill = true,
                        requiredSkillLevel = 3
                    });
                }
                break;

            case BuildingType.Shop:
                actions.Add(new PreviewAction
                {
                    actionName = "Browse",
                    actionDescription = "Shop for items",
                    timeRequired = 0.5f
                });
                break;

            case BuildingType.Landmark:
                actions.Add(new PreviewAction
                {
                    actionName = "Visit",
                    actionDescription = "Explore the landmark",
                    timeRequired = 1f
                });
                actions.Add(new PreviewAction
                {
                    actionName = "Photograph",
                    actionDescription = "Take a photo for your collection",
                    timeRequired = 0.5f,
                    requiresItem = true,
                    requiredItem = InGameItemManager.GetRandomItem()
                });
                break;

            case BuildingType.Service:
                actions.Add(new PreviewAction
                {
                    actionName = "Use Service",
                    actionDescription = "Access building services",
                    timeRequired = 0.5f
                });
                break;

            case BuildingType.Exit:
                actions.Add(new PreviewAction
                {
                    actionName = "Travel",
                    actionDescription = "Travel to new location",
                    timeRequired = 0f
                });
                break;
        }

        return actions;
    }

    #endregion

    #region Helper Methods

    private Color GetEnvironmentTagColor(EnvironmentTag tag)
    {
        switch (tag)
        {
            case EnvironmentTag.Urban: return new Color(0.5f, 0.5f, 0.5f);
            case EnvironmentTag.Rural: return new Color(0.2f, 0.6f, 0.2f);
            case EnvironmentTag.Coastal: return new Color(0.2f, 0.5f, 0.8f);
            case EnvironmentTag.Desert: return new Color(0.8f, 0.6f, 0.2f);
            case EnvironmentTag.Cold: return new Color(0.5f, 0.7f, 0.9f);
            case EnvironmentTag.Tropical: return new Color(0.1f, 0.8f, 0.3f);
            case EnvironmentTag.Mountain: return new Color(0.4f, 0.3f, 0.2f);
            case EnvironmentTag.Industrial: return new Color(0.3f, 0.3f, 0.3f);
            case EnvironmentTag.Tourist: return new Color(1f, 0.6f, 0.2f);
            case EnvironmentTag.Water: return new Color(0.1f, 0.4f, 0.8f);
            case EnvironmentTag.Center: return new Color(0.8f, 0.2f, 0.2f);
            case EnvironmentTag.Suburb: return new Color(0.6f, 0.7f, 0.5f);
            case EnvironmentTag.Decko: return new Color(0.7f, 0.3f, 0.1f);
            case EnvironmentTag.Nature: return new Color(0.1f, 0.6f, 0.1f);
            default: return Color.white;
        }
    }

    private Color GetThemeColor(Theme theme)
    {
        switch (theme)
        {
            case Theme.Residential: return new Color(0.5f, 0.7f, 0.5f);
            case Theme.Commercial: return new Color(0.7f, 0.3f, 0.3f);
            case Theme.Industrial: return new Color(0.4f, 0.4f, 0.4f);
            case Theme.Banking: return new Color(0.2f, 0.6f, 0.2f);
            case Theme.Shady: return new Color(0.3f, 0.3f, 0.3f);
            case Theme.Bureaucratic: return new Color(0.4f, 0.4f, 0.7f);
            case Theme.Farming: return new Color(0.2f, 0.6f, 0.2f);
            case Theme.Recycling: return new Color(0.2f, 0.6f, 0.3f);
            case Theme.Travel: return new Color(0.2f, 0.4f, 0.8f);
            case Theme.Luxury: return new Color(0.7f, 0.4f, 0.7f);
            case Theme.Fashion: return new Color(0.8f, 0.3f, 0.6f);
            case Theme.Health: return new Color(0.1f, 0.7f, 0.1f);
            case Theme.Cooking: return new Color(0.8f, 0.4f, 0.1f);
            case Theme.Learning: return new Color(0.2f, 0.3f, 0.7f);
            case Theme.Cultural: return new Color(0.6f, 0.3f, 0.6f);
            case Theme.Animals: return new Color(0.3f, 0.6f, 0.3f);
            case Theme.Music: return new Color(0.7f, 0.2f, 0.5f);
            case Theme.Sport: return new Color(0.2f, 0.4f, 0.8f);
            case Theme.WeatherControl: return new Color(0.3f, 0.6f, 0.8f);
            case Theme.Holiday: return new Color(1f, 0.3f, 0.3f);
            case Theme.Spooky: return new Color(0.3f, 0.1f, 0.4f);
            default: return Color.white;
        }
    }

    #endregion

    #region Event Handlers

    private void OnActionClicked(PreviewAction action)
    {
        // Execute the action
        if (action.OnExecute != null)
        {
            action.OnExecute();
        }
        else
        {
            // Default execution
            Debug.Log($"Executing action: {action.actionName} on {currentBuilding?.buildingName}");

            // Consume items if required
            if (action.requiresItem && action.requiredItem != null)
            {
                InventoryManager.Instance?.ConsumeItem(action.requiredItem, action.requiredQuantity);
            }

            // Show feedback (executionMessage currently unused)
        }

        OnActionExecuted?.Invoke(action);

        // Refresh preview after action
        if (currentBuilding != null)
        {
            UpdateActions(currentBuilding);
        }
    }

    #endregion
}