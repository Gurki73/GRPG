using System.Collections.Generic;
using UnityEngine;

public class VPManager : MonoBehaviour
{
    public static VPManager Instance { get; private set; }

    public Dictionary<string, int> CurrentVP { get; private set; }
    public Dictionary<string, int> PossibleVP { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        InitializeVPs();
        LoadScriptableObjects();
    }

    private void InitializeVPs()
    {
        CurrentVP = new Dictionary<string, int>();
        PossibleVP = new Dictionary<string, int>();

        InitializeCategories(CurrentVP);
        InitializeCategories(PossibleVP);
    }

    private void InitializeCategories(Dictionary<string, int> vpDict)
    {
        vpDict["Explore_Africa"] = 0;
        vpDict["Explore_Europe"] = 0;
        vpDict["Explore_SouthAmerica"] = 0;
        vpDict["Explore_Asia"] = 0;
        vpDict["Explore_NorthAmerica"] = 0;
        vpDict["Explore_Oceania"] = 0;

        vpDict["Cooking_Breakfast"] = 0;
        vpDict["Cooking_FastFood"] = 0;
        vpDict["Cooking_Soups"] = 0;
        vpDict["Cooking_Stews"] = 0;
        vpDict["Cooking_Mystery"] = 0;
        vpDict["Cooking_Dessert"] = 0;
        
        vpDict["Skills_Action"] = 0;
        vpDict["Skills_ActiveBuff"] = 0;
        vpDict["Skills_PassiveBuff"] = 0;
        vpDict["Skills_Talk"] = 0;
    }

    private void LoadScriptableObjects()
    {
        // Load and categorize scriptable objects
        LoadCountries();
        LoadDishes();
        LoadSkills();
    }

    private void LoadCountries()
    {
        Location[] locations = Resources.LoadAll<Location>("ScriptableObjects/Locations");
    }

    private void LoadDishes()
    {
        ItemFoods[] dishes = Resources.LoadAll<ItemFoods>("ScriptableObjects/Foods");

        foreach (var dish in dishes)
        {
            string categoryGroup = CategoryExtensions.GetCategoryGroupByCategory(dish.Type);
            string cookingCategory = "Cooking_" + categoryGroup;
            PossibleVP[cookingCategory] += 1;
        }
    }

    private void LoadSkills()
    {
        Skill[] skills = Resources.LoadAll<Skill>("ScriptableObjects/Skills");

        foreach (var skill in skills)
        {
            string skillCategory = "Skills_" + skill.Type.ToString();
            PossibleVP[skillCategory] += 1;
        }
    }

    public void UpdateVP(string category, int amount)
    {
        if (CurrentVP.ContainsKey(category))
        {
            CurrentVP[category] += amount;
            // Trigger UI update if needed
        }
    }

    public void ValidateScriptableObjects()
    {
        Location[] locations = Resources.LoadAll<Location>("ScriptableObjects/Locations");
        Dictionary<Location, bool> nationalDishes = new Dictionary<Location, bool>();

        foreach (var location in locations)
        {
            
        }

        // Add additional checks as needed
    }

}
