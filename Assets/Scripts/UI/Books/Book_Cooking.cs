using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;


[Serializable]
public class Book_Cooking : MonoBehaviour
{
    public GameObject cover;
    public GameObject turnPageLeft;
    public GameObject turnDish;
    public GameObject turnNation;
    public Transform turnStars;
    public GameObject leftPage;
    public GameObject nationFlag;
    public GameObject dishImage;
    public Transform stars;
    public GameObject rightPage;
    public GameObject neccesarryItem;
    public GameObject[] items;
    public GameObject turnPageRight;
    public GameObject turnNeccesarryItem;
    public GameObject[] nextItems;
    public Sprite[] coverAllTitles;
    public Sprite[] chapterIcons;
    private Book[] books;
    public GameObject TitleIcon;
    private GameObject[] bookmarksLeft;
    private GameObject[] bookmarksRight;
    private GameObject[] bookmarksPrevious;
    private GameObject[] bookmarksNext;

    private int bookmarkCount = 6;
    private int currentBookIndex = 0;
    private int currentChapterIndex = 0;
    private int currentPageIndex = -1;

    private bool test = true;

    public ItemFoods[] testDishes;

    [Serializable]
    private class Chapter
    {
        public List<ItemFoods> dishes;
        public Sprite icon;

        public Chapter(Sprite icon)
        {
            this.dishes = new List<ItemFoods>();
            this.icon = icon;
        }
    }

    [Serializable]
    private class Book
    {
        public Sprite title;
        public Chapter[] chapters;

        public Book(Sprite title, Chapter[] chapters)
        {
            this.title = title;
            this.chapters = chapters;
        }
    }

    void Start()
    {
        books = new Book[coverAllTitles.Length];
        for (int i = 0; i < coverAllTitles.Length; i++)
        {
            Chapter[] chapters = new Chapter[chapterIcons.Length];
            for (int j = 0; j < chapterIcons.Length; j++)
            {
                chapters[j] = new Chapter(chapterIcons[j]);
            }
            books[i] = new Book(coverAllTitles[i], chapters);
        }

        SetCover(currentBookIndex);
        SetChapter();

        if (test)
        {
            foreach (ItemFoods dish in testDishes)
            {
                SortDish(dish);
            }
        }
        ShowCover(0);
    }
    private void ShowCover(int bookNumber)
    {
        SetCover(bookNumber);
        currentChapterIndex = 0;
        currentPageIndex = -1;
        ShowBookMarks();
        ShowPages();

    }
    void Update()
    {
        if (test)
        {
            if (Input.GetKeyDown(KeyCode.Z)) SetupTurnForward(1);
            if (Input.GetKeyDown(KeyCode.T)) SetupTurnBackward(0.5f, 1);
            if (Input.GetKeyDown(KeyCode.H)) SetUpChapterForward();
            if (Input.GetKeyDown(KeyCode.G)) SetUpChapterBackward();
        }
    }

    private void SetupTurnBackward( float time, int turns)
    {
        Book book = books[currentBookIndex];
        Chapter chapter = book.chapters[currentChapterIndex];

        if (currentChapterIndex == 0 && currentPageIndex == 0) return;

        turnPageLeft.SetActive(true);
        turnPageLeft.transform.localEulerAngles = new Vector3(0, 0, 0);

        ItemFoods nextDish = (currentPageIndex < chapter.dishes.Count - 1)
            ? chapter.dishes[currentPageIndex - 1]
            : book.chapters[currentChapterIndex - 1].dishes[chapter.dishes.Count - 1];

        if (nextDish == null) return;

        UpdateDishUI(turnDish, turnNation, turnPageLeft.transform, nextDish);

        turnPageRight.SetActive(true);
        turnPageRight.transform.localEulerAngles = new Vector3(0, -90, 0);
        UpdateNecessaryAndIngredients(nextDish, turnNeccesarryItem, nextItems);

        StartCoroutine(TurnPageBackwardCoroutine(time, turns));
    }

    private void SetupTurnForward(int turns)
    {
        Book book = books[currentBookIndex];
        Chapter chapter = book.chapters[currentChapterIndex];

        if (currentChapterIndex == book.chapters.Length - 1 && currentPageIndex == chapter.dishes.Count - 1) return;

        turnPageLeft.SetActive(true);
        turnPageLeft.transform.localEulerAngles = new Vector3(0, 90, 0);

        ItemFoods nextDish = (currentPageIndex < chapter.dishes.Count - 1)
            ? chapter.dishes[currentPageIndex + 1]
            : book.chapters[currentChapterIndex + 1].dishes[0];

        if (nextDish == null) return;

        UpdateDishUI(turnDish, turnNation, turnPageLeft.transform, nextDish);

        turnPageRight.SetActive(true);
        turnPageRight.transform.localEulerAngles = new Vector3(0, 0, 0);
        UpdateNecessaryAndIngredients(nextDish, turnNeccesarryItem, nextItems);

        StartCoroutine(TurnPagesForwardCoroutine(0.5f, turns));
    }

