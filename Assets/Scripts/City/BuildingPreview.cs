
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System;

public class BuildingPreview : MonoBehaviour
{

    [Header("Rank")]
    public Image Rank_slot1_empty;
    public Image Rank_slot1_half;
    public Image Rank_slot1_full;

    public Image Rank_slot2_empty;
    public Image Rank_slot2_half;
    public Image Rank_slot2_full;

    public Image Rank_slot3_empty;
    public Image Rank_slot3_half;
    public Image Rank_slot3_full;

    [Header("Price")]
    public Image price_slot1;
    public Image price_slot2;
    public Image price_slot3;
    public Image price_slot1_free;

    [Header("Duration")]
    public Image duration_slot1;
    public Image duration_slot2;
    public Image duration_slot3;

    [Header("Activity Icons")]
    public Image option_cooking;
    public Image option_sleeping;
    public Image option_shopping;
    public Image option_Visa;
    public Image option_Recycling;
    public Image option_Enviromental;
    public Image option_Healthcare;
    public Image option_Appeareance;
    public Image option_eating;
    public Image option_Lore;
    public Image option_Gambling;
    public Image option_Social;

    [Header("Opening Status")]
    public Image opening_hours_Open;
    public Image opening_hours_Closed_daytime;
    public Image opening_hours_Closed_Charm;

    public Image DayTime_Header;
    public Image DayTime_Morning;
    public Image DayTime_Afternoon;
    public Image DayTime_Night;
    public Image DayTime_day;
    public Image Charming_Header;
    public Image Charming_shady;
    public Image Charming_fancy;
    public Image Ownership_Header;
    public Image Ownership_Key;

    public Image Durration_arrow;
    public Image durration_door;

    public GameObject isOpen;
    public GameObject BuildingInfoPanel;
    private int currentDuration = 0;
    private BuildingInteractionInfo currentBuilding;

    private void OnEnable()
    {
        TimeManager.OnDayTimeChanged += HandleDayTimeChanged;
    }

    private void OnDisable()
    {
        TimeManager.OnDayTimeChanged -= HandleDayTimeChanged;
    }

    private void Start()
    {
        UpdateOpeningStatus();
    }

    private void ShowPrice(BuildingPriceTier tier)
    {
        // The four price icons are mutually exclusive — exactly one enabled.
        if (price_slot1_free != null) price_slot1_free.enabled = tier == BuildingPriceTier.Free;
        if (price_slot1 != null) price_slot1.enabled = tier == BuildingPriceTier.Cheap;
        if (price_slot2 != null) price_slot2.enabled = tier == BuildingPriceTier.Normal;
        if (price_slot3 != null) price_slot3.enabled = tier == BuildingPriceTier.Expensive;
    }

    public void Show(BuildingInteractionInfo building)
    {
        Debug.Log($"[BuildingPreview] Show called with building: {building?.BuildingName ?? "null"}");

        if (building == null)
        {
            Debug.LogWarning("[BuildingPreview] Show received null building — hiding.");
            Hide();
            return;
        }

        // Same building already shown → no-op.
        if (currentBuilding != null && currentBuilding.BuildingId == building.BuildingId)
        {
            Debug.Log($"[BuildingPreview] Same building already shown ({building.BuildingId}) — skipping.");
            return;
        }

        currentBuilding = building;
        currentDuration = building.duration;

        LogBuildingData(building);

        if (BuildingInfoPanel != null)
            BuildingInfoPanel.SetActive(true);

        // ---- Data-driven fills ----
        BuildingData data = building.Data;
        if (data != null)
        {
            bool showRank = data.previewVisuals == null || data.previewVisuals.showRankStars;
            bool showTier = data.previewVisuals == null || data.previewVisuals.showTierBadge;

            // BuildingData.rank is [Range(0,3)]; ShowRank() interprets a 0–6 ladder.
            // Multiply by 2 so rank 1 = one full star, rank 2 = two full stars, rank 3 = three full stars.
            ShowRank(showRank ? data.rank * 2 : 0);

            ShowPrice(showTier ? data.priceTier : BuildingPriceTier.Free);

            ShowCategory(data.GetPreviewCategories());

            ShowOwnershipStatus(false);   // till ownership is wired
        }
        else
        {
            Debug.LogWarning($"[BuildingPreview] Data is null for '{building.BuildingId}' — showing empty preview.");
            ShowRank(0);
            ShowPrice(BuildingPriceTier.Free);
            ShowCategory(System.Array.Empty<PreviewCategory>());
            ShowOwnershipStatus(false);
        }

        // Opening hours + duration hourglasses. Runs last so it layers the
        // closed-reason icons on top of the base state set above.
        UpdateOpeningStatus();
    }



