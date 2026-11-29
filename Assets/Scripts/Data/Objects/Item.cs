// ============ CORE ITEM WRAPPER ============
using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Universal item wrapper for inventory that references existing ScriptableObjects
/// This is what gets stored in inventory slots
/// </summary>
[System.Serializable]
public class Item
{
    // === CORE IDENTITY ===
    public string id; // Unique instance ID for tracking
    public ScriptableObject sourceData; // Reference to the original SO

    // === RUNTIME STATE ===
    public int quantity = 1;
    public int currentDurability;
    public bool isEquipped = false;
    public bool isTinted = false;
    public Color tintColor = Color.white;

    // === CACHED PROPERTIES (for quick access without casting) ===
    public string Name => GetName();
    public Sprite Icon => GetIcon();
    public ItemCategory Category => GetCategory();
    public int Weight => GetWeight();
    public int Volume => GetVolume();
    public int BasePrice => GetPrice();
    public int MaxDurability => GetMaxDurability();
    public bool IsPerishable => GetIsPerishable();
    public bool IsStackable => GetIsStackable();
    public int MaxStackSize => GetMaxStackSize();

    // === CONSTRUCTORS ===
    public Item(ScriptableObject source)
    {
        sourceData = source;
        id = Guid.NewGuid().ToString();
        currentDurability = GetMaxDurability();
        quantity = 1;
    }

    public Item(ScriptableObject source, int quantity) : this(source)
    {
        this.quantity = quantity;
    }

    // === PROPERTY GETTERS (Smart dispatch to appropriate SO type) ===

    private string GetName()
    {
        // Try each known type
        if (sourceData is ItemFoods food) return food.name;
        if (sourceData is ClothItem cloth) return cloth.name;
        if (sourceData is ItemTrash trash) return trash.name;
        if (sourceData is ItemFlowers flower) return flower.name;
        if (sourceData is ItemHygine hygiene) return hygiene.name;
        if (sourceData is ItemToolKitchen tool) return tool.name;
        if (sourceData is ItemSleep sleep) return sleep.name;
        if (sourceData is ItemWeapon weapon) return weapon.name;
        if (sourceData is ItemSpecial special) return special.name;
        return sourceData.name;
    }

    private Sprite GetIcon()
    {
        if (sourceData is ItemFoods food) return food.img;
        if (sourceData is ClothItem cloth) return cloth.img;
        if (sourceData is ItemTrash trash) return trash.img;
        if (sourceData is ItemFlowers flower) return flower.img;
        if (sourceData is ItemHygine hygiene) return hygiene.img;
        if (sourceData is ItemToolKitchen tool) return tool.img;
        if (sourceData is ItemSleep sleep) return sleep.img;
        if (sourceData is ItemWeapon weapon) return weapon.img;
        if (sourceData is ItemSpecial special) return null;
        return null;
    }

    private ItemCategory GetCategory()
    {
        if (sourceData is ItemFoods) return ItemCategory.Food;
        if (sourceData is ClothItem) return ItemCategory.Clothing;
        if (sourceData is ItemTrash) return ItemCategory.Trash;
        if (sourceData is ItemFlowers) return ItemCategory.Flower;
        if (sourceData is ItemHygine) return ItemCategory.Hygiene;
        if (sourceData is ItemToolKitchen) return ItemCategory.Tool;
        if (sourceData is ItemSleep) return ItemCategory.Sleep;
        if (sourceData is ItemWeapon) return ItemCategory.Weapon;
        if (sourceData is ItemSpecial) return ItemCategory.Special;
        return ItemCategory.Unknown;
    }

    private int GetWeight()
    {
        if (sourceData is ItemFoods food) return food.weight;
        if (sourceData is ClothItem cloth) return cloth.weight_gram;
        if (sourceData is ItemTrash trash) return trash.weight_gram;
        if (sourceData is ItemFlowers flower) return flower.weight;
        if (sourceData is ItemHygine hygiene) return hygiene.weight;
        if (sourceData is ItemToolKitchen tool) return tool.weight;
        if (sourceData is ItemSleep sleep) return sleep.weight;
        if (sourceData is ItemWeapon weapon) return weapon.weight;
        return 0;
    }

