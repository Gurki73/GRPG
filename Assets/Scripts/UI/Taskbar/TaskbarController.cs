using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskbarController : MonoBehaviour
{
    [Header("Taskbar Modules")]
    [SerializeField] private GameObject healthBarModule;
    [SerializeField] private GameObject minimapModule;
    [SerializeField] private GameObject stateEffectsModule;
    [SerializeField] private GameObject dayTimerModule;
    [SerializeField] private GameObject stopWatchModule;
    [SerializeField] private GameObject visaTimerModule;
    [SerializeField] private GameObject moneyModule;

    [Header("Layout Groups")]
    [SerializeField] private GameObject dungeonLayout;
    [SerializeField] private GameObject combatLayout;
    [SerializeField] private GameObject cityLayout;
    [SerializeField] private GameObject shopLayout;
    [SerializeField] private GameObject travelLayout;

    [Header("Injury System")]
    [SerializeField] private HealthBarInjurySystem injurySystem;

    private GameplaySettings.TaskbarLayout currentLayout = GameplaySettings.TaskbarLayout.None;
    private Dictionary<GameplaySettings.TaskbarLayout, System.Action> layoutActions;

    private static TaskbarController _instance;
    public static TaskbarController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<TaskbarController>();
                if (_instance == null)
                {
                    Debug.LogWarning("TaskbarController not found in scene!");
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
            _instance = this;
        else if (_instance != this)
            Destroy(gameObject);
        InitializeLayoutActions();
    }

    // Add to TaskbarController
    [Header("Money Module")]
    [SerializeField] private MoneyUI moneyUI;

    public MoneyUI GetMoneyUI() => moneyUI;

    // Update money when location changes
    public void UpdateMoneyForLocation(Location location)
    {
        if (moneyUI != null)
        {
            moneyUI.SetCurrencyFromLocation(location);
            moneyUI.RefreshMoney();
        }
    }

    // Update money when character changes
    public void UpdateMoneyForCharacter(int characterIndex)
    {
        if (moneyUI != null)
        {
            moneyUI.RefreshMoney();
        }
    }

    // Purchase method
    public bool TryPurchase(float price, CurrencyName currency)
    {
        if (moneyUI != null)
        {
            return moneyUI.TryPurchase(price, currency);
        }
        return false;
    }

    private void InitializeLayoutActions()
    {
        layoutActions = new Dictionary<GameplaySettings.TaskbarLayout, System.Action>
        {
            { GameplaySettings.TaskbarLayout.None, () => SetLayoutNone() },
            { GameplaySettings.TaskbarLayout.Dungeon, () => SetLayoutDungeon() },
            { GameplaySettings.TaskbarLayout.Combat, () => SetLayoutCombat() },
            { GameplaySettings.TaskbarLayout.City, () => SetLayoutCity() },
            { GameplaySettings.TaskbarLayout.Shop, () => SetLayoutShop() },
            { GameplaySettings.TaskbarLayout.Restaurant, () => SetLayoutShop() }, // Same as Shop
            { GameplaySettings.TaskbarLayout.Accommodation, () => SetLayoutShop() }, // Same as Shop
            { GameplaySettings.TaskbarLayout.Travel, () => SetLayoutTravel() }
        };
    }

    public void SetTaskbarLayout(GameplaySettings.TaskbarLayout layout)
    {
        if (currentLayout == layout) return;

        currentLayout = layout;

        if (layoutActions.ContainsKey(layout))
        {
            layoutActions[layout]?.Invoke();
            Debug.Log($"Taskbar layout changed to: {layout}");
        }
        else
        {
            Debug.LogWarning($"No layout action defined for: {layout}");
            SetLayoutNone();
        }
    }

    #region Layout Configurations

    private void SetLayoutNone()
    {
        // Hide all modules
        SetModuleActive(healthBarModule, false);
        SetModuleActive(minimapModule, false);
        SetModuleActive(stateEffectsModule, false);
        SetModuleActive(dayTimerModule, false);
        SetModuleActive(stopWatchModule, false);
        SetModuleActive(visaTimerModule, false);
        SetModuleActive(moneyModule, false);

        // Hide all layout containers
        SetLayoutGroupActive(dungeonLayout, false);
        SetLayoutGroupActive(combatLayout, false);
        SetLayoutGroupActive(cityLayout, false);
        SetLayoutGroupActive(shopLayout, false);
        SetLayoutGroupActive(travelLayout, false);
    }

    private void SetLayoutDungeon()
    {
        SetLayoutNone(); // Reset first

        // Show: healthbar, minimap, state effects, daytimer, stopWatch
        SetModuleActive(healthBarModule, true);
        SetModuleActive(minimapModule, true);
        SetModuleActive(stateEffectsModule, true);
        SetModuleActive(dayTimerModule, true);
        SetModuleActive(stopWatchModule, true);

        // Hide others
        SetModuleActive(visaTimerModule, false);
        SetModuleActive(moneyModule, false);

        // Show layout container
        SetLayoutGroupActive(dungeonLayout, true);
    }

    private void SetLayoutCombat()
    {
        SetLayoutNone(); // Reset first

        // Show: healthbar, state effects only
        SetModuleActive(healthBarModule, true);
        SetModuleActive(stateEffectsModule, true);

        // Hide others
        SetModuleActive(minimapModule, false);
        SetModuleActive(dayTimerModule, false);
        SetModuleActive(stopWatchModule, false);
        SetModuleActive(visaTimerModule, false);
        SetModuleActive(moneyModule, false);

        SetLayoutGroupActive(combatLayout, true);
    }

    private void SetLayoutCity()
    {
        SetLayoutNone(); // Reset first

        // Show: healthbar, state effects, visa timer, day timer, money
        SetModuleActive(healthBarModule, true);
        SetModuleActive(stateEffectsModule, true);
        SetModuleActive(visaTimerModule, true);
        SetModuleActive(dayTimerModule, true);
        SetModuleActive(moneyModule, true);

        // Hide others
        SetModuleActive(minimapModule, false);
        SetModuleActive(stopWatchModule, false);

        SetLayoutGroupActive(cityLayout, true);
    }

    private void SetLayoutShop()
    {
        SetLayoutNone(); // Reset first

        // Show: money only
        SetModuleActive(moneyModule, true);

        // Hide others
        SetModuleActive(healthBarModule, false);
        SetModuleActive(minimapModule, false);
        SetModuleActive(stateEffectsModule, false);
        SetModuleActive(dayTimerModule, false);
        SetModuleActive(stopWatchModule, false);
        SetModuleActive(visaTimerModule, false);

        SetLayoutGroupActive(shopLayout, true);
    }

    private void SetLayoutTravel()
    {
        SetLayoutDungeon(); // Same as Dungeon for now
        SetLayoutGroupActive(travelLayout, true);
    }

    #endregion

    #region Helper Methods

    private void SetModuleActive(GameObject module, bool active)
    {
        if (module != null && module.activeSelf != active)
            module.SetActive(active);
    }

    private void SetLayoutGroupActive(GameObject layoutGroup, bool active)
    {
        if (layoutGroup != null && layoutGroup.activeSelf != active)
            layoutGroup.SetActive(active);
    }

    public GameplaySettings.TaskbarLayout GetCurrentLayout()
    {
        return currentLayout;
    }

    #endregion

    public HealthBarInjurySystem GetInjurySystem() => injurySystem;

    // Add these missing methods:
    public BodyPart GetBodyPart(BodyPart.PartType partType)
    {
        if (injurySystem != null)
            return injurySystem.GetPart(partType);
        return null;
    }

    public bool IsBodyPartHealthy(BodyPart.PartType partType)
    {
        var part = GetBodyPart(partType);
        return part != null && !part.isDestroyed;
    }

    // You already have these, but make sure they're uncommented:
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
    }

    public bool IsCharacterDead()
    {
        return injurySystem != null && injurySystem.IsDead;
    }

    public float GetOverallHealthPercent()
    {
        return injurySystem != null ? injurySystem.GetOverallHealthPercent() : 1f;
    }

    // Add this property
    public bool HasInjurySystem => injurySystem != null;
}
