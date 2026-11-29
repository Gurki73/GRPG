using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Kitchen_", menuName = "Scene/Kitchen")]
public class KitchenType : ScriptableObject
{
    // Booleans to determine available features
    public bool hasFreezer;
    public bool hasTapwater;
    public bool hasEggbeater;
    public bool hasSmoker;
    public bool hasGrill;
    public bool hasOven;
    public bool hasBoiling;
    public bool hasPanFrying;
    public bool hasMortar;
    public bool hasKnifes;
    public bool hasFancyDresses;
    public bool hasDeepFryer;

    public bool hasElecticity;

    // Method to get available cooking options based on the selected features
    public ItemFoods.CookingOption[] GetCookingOptions()
    {
        List<ItemFoods.CookingOption> availableCookingOptions = new List<ItemFoods.CookingOption>();

        if (hasFreezer) availableCookingOptions.Add(ItemFoods.CookingOption.freeze);
        if (hasTapwater) availableCookingOptions.Add(ItemFoods.CookingOption.water);
        if (hasEggbeater) availableCookingOptions.Add(ItemFoods.CookingOption.stir); // Assuming 'Dress' relates to mixing
        if (hasSmoker) availableCookingOptions.Add(ItemFoods.CookingOption.smoke);
        if (hasGrill) availableCookingOptions.Add(ItemFoods.CookingOption.grill);
        if (hasOven) availableCookingOptions.Add(ItemFoods.CookingOption.bake);
        if (hasBoiling) availableCookingOptions.Add(ItemFoods.CookingOption.boil);
        if (hasPanFrying) availableCookingOptions.Add(ItemFoods.CookingOption.pan);
        if (hasMortar) availableCookingOptions.Add(ItemFoods.CookingOption.grind);
        if (hasKnifes) availableCookingOptions.Add(ItemFoods.CookingOption.cut);
        if (hasFancyDresses) availableCookingOptions.Add(ItemFoods.CookingOption.dress);
        if (hasDeepFryer) availableCookingOptions.Add(ItemFoods.CookingOption.fry);

        return availableCookingOptions.ToArray();
    }

    public bool GetElectricity()
    {
        return hasElecticity;
    }
}