    private void LogBuildingData(BuildingInteractionInfo b)
    {
        Debug.Log("========== [BuildingPreview] Data Dump ==========");

        // --- Basic identity ---
        Debug.Log($"[Identity] BuildingId      : {b.BuildingId ?? "<null>"}");
        Debug.Log($"[Identity] BuildingName    : {b.BuildingName ?? "<null>"}");
        Debug.Log($"[Identity] SpawnedObject   : {b.SpawnedObjectName ?? "<null>"}");
        Debug.Log($"[Identity] CollectionArray : {b.CollectionArrayName ?? "<null>"}");
        Debug.Log($"[Identity] ArrayIndex      : {b.ArrayIndex}");
        Debug.Log($"[Identity] InstanceNumber  : {b.InstanceNumber}");

        // --- Duration ---
        Debug.Log($"[Duration] duration        : {b.duration} (0=none,1=fast,2=med,3=long)");

        // --- Position / footprint ---
        Debug.Log($"[Grid] OriginTile         : {b.OriginTile}");
        Debug.Log($"[Grid] FootprintSize      : {b.FootprintSize}");

        // --- PreviewRequirements (on BuildingInteractionInfo) ---
        if (b.previewRequirements != null)
        {
            Debug.Log($"[Req/InteractionInfo] previewSchedule : {b.previewRequirements.previewSchedule}");
        }
        else
        {
            Debug.LogWarning("[Req/InteractionInfo] previewRequirements is NULL");
        }

        // --- BuildingData ---
        if (b.Data == null)
        {
            Debug.LogError("[Data] BuildingData (b.Data) is NULL — cannot populate rank/price/categories!");
            Debug.Log("========== End Data Dump ==========");
            return;
        }

        Debug.Log($"[Data] BuildingData present (type: {b.Data.GetType().Name})");

        if (b.Data.previewSchedule != PreviewSchedule.Always || b.previewRequirements == null)
        {
            // Only meaningful if the interaction info didn't override it.
            Debug.Log($"[Data] previewSchedule    : {b.Data.previewSchedule}");
        }

        if (b.Data.previewRequirements != null)
        {
            Debug.Log($"[Data] previewRequirements count : {b.Data.previewRequirements.Count}");
            for (int i = 0; i < b.Data.previewRequirements.Count; i++)
            {
                var req = b.Data.previewRequirements[i];
                if (req == null)
                {
                    Debug.LogWarning($"[Data] requirement[{i}] is NULL");
                    continue;
                }
                Debug.Log($"[Data] requirement[{i}] type={req.type} " +
                          $"minCharm={req.minimumCharm} maxCharm={req.maximumCharm}");
            }
        }
        else
        {
            Debug.Log("[Data] previewRequirements list is NULL (fine if building has no requirements)");
        }

        // --- Preview data ---
        Debug.Log($"[Data] rank        : {b.Data.rank}   (UI will show {b.Data.rank * 2}/6)");
        Debug.Log($"[Data] priceTier   : {b.Data.priceTier}");
        Debug.Log($"[Data] duration    : {b.Data.duration}");
        Debug.Log($"[Data] buildingType: {b.Data.buildingType}");
        Debug.Log($"[Data] shopType    : {b.Data.shopType}");
        Debug.Log($"[Data] serviceType : {b.Data.serviceType}  subtype={b.Data.GetServiceSubtypeDisplayString()}");

        var cats = b.Data.GetPreviewCategories();
        Debug.Log($"[Data] previewCategories : " +
                  (cats != null && cats.Length > 0
                      ? string.Join(",", cats)
                      : "<none>"));
        Debug.Log("========== End Data Dump ==========");
    }

    public bool CanEnter(BuildingInteractionInfo building)
    {
        if (building == null) return false;
        if (currentBuilding == null) return false;
        if (currentBuilding.BuildingId != building.BuildingId) return false;

        // isOpen is the same object UpdateOpeningStatus() toggles.
        return isOpen != null && isOpen.activeSelf;
    }