    private int GetVolume()
    {
        if (sourceData is ItemFoods food) return food.volume;
        if (sourceData is ClothItem cloth) return cloth.volume_ccm;
        if (sourceData is ItemTrash trash) return trash.volume_ccm;
        if (sourceData is ItemFlowers flower) return flower.volume;
        if (sourceData is ItemHygine hygiene) return hygiene.volume;
        if (sourceData is ItemToolKitchen tool) return tool.volume;
        if (sourceData is ItemSleep sleep) return sleep.volume;
        if (sourceData is ItemWeapon weapon) return weapon.volume;
        return 0;
    }

    private int GetPrice()
    {
        if (sourceData is ItemFoods food) return food.price;
        if (sourceData is ClothItem cloth) return cloth.price;
        if (sourceData is ItemTrash trash) return trash.price;
        if (sourceData is ItemFlowers flower) return flower.price;
        if (sourceData is ItemHygine hygiene) return hygiene.price;
        if (sourceData is ItemToolKitchen tool) return tool.price;
        if (sourceData is ItemSleep sleep) return sleep.price;
        if (sourceData is ItemWeapon weapon) return weapon.price;
        return 0;
    }

    private int GetMaxDurability()
    {
        if (sourceData is ItemFoods food) return food.storability;
        if (sourceData is ClothItem cloth) return cloth.defaultDurability_days;
        if (sourceData is ItemTrash) return 999; // Trash doesn't degrade
        if (sourceData is ItemFlowers flower) return flower.duarbility;
        if (sourceData is ItemHygine) return 999; // Hygiene items don't degrade
        if (sourceData is ItemToolKitchen) return 999; // Tools don't degrade
        if (sourceData is ItemSleep) return 999;
        if (sourceData is ItemWeapon) return 999;
        return 999;
    }

    private bool GetIsPerishable()
    {
        return sourceData is ItemFoods || sourceData is ItemFlowers || sourceData is ClothItem;
    }

    private bool GetIsStackable()
    {
        return sourceData is ItemFoods || sourceData is ItemTrash || sourceData is ItemHygine;
    }

    private int GetMaxStackSize()
    {
        if (sourceData is ItemFoods food) return food.unitsPerPack;
        if (sourceData is ItemHygine hygiene) return hygiene.unitsPerPack;
        return 99;
    }

    // === SPECIALIZED ACCESSORS ===

    /// <summary>Get the item as a specific type (safe casting)</summary>
    public T GetData<T>() where T : ScriptableObject
    {
        return sourceData as T;
    }

    /// <summary>Check if this item is of a specific type</summary>
    public bool Is<T>() where T : ScriptableObject
    {
        return sourceData is T;
    }

    /// <summary>Get food-specific data (returns null if not food)</summary>
    public ItemFoods AsFood() => sourceData as ItemFoods;

    /// <summary>Get clothing-specific data (returns null if not clothing)</summary>
    public ClothItem AsCloth() => sourceData as ClothItem;

    /// <summary>Get tool-specific data (returns null if not tool)</summary>
    public ItemToolKitchen AsTool() => sourceData as ItemToolKitchen;

    /// <summary>Get flower-specific data (returns null if not flower)</summary>
    public ItemFlowers AsFlower() => sourceData as ItemFlowers;

    /// <summary>Get hygiene-specific data (returns null if not hygiene)</summary>
    public ItemHygine AsHygiene() => sourceData as ItemHygine;

    /// <summary>Get sleep-specific data (returns null if not sleep)</summary>
    public ItemSleep AsSleep() => sourceData as ItemSleep;

    // === BEHAVIOR METHODS ===

    public void OnDayPass()
    {
        if (!IsPerishable) return;

        currentDurability--;

        if (currentDurability <= 0)
        {
            OnDestroyed();
        }
    }

    public void OnDestroyed()
    {
        // Could trigger events, show notifications, etc.
        Debug.Log($"Item {Name} has decayed/destroyed!");
    }

