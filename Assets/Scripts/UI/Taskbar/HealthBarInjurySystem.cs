using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarInjurySystem : MonoBehaviour
{
    [Header("Body Parts UI")]
    [SerializeField] private Transform bodyPartsContainer;
    [SerializeField] private GameObject bodyPartUIPrefab;
    [SerializeField] private Image headIcon;
    [SerializeField] private Image torsoIcon;
    [SerializeField] private Image armsIcon;
    [SerializeField] private Image legsIcon;

    [Header("Body Part References")]
    [SerializeField] private List<BodyPart> bodyParts = new List<BodyPart>();

    [Header("Token Visualization")]
    [SerializeField] private GameObject healthTokenPrefab;
    [SerializeField] private Color healthyTokenColor = Color.green;
    [SerializeField] private Color dangerTokenColor = new Color(1f, 0.5f, 0f);
    [SerializeField] private Color criticalTokenColor = Color.red;
    [SerializeField] private Color destroyedTokenColor = Color.black;

    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI conditionText;
    [SerializeField] private Image overallHealthGlow;

    [Header("Gameplay Modifiers")]
    [SerializeField] private float runSpeedMultiplier = 2.5f;
    [SerializeField] private float injuredRunSpeedMultiplier = 1.9f;
    [SerializeField] private float timeTickMultiplier = 1f;
    [SerializeField] private float injuredTimeTickMultiplier = 1.3f;

    [Header("Visuals")]
    [SerializeField] private GameObject bandagePrefab;
    [SerializeField] private GameObject castPrefab;
    [SerializeField] private Sprite healthyCharacterSprite;
    [SerializeField] private Sprite injuredCharacterSprite;

    // Events
    public System.Action<BodyPart> OnBodyPartDamaged;
    public System.Action OnPermaDeath;
    public System.Action OnGameOver;
    public System.Action<float> OnRunSpeedChanged;
    public System.Action<float> OnTimeScaleChanged;

    // Private fields
    private Dictionary<BodyPart.PartType, BodyPart> partDictionary = new Dictionary<BodyPart.PartType, BodyPart>();
    private Dictionary<BodyPart.PartType, Image> partIconDictionary = new Dictionary<BodyPart.PartType, Image>();
    private bool isDead = false;

    private void Awake()
    {
        InitializeBodyParts();
        InitializeUI();
    }

    private void Start()
    {
        UpdateAllVisuals();
    }

    #region Initialization

    private void InitializeBodyParts()
    {
        // Create body parts if not assigned
        if (bodyParts.Count == 0)
        {
            bodyParts.Add(new BodyPart(BodyPart.PartType.Head, "Head", 5));
            bodyParts.Add(new BodyPart(BodyPart.PartType.Torso, "Torso", 5));
            bodyParts.Add(new BodyPart(BodyPart.PartType.Arms, "Arms", 5));
            bodyParts.Add(new BodyPart(BodyPart.PartType.Legs, "Legs", 5));
        }

        // Build dictionaries
        partDictionary.Clear();
        foreach (var part in bodyParts)
        {
            partDictionary[part.type] = part;

            // Subscribe to events
            part.OnPartDamaged += OnPartDamaged;
            part.OnPartDestroyed += OnPartDestroyed;
            part.OnPartHealed += OnPartHealed;
        }

        // Setup icon mapping
        partIconDictionary.Clear();
        partIconDictionary[BodyPart.PartType.Head] = headIcon;
        partIconDictionary[BodyPart.PartType.Torso] = torsoIcon;
        partIconDictionary[BodyPart.PartType.Arms] = armsIcon;
        partIconDictionary[BodyPart.PartType.Legs] = legsIcon;
    }

    private void InitializeUI()
    {
        // Clear existing children
        foreach (Transform child in bodyPartsContainer)
        {
            Destroy(child.gameObject);
        }

        // Create UI for each body part
        foreach (var part in bodyParts)
        {
            GameObject uiElement = Instantiate(bodyPartUIPrefab, bodyPartsContainer);
            var partUI = uiElement.GetComponent<BodyPartUI>();
            if (partUI != null)
            {
                partUI.Setup(part);
            }
        }
    }

    #endregion

    #region Damage Distribution

    /// <summary>
    /// Distribute damage randomly across body parts
    /// </summary>
    public void DistributeDamage(int totalDamage)
    {
        if (isDead) return;

        // Ensure we don't deal more than 2 damage per part per hit
        int remainingDamage = Mathf.Min(totalDamage, 2);

        // Get list of active parts (not destroyed)
        List<BodyPart> activeParts = bodyParts.FindAll(p => !p.isDestroyed);

        if (activeParts.Count == 0)
        {
            // All parts destroyed = perma death
            TriggerPermaDeath();
            return;
        }

        // Randomly select a body part to damage
        BodyPart targetPart = activeParts[UnityEngine.Random.Range(0, activeParts.Count)];

        // Deal damage
        targetPart.TakeDamage(remainingDamage);

        Debug.Log($"Dealt {remainingDamage} damage to {targetPart.partName}. HP: {targetPart.currentHealth}/{targetPart.maxHealth}");

        // Update visuals
        UpdateAllVisuals();
        ApplyInjuryEffects();
    }

    /// <summary>
    /// Distribute damage with weighted probability based on body part importance
    /// </summary>
    public void DistributeDamageWeighted(int totalDamage)
    {
        if (isDead) return;

        int remainingDamage = Mathf.Min(totalDamage, 2);
        List<BodyPart> activeParts = bodyParts.FindAll(p => !p.isDestroyed);

        if (activeParts.Count == 0)
        {
            TriggerPermaDeath();
            return;
        }

        // Weighted selection (Head and Torso more likely to be hit)
        float[] weights = new float[activeParts.Count];
        for (int i = 0; i < activeParts.Count; i++)
        {
            switch (activeParts[i].type)
            {
                case BodyPart.PartType.Head:
                    weights[i] = 0.4f; // 40% chance
                    break;
                case BodyPart.PartType.Torso:
                    weights[i] = 0.3f; // 30% chance
                    break;
                case BodyPart.PartType.Arms:
                    weights[i] = 0.15f; // 15% chance
                    break;
                case BodyPart.PartType.Legs:
                    weights[i] = 0.15f; // 15% chance
                    break;
            }
        }

        // Normalize weights
        float totalWeight = 0f;
        foreach (float w in weights) totalWeight += w;
        for (int i = 0; i < weights.Length; i++) weights[i] /= totalWeight;

        // Select based on weights
        float random = UnityEngine.Random.value;
        float cumulative = 0f;
        int selectedIndex = 0;

        for (int i = 0; i < weights.Length; i++)
        {
            cumulative += weights[i];
            if (random <= cumulative)
            {
                selectedIndex = i;
                break;
            }
        }

        BodyPart targetPart = activeParts[selectedIndex];
        targetPart.TakeDamage(remainingDamage);

        Debug.Log($"Dealt {remainingDamage} damage to {targetPart.partName} (weighted). HP: {targetPart.currentHealth}/{targetPart.maxHealth}");

        UpdateAllVisuals();
        ApplyInjuryEffects();
    }

    /// <summary>
    /// Distribute damage evenly across all body parts
    /// </summary>
    public void DistributeDamageEvenly(int totalDamage)
    {
        if (isDead) return;

        List<BodyPart> activeParts = bodyParts.FindAll(p => !p.isDestroyed);

        if (activeParts.Count == 0)
        {
            TriggerPermaDeath();
            return;
        }

        int damagePerPart = Mathf.Min(1, totalDamage / activeParts.Count);
        int remainingDamage = totalDamage;

        // First pass: deal 1 damage to each part
        foreach (var part in activeParts)
        {
            if (remainingDamage > 0 && !part.isDestroyed)
            {
                part.TakeDamage(1);
                remainingDamage--;
            }
        }

        // Second pass: deal remaining damage randomly
        while (remainingDamage > 0)
        {
            var availableParts = bodyParts.FindAll(p => !p.isDestroyed);
            if (availableParts.Count == 0) break;

            var part = availableParts[UnityEngine.Random.Range(0, availableParts.Count)];
            int damageToDeal = Mathf.Min(1, remainingDamage);
            part.TakeDamage(damageToDeal);
            remainingDamage -= damageToDeal;
        }

        Debug.Log($"Dealt {totalDamage} damage evenly distributed");

        UpdateAllVisuals();
        ApplyInjuryEffects();
    }

    #endregion

    #region Injury Effects

    private void ApplyInjuryEffects()
    {
        bool headDestroyed = GetPart(BodyPart.PartType.Head).isDestroyed;
        bool armsDestroyed = GetPart(BodyPart.PartType.Arms).isDestroyed;
        bool legsDestroyed = GetPart(BodyPart.PartType.Legs).isDestroyed;
        bool torsoDestroyed = GetPart(BodyPart.PartType.Torso).isDestroyed;

        // Head injury: disable books/magic/small talk
        if (headDestroyed)
        {
            ApplyHeadInjuryEffects();
        }

        // Legs injury: slow down run speed
        if (legsDestroyed)
        {
            ApplyLegsInjuryEffects();
        }

        // Arms injury: disable crafting/cooking
        if (armsDestroyed)
        {
            ApplyArmsInjuryEffects();
        }

        // Torso injury: disable high-level skills
        if (torsoDestroyed)
        {
            ApplyTorsoInjuryEffects();
        }

        // Check for perma death
        if (headDestroyed && torsoDestroyed && armsDestroyed && legsDestroyed)
        {
            TriggerPermaDeath();
        }
    }

    private void ApplyHeadInjuryEffects()
    {
        Debug.Log("Head destroyed! Disabling books, magic, and small talk");

        // Disable book access
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.DisableCategory("Books");
            InventoryManager.Instance.DisableCategory("Beastiary");
            InventoryManager.Instance.DisableCategory("Recipes");
        }

        // Disable magic in combat
        if (CombatManager.Instance != null)
        {
            CombatManager.Instance.DisableMagic();
        }

        // Swap hair/hat with bandages
        if (CharacterCustomization.Instance != null)
        {
            CharacterCustomization.Instance.ApplyBandageToHead();
        }

        // Apply bandage visual
        if (bandagePrefab != null)
        {
            Instantiate(bandagePrefab, GetHeadTransform(), false);
        }
    }

    private void ApplyLegsInjuryEffects()
    {
        Debug.Log("Legs destroyed! Slowing run speed and accelerating time");

        // Slow down run speed
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetRunSpeedMultiplier(injuredRunSpeedMultiplier);
            OnRunSpeedChanged?.Invoke(injuredRunSpeedMultiplier);
        }

        // Speed up game clock
        TimeManager.SetInGameTimeProgression(injuredTimeTickMultiplier);
        OnTimeScaleChanged?.Invoke(injuredTimeTickMultiplier);

        // Apply cast visual to feet
        if (CharacterCustomization.Instance != null)
        {
            CharacterCustomization.Instance.ApplyCastToFeet();
        }

        // Instantiate cast on feet
        if (castPrefab != null)
        {
            Transform feetTransform = GetFeetTransform();
            if (feetTransform != null)
            {
                Instantiate(castPrefab, feetTransform.position, Quaternion.identity, feetTransform);
            }
        }
    }

    private void ApplyArmsInjuryEffects()
    {
        Debug.Log("Arms destroyed! Disabling crafting and cooking");

        // Disable crafting/cooking
        if (CraftingManager.Instance != null)
        {
            CraftingManager.Instance.DisableCrafting();
            CraftingManager.Instance.DisableCooking();
        }

        // Apply cast to one hand
        if (CharacterCustomization.Instance != null)
        {
            CharacterCustomization.Instance.ApplyCastToHand();
        }

        // Instantiate cast on hand
        if (castPrefab != null)
        {
            Transform handTransform = GetHandTransform();
            if (handTransform != null)
            {
                Instantiate(castPrefab, handTransform.position, Quaternion.identity, handTransform);
            }
        }
    }

    private void ApplyTorsoInjuryEffects()
    {
        Debug.Log("Torso destroyed! Disabling high-level skills (Level > 10)");

        // Disable high-level skills
        if (SkillManager.Instance != null)
        {
            SkillManager.Instance.DisableHighLevelSkills(10);
        }
    }

    private void TriggerPermaDeath()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log("PERMA DEATH! All body parts destroyed.");

        OnPermaDeath?.Invoke();

        // Check if all party members are dead
        if (PartyManager.Instance != null)
        {
            if (PartyManager.Instance.AllMembersDead())
            {
                TriggerGameOver();
            }
        }
        else
        {
            // Assume single player
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        Debug.Log("GAME OVER! All party members dead.");
        OnGameOver?.Invoke();

        // Show game over screen
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowGameOver();
        }
    }

    #endregion

    #region Healing

    public void HealBodyPart(BodyPart.PartType partType, int healAmount)
    {
        var part = GetPart(partType);
        if (part != null && !part.isDestroyed)
        {
            part.Heal(healAmount);
            UpdateAllVisuals();
            RemoveInjuryEffects(partType);
        }
    }

    public void HealAllParts(int healAmount)
    {
        foreach (var part in bodyParts)
        {
            if (!part.isDestroyed)
            {
                part.Heal(healAmount);
            }
        }
        UpdateAllVisuals();
        // Reapply any remaining injury effects
        ApplyInjuryEffects();
    }

    public void FullHeal()
    {
        foreach (var part in bodyParts)
        {
            if (part.isDestroyed)
            {
                // Can't heal destroyed parts (would need medical attention)
                continue;
            }
            part.currentHealth = part.maxHealth;
        }

        isDead = false;
        UpdateAllVisuals();
        RestoreAllFunctions();
    }

    private void RemoveInjuryEffects(BodyPart.PartType partType)
    {
        switch (partType)
        {
            case BodyPart.PartType.Head:
                RestoreHeadFunctions();
                break;
            case BodyPart.PartType.Legs:
                RestoreLegsFunctions();
                break;
            case BodyPart.PartType.Arms:
                RestoreArmsFunctions();
                break;
            case BodyPart.PartType.Torso:
                RestoreTorsoFunctions();
                break;
        }
    }

    private void RestoreAllFunctions()
    {
        RestoreHeadFunctions();
        RestoreLegsFunctions();
        RestoreArmsFunctions();
        RestoreTorsoFunctions();
    }

    private void RestoreHeadFunctions()
    {
        // Re-enable books
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.EnableCategory("Books");
            InventoryManager.Instance.EnableCategory("Beastiary");
            InventoryManager.Instance.EnableCategory("Recipes");
        }

        // Re-enable magic
        if (CombatManager.Instance != null)
        {
            CombatManager.Instance.EnableMagic();
        }

        // Remove bandages
        if (CharacterCustomization.Instance != null)
        {
            CharacterCustomization.Instance.RemoveBandageFromHead();
        }
    }

    private void RestoreLegsFunctions()
    {
        // Restore run speed
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetRunSpeedMultiplier(runSpeedMultiplier);
            OnRunSpeedChanged?.Invoke(runSpeedMultiplier);
        }

        // Restore time scale
        TimeManager.SetInGameTimeProgression(timeTickMultiplier);
        OnTimeScaleChanged?.Invoke(timeTickMultiplier);

        // Remove casts
        if (CharacterCustomization.Instance != null)
        {
            CharacterCustomization.Instance.RemoveCastFromFeet();
        }
    }

    private void RestoreArmsFunctions()
    {
        // Re-enable crafting/cooking
        if (CraftingManager.Instance != null)
        {
            CraftingManager.Instance.EnableCrafting();
            CraftingManager.Instance.EnableCooking();
        }

        // Remove casts
        if (CharacterCustomization.Instance != null)
        {
            CharacterCustomization.Instance.RemoveCastFromHand();
        }
    }

    private void RestoreTorsoFunctions()
    {
        // Re-enable high-level skills
        if (SkillManager.Instance != null)
        {
            SkillManager.Instance.EnableHighLevelSkills();
        }
    }

    #endregion

    #region Visual Updates

    private void UpdateAllVisuals()
    {
        UpdateBodyPartVisuals();
        UpdateTokensVisuals();
        UpdateStatusText();
        UpdateOverallHealthGlow();
    }

    private void UpdateBodyPartVisuals()
    {
        foreach (var part in bodyParts)
        {
            if (partIconDictionary.TryGetValue(part.type, out Image icon))
            {
                if (part.isDestroyed)
                {
                    icon.color = Color.black;
                }
                else if (part.IsCritical())
                {
                    icon.color = criticalTokenColor;
                }
                else if (part.IsInDanger())
                {
                    icon.color = dangerTokenColor;
                }
                else
                {
                    icon.color = healthyTokenColor;
                }
            }
        }
    }

    private void UpdateTokensVisuals()
    {
        foreach (var part in bodyParts)
        {
            var partUI = GetPartUI(part.type);
            if (partUI != null)
            {
                partUI.UpdateTokens(part.currentHealth, part.maxHealth);
            }
        }
    }

    private void UpdateStatusText()
    {
        if (statusText == null) return;

        string status = "HEALTHY";
        Color color = healthyTokenColor;

        if (isDead)
        {
            status = "DEAD";
            color = destroyedTokenColor;
        }
        else
        {
            int destroyedCount = bodyParts.FindAll(p => p.isDestroyed).Count;

            if (destroyedCount >= 3)
            {
                status = "DYING";
                color = criticalTokenColor;
            }
            else if (destroyedCount >= 2)
            {
                status = "SEVERE INJURIES";
                color = criticalTokenColor;
            }
            else if (destroyedCount >= 1)
            {
                status = "INJURED";
                color = dangerTokenColor;
            }
        }

        statusText.text = status;
        statusText.color = color;
    }

    private void UpdateOverallHealthGlow()
    {
        if (overallHealthGlow == null) return;

        int totalHealth = 0;
        int maxTotalHealth = 0;

        foreach (var part in bodyParts)
        {
            totalHealth += part.currentHealth;
            maxTotalHealth += part.maxHealth;
        }

        float percent = (float)totalHealth / maxTotalHealth;

        if (percent > 0.75f)
            overallHealthGlow.color = healthyTokenColor;
        else if (percent > 0.5f)
            overallHealthGlow.color = dangerTokenColor;
        else
            overallHealthGlow.color = criticalTokenColor;
    }

    #endregion

    #region Helper Methods

    public BodyPart GetPart(BodyPart.PartType type)
    {
        return partDictionary.TryGetValue(type, out BodyPart part) ? part : null;
    }

    private BodyPartUI GetPartUI(BodyPart.PartType type)
    {
        foreach (Transform child in bodyPartsContainer)
        {
            var ui = child.GetComponent<BodyPartUI>();
            if (ui != null && ui.PartType == type)
                return ui;
        }
        return null;
    }

    private Transform GetHeadTransform()
    {
        // Find head transform on character
        GameObject character = GameObject.FindGameObjectWithTag("Player");
        if (character != null)
        {
            Transform head = character.transform.Find("Head");
            if (head != null) return head;
        }
        return null;
    }

    private Transform GetFeetTransform()
    {
        GameObject character = GameObject.FindGameObjectWithTag("Player");
        if (character != null)
        {
            Transform feet = character.transform.Find("Feet");
            if (feet != null) return feet;
        }
        return null;
    }

    private Transform GetHandTransform()
    {
        GameObject character = GameObject.FindGameObjectWithTag("Player");
        if (character != null)
        {
            Transform hand = character.transform.Find("Hand");
            if (hand != null) return hand;
        }
        return null;
    }

    public int GetTotalHealth()
    {
        int total = 0;
        foreach (var part in bodyParts)
        {
            total += part.currentHealth;
        }
        return total;
    }

    public int GetMaxTotalHealth()
    {
        int total = 0;
        foreach (var part in bodyParts)
        {
            total += part.maxHealth;
        }
        return total;
    }

    public float GetOverallHealthPercent()
    {
        return (float)GetTotalHealth() / GetMaxTotalHealth();
    }

    #endregion

    #region Event Handlers

    private void OnPartDamaged(BodyPart part)
    {
        OnBodyPartDamaged?.Invoke(part);
        Debug.Log($"{part.partName} damaged! HP: {part.currentHealth}/{part.maxHealth}");
    }

    private void OnPartDestroyed(BodyPart part)
    {
        Debug.Log($"{part.partName} DESTROYED!");
        ApplyInjuryEffects();
    }

    private void OnPartHealed(BodyPart part)
    {
        Debug.Log($"{part.partName} healed! HP: {part.currentHealth}/{part.maxHealth}");
        UpdateAllVisuals();
    }

    #endregion

    // Add to TaskbarController.cs
    [Header("Injury System")]
    [SerializeField] private HealthBarInjurySystem injurySystem;

    public HealthBarInjurySystem GetInjurySystem() => injurySystem;

    public void DistributeDamage(int damage, bool weighted = true)
    {
        if (injurySystem != null)
        {
            if (weighted)
                injurySystem.DistributeDamageWeighted(damage);
            else
                injurySystem.DistributeDamage(damage);
        }
    }

    /* public void DistributeDamageEvenly(int damage)
    {
        if (injurySystem != null)
        {
            injurySystem.DistributeDamageEvenly(damage);
        }
    }

    public void HealBodyPart(BodyPart.PartType part, int amount)
    {
        if (injurySystem != null)
        {
            injurySystem.HealBodyPart(part, amount);
        }
    }

     public void FullHeal()
    {
        if (injurySystem != null)
        {
            injurySystem.FullHeal();
        }
    } */

    public bool IsCharacterDead()
    {
        return injurySystem != null && injurySystem.IsDead;
    }

    /*
        public float GetOverallHealthPercent()
        {
            return injurySystem != null ? injurySystem.GetOverallHealthPercent() : 1f;
        }
    */
    #region Public Properties

    public bool IsDead => isDead;
    public List<BodyPart> BodyParts => bodyParts;
    public bool HasHeadInjury => GetPart(BodyPart.PartType.Head).isDestroyed;
    public bool HasTorsoInjury => GetPart(BodyPart.PartType.Torso).isDestroyed;
    public bool HasArmsInjury => GetPart(BodyPart.PartType.Arms).isDestroyed;
    public bool HasLegsInjury => GetPart(BodyPart.PartType.Legs).isDestroyed;

    #endregion
}