    public void Hide()
    {
        Debug.Log("[BuildingPreview] Hide called.");
        currentBuilding = null;
        currentDuration = 0;

        if (BuildingInfoPanel != null)
            BuildingInfoPanel.SetActive(false);

        if (isOpen != null)
            isOpen.SetActive(false);

        // Optionally reset icons so next Show starts from a clean slate.
        // Currently Show() overwrites everything, so these are no-ops
        // unless you add a fade-in/out later. Uncomment if needed.
        // ShowRank(0);
        // ShowPrice(BuildingPriceTier.Free);
        // ShowCategory(System.Array.Empty<PreviewCategory>());
    }

    private void HandleDayTimeChanged(DayTime newTime)
    {
        UpdateOpeningStatus();
    }

    private bool IsBuildingOpen()
    {
        if (currentBuilding == null)
            return false;

        PreviewSchedule schedule = currentBuilding.previewRequirements != null
            ? currentBuilding.previewRequirements.previewSchedule
            : currentBuilding.Data != null
                ? currentBuilding.Data.previewSchedule
                : PreviewSchedule.Always;

        return schedule.IsOpenAt(TimeManager.CurrentDayTime);
    }

    private void ShowRank(int rank)
    {
        SetRankSlot(
            Rank_slot1_empty, Rank_slot1_half, Rank_slot1_full,
            rank);

        SetRankSlot(
            Rank_slot2_empty, Rank_slot2_half, Rank_slot2_full,
            rank - 2);

        SetRankSlot(
            Rank_slot3_empty, Rank_slot3_half, Rank_slot3_full,
            rank - 4);
    }

    private void SetRankSlot(
        Image empty, Image half, Image full, int value)
    {
        if (empty != null) empty.enabled = value <= 0;
        if (half != null) half.enabled = value == 1;
        if (full != null) full.enabled = value >= 2;
    }

    private void ShowDurationIcons(bool show)
    {
        if (duration_slot1 != null)
            duration_slot1.enabled = show && currentDuration >= 1;

        if (duration_slot2 != null)
            duration_slot2.enabled = show && currentDuration >= 2;

        if (duration_slot3 != null)
            duration_slot3.enabled = show && currentDuration >= 3;
    }

    private void HideAllReasonIcons()
    {
        if (DayTime_Header != null)
            DayTime_Header.enabled = false;

        if (DayTime_Morning != null)
            DayTime_Morning.enabled = false;

        if (DayTime_Afternoon != null)
            DayTime_Afternoon.enabled = false;

        if (DayTime_Night != null)
            DayTime_Night.enabled = false;

        if (DayTime_day != null)
            DayTime_day.enabled = false;

        if (Charming_Header != null)
            Charming_Header.enabled = false;

        if (Charming_fancy != null)
            Charming_fancy.enabled = false;

        if (Charming_shady != null)
            Charming_shady.enabled = false;

        if (Durration_arrow != null)
            Durration_arrow.enabled = false;

        if (durration_door != null)
            durration_door.enabled = false;

        if (Ownership_Header != null)
            Ownership_Header.enabled = false;

        if (Ownership_Key != null)
            Ownership_Key.enabled = false;
    }

    private void ShowDayTimeReason()
    {
        HideAllReasonIcons();

        if (DayTime_Header != null)
            DayTime_Header.enabled = true;

        DayTime now = TimeManager.CurrentDayTime;

        if (now == DayTime.Morning)
        {
            if (DayTime_Morning != null)
                DayTime_Morning.enabled = true;
        }
        else if (now == DayTime.Afternoon)
        {
            if (DayTime_Afternoon != null)
                DayTime_Afternoon.enabled = true;
        }
        else if (now == DayTime.Night)
        {
            if (DayTime_Night != null)
                DayTime_Night.enabled = true;
        }
        else if (now != DayTime.None)
        {
            if (DayTime_day != null)
                DayTime_day.enabled = true;
        }
    }