    public bool CanUse(GameState context)
    {
        if (currentDurability <= 0) return false;
        return true;
    }

    /// <summary>Use the item - specialized behavior based on type</summary>
    public void Use(GameState context)
    {
        if (!CanUse(context)) return;

        // Dispatch to appropriate use logic
        if (sourceData is ItemFoods food)
        {
            UseFood(food, context);
        }
        else if (sourceData is ClothItem cloth)
        {
            UseCloth(cloth, context);
        }
        else if (sourceData is ItemHygine hygiene)
        {
            UseHygiene(hygiene, context);
        }
        else if (sourceData is ItemToolKitchen tool)
        {
            UseTool(tool, context);
        }
        else if (sourceData is ItemFlowers flower)
        {
            UseFlower(flower, context);
        }
        else if (sourceData is ItemSleep sleep)
        {
            UseSleep(sleep, context);
        }
        else if (sourceData is ItemTrash trash)
        {
            UseTrash(trash, context);
        }

        // Consume or degrade
        if (IsStackable)
        {
            quantity--;
            if (quantity <= 0)
            {
                // Remove from inventory
                // context.Inventory.RemoveItem(this);
            }
        }
        else
        {
            currentDurability--;
            if (currentDurability <= 0)
            {
                // context.Inventory.RemoveItem(this);
            }
        }
    }

    // === SPECIALIZED USE LOGIC ===

    private void UseFood(ItemFoods food, GameState context)
    {
        // Eating or cooking
        // context.Player.ModifyHealth(food.GetNutritionScore());
    }

    private void UseCloth(ClothItem cloth, GameState context)
    {
        // Equip/unequip clothing
        isEquipped = !isEquipped;
        if (isEquipped)
        {
            // context.Player.EquipClothing(this);
            // context.Player.ModifyCharm(cloth.charmEffect);
        }
        else
        {
            // context.Player.UnequipClothing(this);
            // context.Player.ModifyCharm(-cloth.charmEffect);
        }
    }

    private void UseHygiene(ItemHygine hygiene, GameState context)
    {
        // context.Time.Advance(hygiene.timeConsumed);
        // if (hygiene.boostCharm) context.Player.ModifyCharm(1);
        // if (hygiene.boostHealth) context.Player.ModifyHealth(1);
        // if (hygiene.boostKarma) context.Player.ModifyKarma(1);
    }

    private void UseTool(ItemToolKitchen tool, GameState context)
    {
        // Tools enable cooking methods
        // context.Cooking.EnableMethod((CookingMethod)tool.cookingOption);
        if (tool.timeConsumedBonus != 0)
        {
            // context.Cooking.ModifyTimeCost(tool.timeConsumedBonus);
        }
    }

    private void UseFlower(ItemFlowers flower, GameState context)
    {
        // Flowers as gifts in social battles
        // context.SocialBattle.ApplyFlowerEffect((FlowerEffect)flower.effect_1);
        if (flower.effect_2 != ItemFlowers.Effects.none)
        {
            // context.SocialBattle.ApplyFlowerEffect((FlowerEffect)flower.effect_2);
        }
    }

    private void UseSleep(ItemSleep sleep, GameState context)
    {
        // context.Player.SleepBonus += sleep.comfort;
        // context.Time.AdvanceToNextDay();
    }

    private void UseTrash(ItemTrash trash, GameState context)
    {
        // Recycling
        // context.Player.ModifyKarma(trash.karmaEffect);
        // context.Player.ModifyMoney(trash.price / 10); // Small recycle value
    }
}

// ============ ENUMS ============
public enum ItemCategory
{
    Food,
    Clothing,
    Trash,
    Flower,
    Hygiene,
    Tool,
    Sleep,
    Weapon,
    Special,
    Unknown
}

public enum FlowerEffect
{
    None,
    ProtectionHot,
    ProtectionCold,
    ProtectionPhysical,
    ProtectionMental,
    Temperance,
    Activeness,
    Inactiveness,
    Politeness,
    Rudeness,
    Love,
    Friendship,
    Hostility,
    Charm,
    Success,
    Sleep,
    LoveConfession,
    Peace
}