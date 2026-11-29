using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Cooking : MonoBehaviour
{
    float hor;
    float vert;
    bool select;
    private int currentStartValue = 0;

    private int itemCount = 0;
    private int perfectMatchScore = 2;
    private int replaceableMatchScore = 2;
    private int subcategoryMatchScore = 1;
    private int categoryMatchScore = 1;
    private int colorMatchScore = 1;
    private int cookingOptionMatchScore = 2;
    private int regionBonus = 2;
    private int neccesarryMatchScore = 3;

    public int LimitStar05 = 10;
    public int LimitStar10 = 20;
    public int LimitStar15 = 30;
    public int LimitStar20 = 40;
    public int LimitStar25 = 50;
    public int LimitStar30 = 60;


    public bool isKitchen = true;

    public bool test = true;
    public GameObject[] Results;
    public GameObject KitchenInventory;
    public GameObject[] KitchenSlots;
    public GameObject[] InventorySlots;
    public GameObject[] InventorySteps;
    public GameObject[] BagPacks;
    public GameObject testTank;

    public GameObject[] CookingOptions;

    public ItemFoods.CookingOption currentOption;
    public GameObject ShoulderButtons;

    private bool listenToInput = true;

    private ItemFoods[] allItems;
    private List<ItemFoods> selectedItems = new List<ItemFoods>();

    private int[,] slotMatrix = new int[6, 13];

    private ItemFoods[] results = new ItemFoods[5];

    private bool[] CookingActions = new bool[13];

    private ItemFoods[] allDishes;
    private ItemFoods[] allIntermedias;

    private Dictionary<ItemFoods, Vector3Int> possibleDishes;
    private Dictionary<ItemFoods, Vector3Int> possibleIntermediates;

    private Vector2Int cursorPosition;
    private Vector2Int defaultCursorPosition = new Vector2Int(3, 3);
    private Vector2Int[] fillOrder = new Vector2Int[24]
    {
        new Vector2Int( 3, 3), new Vector2Int( 3, 4), new Vector2Int ( 3, 6), new Vector2Int( 3, 7),
        new Vector2Int( 4, 3), new Vector2Int( 4, 4), new Vector2Int ( 4, 6), new Vector2Int( 4, 7),
        new Vector2Int( 2, 3), new Vector2Int( 2, 4), new Vector2Int ( 2, 6), new Vector2Int( 2, 7),
        new Vector2Int( 5, 3), new Vector2Int( 5, 4), new Vector2Int ( 5, 6), new Vector2Int( 5, 7),

        new Vector2Int( 2, 9), new Vector2Int( 3, 9), new Vector2Int ( 4, 9), new Vector2Int( 5, 9),
        new Vector2Int( 2, 0), new Vector2Int( 3, 0), new Vector2Int ( 4, 0), new Vector2Int( 5, 0)
    };

    void Start()
    {
        allDishes = Food.GetDishes();
        allIntermedias = Food.GetIntermedias();

        clearResults();
        hideOptions();
        if (test)
        {
            allItems = randomizeInventory();
            randomiceCookingOptions();
        }
        hideResults();
        refreshInventory();
        cursorPosition = defaultCursorPosition;
        toggleCursor();
    }
    private void UpdateItemOpacity(GameObject uiElement, float alpha)
    {
        if (uiElement != null)
        {
            Image imageComponent = uiElement.GetComponent<Image>();

            if (imageComponent != null)
            {
                imageComponent.color = new Color(1f, 1f, 1f, alpha);
            }
            else
            {
                Debug.LogWarning("Image component not found on the item.");
            }
        }
        else
        {
            Debug.LogWarning("GameObject is null.");
        }
    }


    private void checkForMatches()
    {
        clearResults();
        // Debug.Log("check for matches Gate ==> select: " + selectedItems.Count + "  Option: "  + currentOption );
        int MinimumItemsWithCookingOption = 1;
        int MinimumItemsWithoutCookingOption = 3;

        if (!((selectedItems.Count >= MinimumItemsWithCookingOption && currentOption != ItemFoods.CookingOption.none) || selectedItems.Count >= MinimumItemsWithoutCookingOption))
        {
            return;
        }
        List<ItemFoods> itemsToCheck = new List<ItemFoods>();

        foreach (ItemFoods item in selectedItems)
        {
            itemsToCheck.Add(item.Replace());
        }


        foreach (ItemFoods dish in allDishes)
        {
            Vector3Int rank = CalculateMatchRank(dish);
            if (rank.x > 1)
            {
                possibleDishes.Add(dish, rank);
            }
        }
        foreach (ItemFoods intermediate in allIntermedias)
        {
            Vector3Int rank = CalculateMatchRank(intermediate);
            if (rank.x > 1)
            {
                possibleIntermediates.Add(intermediate, rank);
            }
        }
        Dictionary<ItemFoods, Vector3Int> topDishes = GetTopRanks(possibleDishes, 3);
        Dictionary<ItemFoods, Vector3Int> topIntermediates = GetTopRanks(possibleIntermediates, 2);
        // results = topDishes.Concat(topIntermediates).ToArray();
        showPossibleDishes(topDishes, topIntermediates);

    }
    private void showPossibleDishes(Dictionary<ItemFoods, Vector3Int> dishes, Dictionary<ItemFoods, Vector3Int> intermedias)
    {
        hideResults();
        int counter = 0;

        foreach (var dishEntry in dishes)
        {
            Debug.Log(" show possible dishes :" + counter);
            if (counter > 4) { break; }
            Results[counter].SetActive(true);
            Image imageComponent = Results[counter].transform.Find("Image").GetComponent<Image>();
            Image posImage = dishEntry.Key.GetImage();
            showPic(imageComponent, posImage);
            showStares(Results[counter], calculateStars(dishEntry.Value.x));
            showRankTest(Results[counter], dishEntry.Value);
            counter++;
        }

        foreach (var interEntry in intermedias)
        {
            if (counter > 4) { break; }
            Results[counter].SetActive(true);
            Image imageComponent = Results[counter].transform.Find("Image").GetComponent<Image>();
            Image posImage = interEntry.Key.GetImage();
            showPic(imageComponent, posImage);
            showStares(Results[counter], calculateStars(interEntry.Value.x));
            showRankTest(Results[counter], interEntry.Value);
            counter++;
        }
    }
    private void showRankTest(GameObject g, Vector3Int rank)
    {
        if (g != null)
        {
            Transform textTransform = g.transform.Find("Rank");
            if (textTransform != null)
            {
                Text text = textTransform.GetComponent<Text>();
                if (text != null)
                {
                    text.gameObject.SetActive(true);
                    text.text = rank.x + "  " + rank.y + "/" + rank.z;
                }
                else
                {
                    Debug.LogError("Text component not found on the text display.");
                }
            }
            else
            {
                Debug.LogError("No text display found :-( in test ranking");
            }
        }
    }

    private int calculateStars(int rank)
    {
        if (rank > LimitStar30) { return 6; Debug.Log(" rank 6"); }
        if (rank > LimitStar25) { return 5; Debug.Log(" rank 5"); }
        if (rank > LimitStar20) { return 4; Debug.Log(" rank 4"); }
        if (rank > LimitStar15) { return 3; Debug.Log(" rank 3"); }
        if (rank > LimitStar10) { return 2; Debug.Log(" rank 2"); }
        if (rank > LimitStar05) { return 1; Debug.Log(" rank 1"); }

        return -1;
    }

    private void showPic(Image imageComponent, Image pic)
    {

        if (imageComponent == null)
        {
            Debug.LogError(" no Image component found for cooking results");
        }
        imageComponent.gameObject.SetActive(true);

        if (pic == null)
        {
            Debug.LogError(" no Image returned from FoodItem in cooking results");
        }
        imageComponent.sprite = pic.sprite;
    }
    private Dictionary<ItemFoods, Vector3Int> GetTopRanks(Dictionary<ItemFoods, Vector3Int> dictionary, int count)
    {
        Dictionary<ItemFoods, Vector3Int> topRanks = new Dictionary<ItemFoods, Vector3Int>();

        var sortedEntries = dictionary.OrderByDescending(entry => entry.Value.x);
        var topFiveEntries = sortedEntries.Take(count);

        foreach (var entry in topFiveEntries)
        {
            if (!topRanks.ContainsKey(entry.Key))
            {
                topRanks.Add(entry.Key, entry.Value);
            }
            else
            {
                Debug.LogError(" Double entry in cooking ranks");
            }
        }

        return topRanks;
    }


    private void clearResults()
    {
        possibleDishes = new Dictionary<ItemFoods, Vector3Int>();
        possibleIntermediates = new Dictionary<ItemFoods, Vector3Int>();
    }

    private Vector3Int CalculateMatchRank(ItemFoods recipe)
    {

        // match cooking options
        Vector3Int matchRank = new Vector3Int();
        matchRank.z += cookingOptionMatchScore;
        if (recipe.checKOptions(currentOption) && currentOption != ItemFoods.CookingOption.none)
        {
            matchRank.y += cookingOptionMatchScore;
        }


        List<ItemFoods.myColor> palete = new List<ItemFoods.myColor>();
        List<MatchInfo> potentialMatches = new List<MatchInfo>();
        int colorsToMatch = Mathf.Min(recipe.getColorCount(), 3);
        matchRank.z += colorsToMatch * colorMatchScore;
        matchRank.x = recipe.getIngredidentCount();
        matchRank.z += recipe.getIngredidentCount() * (perfectMatchScore + categoryMatchScore + subcategoryMatchScore);

        foreach (ItemFoods si in selectedItems)
        {

            // match colors            
            foreach (ItemFoods.myColor col in si.foodColors)
            {
                if (!palete.Contains(col))
                {
                    if (recipe.checkColor(col) && col != ItemFoods.myColor.none)
                    {
                        palete.Add(col);
                        matchRank.y += colorMatchScore;
                    }
                }
            }
            MatchInfo matchInfo = new MatchInfo
            {
                SelectedItem = si,
                MatchRank = 0
            };

            foreach (ItemFoods ingredient in recipe.Ingredients)
            {
                if (ingredient == null) { continue; }

                if (ingredient.Neccesary != null)
                {
                    if (ingredient.Neccesary == si)
                    {
                        matchInfo.MatchRank += neccesarryMatchScore;
                    }
                    else
                    {
                        matchInfo.MatchRank -= 500;
                    }
                }

                if (ingredient.name == si.name)
                {
                    matchInfo.MatchRank += perfectMatchScore;
                }
                if (ingredient.Type == si.Type)
                {
                    matchInfo.MatchRank += subcategoryMatchScore;
                }
                if (CategoryExtensions.GetCategoryGroupByCategory(ingredient.Type) == CategoryExtensions.GetCategoryGroupByCategory(si.Type))
                {
                    matchInfo.MatchRank += categoryMatchScore;
                    if (recipe.isCompund)
                    {
                        matchInfo.MatchRank -= 100;
                    }

                }
            }
            potentialMatches.Add(matchInfo);
        }
        potentialMatches.Sort((a, b) => b.MatchRank.CompareTo(a.MatchRank));
        List<MatchInfo> selectedMatches = potentialMatches.Take(recipe.getIngredidentCount()).ToList();

        foreach (MatchInfo match in selectedMatches)
        {
            matchRank.y += match.MatchRank;
        }

        matchRank.x = RankDish(matchRank.y, matchRank.z);
        if (matchRank.x > 0)
        {
            Debug.Log(recipe.name + "  calculated match rank = " + matchRank.x);
        }
        return matchRank;
    }
    private int RankDish(int matchedScore, int possibleScore)
    {
        if (possibleScore < 1) { return 0; }

        int ratio = (100 * matchedScore) / possibleScore;

        return ratio;
    }

    private void refreshInventory()
    {
        hideAll();
        scaleInventory();
        resetMatrix();
        fillInventory();
        fillCookingOtions();
    }

    public void hideResults()
    {
        foreach (GameObject r in Results)
        {
            Transform highlight = r.transform.Find("Higlight");
            Transform focus = r.transform.Find("Focus");
            Transform image = r.transform.Find("Image");
            Transform stars = r.transform.Find("Stars");
            Transform TextRank = r.transform.Find("Rank");
            Transform intermediate = r.transform.Find("Intermediate");
            Transform unknown = r.transform.Find("Unknown");
            Transform bagpack = r.transform.Find("Bagpack1");
            Transform earnings = r.transform.Find("Earnings");

            if (TextRank != null)
            {
                TextRank.gameObject.SetActive(test);
            }
            else
            {
                Debug.LogError(" no textfield attached to result " + r.name);
            }
            unknown.gameObject.SetActive(false);
            focus.gameObject.SetActive(false);
            image.gameObject.SetActive(false);
            stars.gameObject.SetActive(false);

            intermediate.gameObject.SetActive(false);
            highlight.gameObject.SetActive(false);
            earnings.gameObject.SetActive(false);
            bagpack.gameObject.SetActive(false);

            r.SetActive(false);
        }
    }

    public void showStares(GameObject result, int rank)
    {
        Transform starContainer = result.transform.Find("Stars");
        starContainer.gameObject.SetActive(true);
        Transform[,] stars = new Transform[3, 3];

        for (int i = 0; i < 3; i++)
        {
            Transform currentStar = starContainer.Find("Star" + (i + 1));
            stars[i, 0] = currentStar.Find("empty");
            stars[i, 1] = currentStar.Find("half");
            stars[i, 2] = currentStar.Find("full");
        }

        foreach (Transform t in stars)
        {
            t.gameObject.SetActive(false);
        }
        if (rank < 0) { return; }
        switch (rank)
        {
            case 0:
                stars[0, 0].gameObject.SetActive(true);
                stars[1, 0].gameObject.SetActive(true);
                stars[2, 0].gameObject.SetActive(true);
                break;
            case 1:
                stars[0, 1].gameObject.SetActive(true);
                stars[1, 0].gameObject.SetActive(true);
                stars[2, 0].gameObject.SetActive(true);
                break;
            case 2:
                stars[0, 2].gameObject.SetActive(true);
                stars[1, 0].gameObject.SetActive(true);
                stars[2, 0].gameObject.SetActive(true);
                break;
            case 3:
                stars[0, 2].gameObject.SetActive(true);
                stars[1, 1].gameObject.SetActive(true);
                stars[2, 0].gameObject.SetActive(true);
                break;
            case 4:
                stars[0, 2].gameObject.SetActive(true);
                stars[1, 2].gameObject.SetActive(true);
                stars[2, 0].gameObject.SetActive(true);
                break;
            case 5:
                stars[0, 2].gameObject.SetActive(true);
                stars[1, 2].gameObject.SetActive(true);
                stars[2, 1].gameObject.SetActive(true);
                break;
            case 6:
                stars[0, 2].gameObject.SetActive(true);
                stars[1, 2].gameObject.SetActive(true);
                stars[2, 2].gameObject.SetActive(true);
                break;
            default:
                Debug.LogError("Invalid rank");
                break;
        }
    }

    void Update()
    {
        if (listenToInput)
        {
            hor = Input.GetAxis("Horizontal");
            vert = Input.GetAxis("Vertical");
            select = (Input.GetButton("Jump"));
            if (select)
            {
                StartCoroutine(ChangeBoolWithDelay());
                if (cursorPosition.x == 1)
                {
                    hideOptions();
                    fillCookingOtions();
                }
                toggleHighlight();
            }

            if (Input.GetButtonDown("R1"))
            {
                shiftInventoryLeft();
            }
            if (Input.GetButtonDown("L1"))
            {
                shiftInventoryRight();
            }
            if (Mathf.Ceil(hor) > 0f)
            {
                StartCoroutine(ChangeBoolWithDelay());
                moveRight();
            }
            if (Mathf.Floor(hor) < 0f)
            {
                StartCoroutine(ChangeBoolWithDelay());
                moveLeft();
            }
            if (Mathf.Ceil(vert) > 0f)
            {
                StartCoroutine(ChangeBoolWithDelay());
                moveUp();
            }
            if (Mathf.Floor(vert) < 0f)
            {
                StartCoroutine(ChangeBoolWithDelay());
                moveDown();
            }
        }
    }
    private void shiftInventoryRight()
    {
        currentStartValue += 4;
        if (currentStartValue > allItems.Length - 24)
        {
            currentStartValue = 0;
        }
        refreshInventory();
        fillInventory();
        toggleCursor();
    }

    private void shiftInventoryLeft()
    {
        currentStartValue -= 4;
        if (currentStartValue < 0)
        {
            currentStartValue = allItems.Length - 25;
        }
        refreshInventory();
        fillInventory();
        toggleCursor();
    }
    private void moveRight()
    {
        int steps = 13 - cursorPosition.y;
        for (int i = 1; i < steps; i++)
        {
            if (slotMatrix[cursorPosition.x, cursorPosition.y + i] > -1)
            {
                toggleCursor();
                cursorPosition.Set(cursorPosition.x, cursorPosition.y + i);
                toggleCursor();
                return;
            }
        }
    }
    private void moveLeft()
    {
        int steps = cursorPosition.y;
        for (int i = 1; i <= steps; i++)
        {
            if (slotMatrix[cursorPosition.x, cursorPosition.y - i] > -1)
            {
                toggleCursor();
                cursorPosition.Set(cursorPosition.x, cursorPosition.y - i);
                toggleCursor();
                return;
            }
        }
    }
    private void moveUp()
    {
        int steps = cursorPosition.x;
        for (int i = 1; i < steps; i++)
        {
            // Debug.Log("x:" + cursorPosition.x + "  y:" + cursorPosition.y + "  res:" + results.Length);
            if (cursorPosition.x == 2 && results.Length > 0)
            {
                toggleCursor();
                cursorPosition.Set(0, 6);
                handleResultSelection();
                return;
            }
            if (slotMatrix[cursorPosition.x - i, cursorPosition.y] > -1)
            {
                toggleCursor();
                cursorPosition.Set(cursorPosition.x - i, cursorPosition.y);
                toggleCursor();
                return;
            }
            if (cursorPosition.y > 0)
            {
                if (slotMatrix[cursorPosition.x - i, cursorPosition.y - 1] > -1)
                {
                    toggleCursor();
                    cursorPosition.Set(cursorPosition.x - i, cursorPosition.y - 1);
                    toggleCursor();
                    return;
                }
            }
            if (cursorPosition.y < 13)
            {
                if (slotMatrix[cursorPosition.x - i, cursorPosition.y + 1] > -1)
                {
                    toggleCursor();
                    cursorPosition.Set(cursorPosition.x - i, cursorPosition.y + 1);
                    toggleCursor();
                    return;
                }
            }
        }
    }

    private void moveDown()
    {
        if (selectedItems.Count < 7 && selectedItems.Count < allItems.Length)
        {
            int steps = 6 - cursorPosition.x;
            for (int i = 1; i < steps; i++)
            {
                if (slotMatrix[cursorPosition.x + i, cursorPosition.y] > -1)
                {
                    toggleCursor();
                    cursorPosition.Set(cursorPosition.x + i, cursorPosition.y);
                    toggleCursor();
                    return;
                }
                if (cursorPosition.y > 0)
                {
                    if (slotMatrix[cursorPosition.x + i, cursorPosition.y - 1] > -1)
                    {
                        toggleCursor();
                        cursorPosition.Set(cursorPosition.x + i, cursorPosition.y - 1);
                        toggleCursor();
                        return;
                    }
                }
                if (cursorPosition.y < 13)
                {
                    if (slotMatrix[cursorPosition.x + i, cursorPosition.y + 1] > -1)
                    {
                        toggleCursor();
                        cursorPosition.Set(cursorPosition.x + i, cursorPosition.y + 1);
                        toggleCursor();
                        return;
                    }
                }
            }
        }
        else
        {
            handleDisabledHighlight();
        }
    }
    private void toggleHighlight()
    {
        GameObject slot = GetButtonByPosition(cursorPosition);

        if (slot == null)
        {
            Debug.LogWarning("Invalid slot for highlight position.");
            return;
        }

        Transform highlightTransform = slot.transform.Find("Higlight");
        int itemIndex = slotMatrix[cursorPosition.x, cursorPosition.y];
        ItemFoods selectedItem = null;
        bool canToggleHighlight = selectedItems.Count < 7 && selectedItems.Count < allItems.Length;
        bool isActive = highlightTransform.gameObject.activeSelf;
        if (cursorPosition.x == 1)
        {
            AnimateButton animateButtonScript = slot.GetComponent<AnimateButton>();

            if (animateButtonScript != null)
            {
                animateButtonScript.PlayAnimation();
            }
            else
            {
                Debug.LogError("AnimateButton script not found on the GameObject.");
            }
        }

        if (cursorPosition.x > 1)
        {
            selectedItem = allItems[itemIndex];
            // AudioManager.PlayActivate();
        }
        handleSelectedItem(selectedItem, isActive);

        if (highlightTransform == null)
        {
            Debug.LogWarning("Highlight child object not found in the slot.");
            return;
        }

        if (canToggleHighlight)
        {
            highlightTransform.gameObject.SetActive(!isActive);
            handleCursorActions(isActive);
        }
        else
        {
            handleDisabledHighlight();
        }
        handleSelectedItemsCount();
    }

    private void handleSelectedItem(ItemFoods selectedItem, bool isActive)
    {
        if (!isActive && cursorPosition.x > 1)
        {
            selectedItems.Add(selectedItem);
        }
        else
        {
            this.selectedItems.Remove(selectedItem);
        }
        hideResults();
        checkForMatches();
    }

    private void handleCursorActions(bool isActive)
    {
        if (!isActive)
        {
            switch (cursorPosition.x)
            {
                case 1:
                    handleCookingOptions();
                    break;
                case 0:
                    handleResultSelection();
                    break;
            }
        }
    }

    private void handleDisabledHighlight()
    {
        //  AudioManager.PlayForbidden();
    }

    private void handleSelectedItemsCount()
    {
        if (selectedItems.Count >= 7 || selectedItems.Count >= allItems.Length)
        {
            toggleCursor();
            cursorPosition.Set(1, 0);
            moveRight();
            toggleCursor();
        }
    }

    private void handleCookingOptions()
    {
        // AudioManager.PlayCookingSound(cursorPosition.y);
        switch (cursorPosition.y)
        {
            case 0:
                currentOption = ItemFoods.CookingOption.freeze;
                break;
            case 1:
                currentOption = ItemFoods.CookingOption.water;
                break;
            case 2:
                currentOption = ItemFoods.CookingOption.dress;
                break;
            case 3:
                currentOption = ItemFoods.CookingOption.stir;
                break;
            case 4:
                currentOption = ItemFoods.CookingOption.cut;
                break;
            case 5:
                currentOption = ItemFoods.CookingOption.grind;
                break;
            case 6:
                currentOption = ItemFoods.CookingOption.mix;
                break;
            case 7:
                currentOption = ItemFoods.CookingOption.smoke;
                break;
            case 8:
                currentOption = ItemFoods.CookingOption.boil;
                break;
            case 9:
                currentOption = ItemFoods.CookingOption.pan;
                break;
            case 10:
                currentOption = ItemFoods.CookingOption.bake;
                break;
            case 11:
                currentOption = ItemFoods.CookingOption.grill;
                break;
            case 12:
                currentOption = ItemFoods.CookingOption.fry;
                break;
        }

        checkForMatches();
    }

    private void handleResultSelection()
    {
        foreach (GameObject go in Results)
        {
            go.transform.Find("Focus").gameObject.SetActive(false);
            go.transform.Find("Highlight").gameObject.SetActive(false);
            go.transform.Find("Earnings").gameObject.SetActive(false);
            go.transform.Find("Backpack1").gameObject.SetActive(false);
            go.transform.Find("Focus").gameObject.SetActive(false);
        }

        GameObject myResult = Results[0];
        ItemFoods selectedResult = results[0];

        if (cursorPosition.y > 2 && cursorPosition.y < 5)
        {
            myResult = Results[1];
            selectedResult = results[1];
        }
        if (cursorPosition.y > 7 && cursorPosition.y < 10)
        {
            myResult = Results[2];
            selectedResult = results[2];
        }
        if (cursorPosition.y < 2)
        {
            myResult = Results[3];
            selectedResult = results[3];
        }
        if (cursorPosition.y > 9)
        {
            myResult = Results[4];
            selectedResult = results[4];
        }

        myResult.transform.Find("Focus").gameObject.SetActive(true);
        myResult.transform.Find("Earnings").gameObject.SetActive(!selectedResult.isCompund);
        myResult.transform.Find("Bagpack1").gameObject.SetActive(selectedResult.isCompund);
    }

    private void toggleCursor()
    {
        GameObject slot = GetButtonByPosition(cursorPosition);
        if (slot != null)
        {
            Transform focusTransform = slot.transform.Find("Focus");
            if (focusTransform != null)
            {
                // AudioManager.PlayMoveCursor();
                focusTransform.gameObject.SetActive(!focusTransform.gameObject.activeSelf);
            }
            else
            {
                Debug.LogWarning("Focus child object not found in the slot.");
            }
        }
        else
        {
            Debug.LogWarning("Invalid slot for cursor position.");
        }
    }

    private void fillCookingOtions()
    {
        for (int i = 0; i < 13; i++)
        {
            CookingOptions[i].transform.Find("Image").gameObject.SetActive(CookingActions[i]);
            if (CookingActions[i])
            {
                slotMatrix[1, i] = 100 + i;
            }
            else
            {
                slotMatrix[1, i] = -1;
            }
        }
    }
    private void randomiceCookingOptions()
    {
        int randy = UnityEngine.Random.Range(4, 13);
        for (int i = 0; i < randy; i++)
        {
            int o = UnityEngine.Random.Range(0, 12);
            if (!CookingActions[o])
            {
                CookingActions[o] = true;
                CookingOptions[i].SetActive(true);
                CookingOptions[i].transform.Find("Image").gameObject.SetActive(true);
            }
            else
            {
                i--;
            }
        }
    }
    private void hideOptions()
    {
        foreach (GameObject o in CookingOptions)
        {
            o.transform.Find("Image").gameObject.SetActive(false);
            o.transform.Find("Higlight").gameObject.SetActive(false);
            o.transform.Find("Focus").gameObject.SetActive(false);
        }
    }
    private void resetMatrix()
    {
        int rows = slotMatrix.GetLength(0);
        int cols = slotMatrix.GetLength(1);

        for (int i = 2; i < rows; i++)
        {
            for (int j = 0; j < cols - 2; j++)
            {
                slotMatrix[i, j] = -1;
            }
        }
    }
    private void fillInventory()
    {
        int counter = 0;
        Image imageComponent;
        GameObject currentSlot;
        foreach (ItemFoods item in allItems)
        {
            if (counter >= currentStartValue && counter < currentStartValue + 24)
            {
                Vector2Int slotPosition = fillOrder[counter - currentStartValue];
                slotMatrix[slotPosition.x, slotPosition.y] = counter;
                currentSlot = InventorySlots[counter - currentStartValue];
                currentSlot.transform.Find("Image").gameObject.SetActive(true);
                currentSlot.transform.Find("Higlight").gameObject.SetActive(selectedItems.Contains(item));
                currentSlot.transform.Find("Counter").gameObject.SetActive(selectedItems.Contains(item));
                imageComponent = currentSlot.transform.Find("Image").GetComponent<Image>();
                imageComponent.sprite = item.img;

                currentSlot.SetActive(true);
            }
            counter++;
            if (counter > allItems.Length)
            {
                counter = 0;
            }
        }
    }

    private ItemFoods[] randomizeInventory()
    {
        itemCount = UnityEngine.Random.Range(3, 47);
        ItemFoods[] randomItems = new ItemFoods[itemCount];
        randomItems = Food.GetIngredients(itemCount);

        return randomItems;
    }

    private void scaleInventory()
    {
        if (itemCount > 0)
        {
            BagPacks[0].SetActive(true);
            InventorySteps[0].SetActive(true);
            defaultCursorPosition.Set(3, 3);
        }
        if (itemCount > 4)
        {
            InventorySteps[1].SetActive(true);
        }
        if (itemCount > 8)
        {
            BagPacks[0].SetActive(false);
            BagPacks[1].SetActive(true);
            InventorySteps[2].SetActive(true);
            defaultCursorPosition.Set(2, 3);
        }
        if (itemCount > 12)
        {
            InventorySteps[3].SetActive(true);
        }
        if (itemCount > 16)
        {
            InventorySteps[4].SetActive(true);
        }
        if (itemCount > 20)
        {
            BagPacks[0].SetActive(false);
            BagPacks[1].SetActive(false);
            BagPacks[2].SetActive(true);
            InventorySteps[5].SetActive(true);
            defaultCursorPosition.Set(2, 0);
        }
        if (itemCount > 24)
        {
            ShoulderButtons.SetActive(true);
        }
    }

    private void hideAll()
    {
        foreach (GameObject o in BagPacks)
        {
            o.SetActive(false);
        }
        foreach (GameObject o in InventorySlots)
        {
            foreach (Transform child in o.transform)
            {
                child.gameObject.SetActive(false);
            }
            o.SetActive(false);
        }
        foreach (GameObject o in KitchenSlots)
        {
            foreach (Transform child in o.transform)
            {
                child.gameObject.SetActive(false);
            }
            o.SetActive(false);
        }
        foreach (GameObject o in InventorySteps)
        {
            o.SetActive(false);
        }
        ShoulderButtons.SetActive(false);
        KitchenInventory.SetActive(false);
    }

    private GameObject GetButtonByPosition(Vector2Int vec)
    {
        int row = vec.x;
        int col = vec.y;

        switch (row)
        {
            case 0:
                switch (col)
                {
                    case 1: return Results[0];
                    case 3: return Results[1];
                    case 6: return Results[2];
                    case 8: return Results[3];
                    case 11: return Results[4];
                }
                break;
            case 1:
                switch (col)
                {
                    case 0: return CookingOptions[0];
                    case 1: return CookingOptions[1];
                    case 2: return CookingOptions[2];
                    case 3: return CookingOptions[3];
                    case 4: return CookingOptions[4];
                    case 5: return CookingOptions[5];
                    case 9: return CookingOptions[9];
                    case 6: return CookingOptions[6];
                    case 7: return CookingOptions[7];
                    case 8: return CookingOptions[8];
                    case 10: return CookingOptions[10];
                    case 11: return CookingOptions[11];
                    case 12: return CookingOptions[12];
                }
                break;

            case 2:
                switch (col)
                {
                    case 0: return InventorySlots[20];
                    case 3: return InventorySlots[8];
                    case 4: return InventorySlots[9];
                    case 6: return InventorySlots[10];
                    case 7: return InventorySlots[11];
                    case 9: return InventorySlots[16];
                    case 11: return KitchenSlots[0];
                }
                break;
            case 3:
                switch (col)
                {
                    case 0: return InventorySlots[21];
                    case 3: return InventorySlots[0];
                    case 4: return InventorySlots[1];
                    case 6: return InventorySlots[2];
                    case 7: return InventorySlots[3];
                    case 9: return InventorySlots[17];
                    case 11: return KitchenSlots[1];
                }
                break;
            case 4:
                switch (col)
                {
                    case 0: return InventorySlots[22];
                    case 3: return InventorySlots[4];
                    case 4: return InventorySlots[5];
                    case 6: return InventorySlots[6];
                    case 7: return InventorySlots[7];
                    case 9: return InventorySlots[18];
                    case 11: return KitchenSlots[2];
                }
                break;
            case 5:
                switch (col)
                {
                    case 0: return InventorySlots[23];
                    case 3: return InventorySlots[12];
                    case 4: return InventorySlots[13];
                    case 6: return InventorySlots[14];
                    case 7: return InventorySlots[15];
                    case 9: return InventorySlots[19];
                    case 11: return KitchenSlots[3];
                }
                break;
            default:
                break;
        }
        return InventorySlots[0];
    }
    IEnumerator ChangeBoolWithDelay()
    {
        listenToInput = false;
        yield return new WaitForSeconds(0.3f);
        listenToInput = true;
    }
}

public class MatchInfo
{
    public ItemFoods SelectedItem { get; set; }
    public int MatchRank { get; set; }
}