    private void ShowPages()
    {
        cover.SetActive(currentPageIndex < 0);
        ItemFoods currentDish = books[currentBookIndex].chapters[currentChapterIndex].dishes[currentPageIndex];

        turnPageLeft.SetActive(false);
        turnPageRight.SetActive(false);

        leftPage.SetActive(currentPageIndex >= 0);
        UpdateDishUI(dishImage, nationFlag, leftPage.transform, currentDish);

        rightPage.SetActive(currentPageIndex >= 0);
        UpdateNecessaryAndIngredients(currentDish, neccesarryItem, items);
    }

    private void UpdateDishUI(GameObject dishUI, GameObject nationFlagUI, Transform starsContainer, ItemFoods dish)
    {
        dishUI.GetComponent<Image>().sprite = dish.img;
        nationFlagUI.SetActive(dish.isNationalFood);
        ShowStars(starsContainer, dish.hasBeenEaten);
    }

    private void UpdateNecessaryAndIngredients(ItemFoods dish, GameObject necessaryItemUI, GameObject[] ingredientUIItems)
    {
        bool hasNecessary = dish.Neccesary != null;
        necessaryItemUI.SetActive(hasNecessary);
        if (hasNecessary)
        {
            necessaryItemUI.transform.Find("Ingridient").GetComponent<Image>().sprite = dish.Neccesary.img;
        }

        for (int i = 0; i < ingredientUIItems.Length; i++)
        {
            bool hasIngredient = i < dish.Ingredients.Length;
            ingredientUIItems[i].SetActive(hasIngredient);
            if (hasIngredient)
            {
                ingredientUIItems[i].GetComponent<Image>().sprite = dish.Ingredients[i].img;
            }
        }
    }