    private void ShowCharmReason()
    {
        HideAllReasonIcons();

        if (Charming_Header != null)
            Charming_Header.enabled = true;

        if (Durration_arrow != null)
            Durration_arrow.enabled = true;

        if (durration_door != null)
            durration_door.enabled = true;

        if (currentBuilding == null ||
            currentBuilding.Data == null ||
            currentBuilding.Data.previewRequirements == null)
            return;

        if (WorldStateManager.Instance == null ||
            CharacterManager.Instance == null)
            return;

        int activeCharacter =
            WorldStateManager.Instance.getActiveCharacter();

        int charm =
            CharacterManager.Instance.getCharm(activeCharacter);

        foreach (PreviewRequirement requirement
                 in currentBuilding.Data.previewRequirements)
        {
            if (requirement == null ||
                requirement.type !=
                PreviewRequirement.RequirementType.Charm)
                continue;

            // Assumption: below minimum means Fancy is required.
            if (charm < requirement.minimumCharm)
            {
                if (Charming_fancy != null)
                    Charming_fancy.enabled = true;

                return;
            }

            // Assumption: above maximum means Shady is required.
            if (charm > requirement.maximumCharm)
            {
                if (Charming_shady != null)
                    Charming_shady.enabled = true;

                return;
            }
        }
    }

    private void ShowCategory(PreviewCategory[] categories)
    {
        SetIcon(option_cooking, categories, PreviewCategory.Cooking);
        SetIcon(option_sleeping, categories, PreviewCategory.Rest);
        SetIcon(option_shopping, categories, PreviewCategory.Shopping);
        SetIcon(option_Visa, categories, PreviewCategory.Visa);
        SetIcon(option_Recycling, categories, PreviewCategory.Recycling);
        SetIcon(option_Enviromental, categories, PreviewCategory.Environment);
        SetIcon(option_Healthcare, categories, PreviewCategory.Healthcare);
        SetIcon(option_Appeareance, categories, PreviewCategory.Appearance);
        SetIcon(option_eating, categories, PreviewCategory.Eating);
        SetIcon(option_Lore, categories, PreviewCategory.Lore);
        SetIcon(option_Gambling, categories, PreviewCategory.Gambling);
        SetIcon(option_Social, categories, PreviewCategory.Social);
    }

    private void SetIcon(Image icon, PreviewCategory[] categories, PreviewCategory category)
    {
        if (icon == null)
            return;

        bool active = categories != null && categories.Contains(category);
        icon.color = active ? Color.white : Color.black;
    }

    private bool MeetsCharmRequirement()
    {
        if (currentBuilding == null)
            return true;

        if (currentBuilding.Data == null ||
            currentBuilding.Data.previewRequirements == null)
            return true;

        foreach (PreviewRequirement requirement in currentBuilding.Data.previewRequirements)
        {
            if (requirement == null ||
                requirement.type != PreviewRequirement.RequirementType.Charm)
            {
                continue;
            }

            if (WorldStateManager.Instance == null || CharacterManager.Instance == null)
                return false;

            int activeCharacter = WorldStateManager.Instance.getActiveCharacter();
            int charm = CharacterManager.Instance.getCharm(activeCharacter);
            if (charm < requirement.minimumCharm || charm > requirement.maximumCharm)
                return false;
        }

        return true;
    }

    private void UpdateOpeningStatus()
    {
        bool isOpenByTime = IsBuildingOpen();
        bool meetsCharm = MeetsCharmRequirement();

        bool canAccess = isOpenByTime && meetsCharm;

        // Enable/disable the action button hint.
        if (isOpen != null)
            isOpen.SetActive(canAccess);

        // Existing opening-status icons.
        if (opening_hours_Open != null)
            opening_hours_Open.enabled = canAccess;

        if (opening_hours_Closed_daytime != null)
            opening_hours_Closed_daytime.enabled = !isOpenByTime;

        if (opening_hours_Closed_Charm != null)
            opening_hours_Closed_Charm.enabled =
                isOpenByTime && !meetsCharm;

        // Hide all detailed reason icons first.
        HideAllReasonIcons();

        // Show hourglasses only while the building is accessible.
        ShowDurationIcons(canAccess);

        // Priority 1: closed because of the time.
        if (!isOpenByTime)
        {
            ShowDayTimeReason();
            return;
        }

        // Priority 2: closed because of Charm.
        if (!meetsCharm)
        {
            ShowCharmReason();
            return;
        }

        // Otherwise, the building is open.
        // Ownership status will be added separately.
    }

    private void ShowOwnershipStatus(bool show)
    {
        if (Ownership_Header != null)
            Ownership_Header.enabled = show;

        if (Ownership_Key != null)
            Ownership_Key.enabled = show;
    }
}