    public void ShowStars(Transform starContainer, int rank)
    {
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
    private void ShowBookMarks()
    {
        for (int i = 0; i < bookmarkCount; i++)
        {
            bookmarksPrevious[i].SetActive(currentChapterIndex > 0 && i - 1 < currentChapterIndex);
            bookmarksNext[i].SetActive(currentChapterIndex < bookmarkCount - 2 && i - 1 < currentChapterIndex);
            bookmarksLeft[i].SetActive(i < currentChapterIndex);
            bookmarksRight[i].SetActive(i >= currentChapterIndex);

            bookmarksRight[i].GetComponent<Canvas>().sortingOrder = (i == currentChapterIndex) ? 10 : -10;
        }
    }


    public void SortDish(ItemFoods dish)
    {
        if (dish.Ingredients.Length < 1) return;

        int chapterIndex = 0;
        int bookIndex = 0;

        switch (dish.GetSubCategory())
        {
            case "Fish": chapterIndex = 0; break;
            case "Meat": chapterIndex = 0; break;
            case "unique": chapterIndex = 5; break;
            case "Dairy": chapterIndex = 1; break;
            case "Eggs": chapterIndex = 1; break;
            case "Alkohol": chapterIndex = 2; break;
            case "Fat": chapterIndex = 1; break;
            case "Intermedias": chapterIndex = 4; break;
            case "Grains": chapterIndex = 1; break;
            case "Fruits": chapterIndex = 3; break;
            case "HotDrinks": chapterIndex = 2; break;
            case "Beverage": chapterIndex = 2; break;
            case "Flavours": chapterIndex = 2; break;
            case "BakedGoods": chapterIndex = 2; break;
            case "Veggies": chapterIndex = 3; break;
            case "HotDishes": chapterIndex = 0; break;
            case "TableWear": chapterIndex = 2; break;
            case "x": chapterIndex = 5; break;
        }
        foreach (ItemFoods.CookingOption option in dish.Options)
        {
            switch (option)
            {
                case ItemFoods.CookingOption.none:
                    return;
                case ItemFoods.CookingOption.freeze:
                    bookIndex = 0;
                    break;
                case ItemFoods.CookingOption.water:
                    bookIndex = 1;
                    break;
                case ItemFoods.CookingOption.dress:
                    bookIndex = 2;
                    break;
                case ItemFoods.CookingOption.cut:
                    bookIndex = 3;
                    break;
                case ItemFoods.CookingOption.stir:
                    bookIndex = 4;
                    break;
                case ItemFoods.CookingOption.mix:
                    bookIndex = 5;
                    break;
                case ItemFoods.CookingOption.grind:
                    bookIndex = 6;
                    break;
                case ItemFoods.CookingOption.smoke:
                    bookIndex = 7;
                    break;
                case ItemFoods.CookingOption.grill:
                    bookIndex = 8;
                    break;
                case ItemFoods.CookingOption.boil:
                    bookIndex = 9;
                    break;
                case ItemFoods.CookingOption.pan:
                    bookIndex = 10;
                    break;
                case ItemFoods.CookingOption.bake:
                    bookIndex = 11;
                    break;
                case ItemFoods.CookingOption.fry:
                    bookIndex = 12;
                    break;
            }
            books[bookIndex].chapters[chapterIndex].dishes.Add(dish);
        }
        if (test) LogBooksWithDishes();
    }

    public void LogBooksWithDishes()
    {
        for (int bookIndex = 0; bookIndex < books.Length; bookIndex++)
        {
            for (int chapterIndex = 0; chapterIndex < books[bookIndex].chapters.Length; chapterIndex++)
            {
                if (books[bookIndex].chapters[chapterIndex].dishes.Count > 0)
                {
                    Debug.Log($"Book [{bookIndex}] - Chapter [{chapterIndex}] has {books[bookIndex].chapters[chapterIndex].dishes.Count} dishes.");
                }
            }
        }
    }
    void SetCover(int bookIndex)
    {
        if (books.Length < 1) return;
        if (bookIndex >= 0 && bookIndex < books.Length)
        {
            cover.SetActive(true);
            TitleIcon.GetComponent<Image>().sprite = books[bookIndex].title;
        }
    }

    void SetChapter()
    {
        for (int i = 0; i < chapterIcons.Length && i < bookmarkCount; i++)
        {
            string childName = "chapter" + (i + 1).ToString();
            transform.Find("rightPage").Find(childName).GetComponent<Image>().sprite = chapterIcons[i];
            transform.Find("leftPage").Find(childName).GetComponent<Image>().sprite = chapterIcons[i];
            transform.Find("priviousPage").Find(childName).GetComponent<Image>().sprite = chapterIcons[i];
        }
    }
    private void SetUpChapterForward()
    {
        TurnChapter(true);
        int turns = books[currentBookIndex].chapters[currentChapterIndex].dishes.Count - currentPageIndex;
        SetupTurnBackward(0.5f, turns);
    }

    private void SetUpChapterBackward()
    {
        TurnChapter(false);
        SetupTurnBackward(0.5f, currentPageIndex);
    }

    private System.Collections.IEnumerator TurnPagesForwardCoroutine(float duration, int pagesToTurn)
    {
        float pageDuration = duration / pagesToTurn;

        for (int i = 0; i < pagesToTurn; i++)
        {
            float elapsed = 0f;

            Quaternion startRotationRight = Quaternion.Euler(0, 0, 0);
            Quaternion endRotationRight = Quaternion.Euler(0, 90, 0);

            while (elapsed < pageDuration / 2) // Half the time for turning each side
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (pageDuration / 2);
                turnPageRight.transform.localRotation = Quaternion.Lerp(startRotationRight, endRotationRight, t);
                yield return null; 
            }

            elapsed = 0f;

            Quaternion startRotationLeft = Quaternion.Euler(0, 90, 0);
            Quaternion endRotationLeft = Quaternion.Euler(0, 0, 0);

            while (elapsed < pageDuration / 2)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (pageDuration / 2);
                turnPageLeft.transform.localRotation = Quaternion.Lerp(startRotationLeft, endRotationLeft, t);
                yield return null;
            }
            currentPageIndex ++;       
            ShowPages();
        }
        ShowPages();
    }

    private System.Collections.IEnumerator TurnPageBackwardCoroutine(float duration, int pagesToTurn)
    {
        float pageDuration = duration / pagesToTurn;

        for (int i = 0; i < pagesToTurn; i++)
        {
            float elapsed = 0f;

            Quaternion startRotationLeft = Quaternion.Euler(0, 90, 0);
            Quaternion endRotatio1nLeft = Quaternion.Euler(0, 0, 0);

            while (elapsed < pageDuration / 2)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (pageDuration / 2);
                turnPageLeft.transform.localRotation = Quaternion.Lerp(startRotationLeft, endRotatio1nLeft, t);
                yield return null; 
            }

            elapsed = 0f;

            Quaternion startRotationRight = Quaternion.Euler(0, 0, 0);
            Quaternion endRotationRight = Quaternion.Euler(0, 90, 0);

            while (elapsed < pageDuration / 2)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (pageDuration / 2);
                turnPageLeft.transform.localRotation = Quaternion.Lerp(startRotationRight, endRotationRight, t);
                yield return null;
            }
            currentPageIndex --;       
            ShowPages();
        }
        ShowPages();
    }


    public void TurnPage(bool forward)
    {
        if (forward) currentPageIndex++;
        else currentPageIndex--;

        currentPageIndex = Mathf.Clamp(currentPageIndex, 0, books[currentBookIndex].chapters.Length - 1);

        SetChapter();
    }
    public void TurnChapter(bool forward)
    {
        if (forward) currentChapterIndex++;
        else currentChapterIndex--;
        currentChapterIndex = Mathf.Clamp(currentChapterIndex, 0, books[currentBookIndex].chapters.Length - 1);

        SetChapter();
    }
}
