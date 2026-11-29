using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ConveyorBelt : MonoBehaviour
{

    public Sprite dollar;
    public GameObject ItemList;
    public GameObject itemPrefab;
    private float minSpawnInterval = 0.15f;
    private float maxSpawnInterval = 0.70f;

    private Vector3 itemSize = new Vector3(0.75f, 0.75f, 1.0f);
    private Vector3 itemSizeBig = new Vector3(0.7f, 0.8f, 1f);

    public GameObject QuestionBackground;
    public ItemFoods[] testGroup1;
    public ItemFoods[] testGroup2;
    public ItemFoods[] testGroup3;
    public ItemFoods[] testGroup4;
    public ItemFoods[] testGroup5;

    public GameObject questionmark;
    public GameObject questionObject;
    public GameObject[] answerButton;
    public GameObject controllerCross;

    public ItemFoods[] selection;
    public ItemFoods[] final;
    public RectTransform spawn;
    public RectTransform despawn;
    public RectTransform cash;
    private float speed = 300.0f;
    private Dictionary<ItemFoods, int> itemCounts = new Dictionary<ItemFoods, int>();
    public Text text;
    private bool test = true;
    private Vector3 direction;
    void Start()
    {
        direction = Vector3.Normalize(despawn.localPosition - spawn.localPosition);
        if (test) StartGame();
    }

    void StartGame()
    {
        QuestionBackground.SetActive(false);
        selection = new ItemFoods[5];
        selection[0] = testGroup1[UnityEngine.Random.Range(0, 3)];
        selection[1] = testGroup2[UnityEngine.Random.Range(0, 3)];
        selection[2] = testGroup3[UnityEngine.Random.Range(0, 3)];
        selection[3] = testGroup4[UnityEngine.Random.Range(0, 3)];
        selection[4] = testGroup5[UnityEngine.Random.Range(0, 3)];

        final = new ItemFoods[10];

        for (int i = 0; i < final.Length; i++)
        {
            final[i] = selection[UnityEngine.Random.Range(0, 5)];
            final[i].price = UnityEngine.Random.Range(50, 1000);
        }

        StartCoroutine(SpawnItemsCoroutine());
    }


    IEnumerator SpawnItemsCoroutine()
    {
        yield return new WaitForSeconds(2.0f);
        foreach (ItemFoods item in final)
        {
            SpawnItem(item);
            yield return new WaitForSeconds(UnityEngine.Random.Range(minSpawnInterval, maxSpawnInterval));
        }
        yield return new WaitForSeconds(2.0f);
        OnAllItemsScanned();
    }
    void SpawnItem(ItemFoods item)
    {
        GameObject spawnedItem = Instantiate(itemPrefab, ItemList.transform);

        Image itemImage = spawnedItem.GetComponent<Image>();
        if (itemImage != null)
        {
            itemImage.sprite = item.img;
        }
        RectTransform rect = spawnedItem.GetComponent<RectTransform>();
        rect.localPosition = spawn.localPosition;
        rect.localScale = itemSize;
        spawnedItem.GetComponent<ConveyorItem>().Initialize(item, direction, speed, despawn.localPosition, cash.localPosition, text, itemSize, itemSizeBig);
    }
    void OnAllItemsScanned()
    {
        QuestionBackground.SetActive(true);
        QuestionBlock[] questions = GenerateQuestions();
        StartCoroutine(AskQuestion(questions));
    }

    private void AnalyzeItems()
    {
        itemCounts.Clear();

        foreach (var item in final)
        {
            if (itemCounts.ContainsKey(item))
            {
                itemCounts[item]++;
            }
            else
            {
                itemCounts[item] = 1;
            }
        }
    }
    private ItemFoods GetTypeOfMostApearance()
    {
        int maxCount = 0;
        ItemFoods mostType = testGroup1[0];
        foreach (var kvp in itemCounts)
        {
            if (kvp.Value > maxCount)
            {
                maxCount = kvp.Value;
                mostType = kvp.Key;
            }
        }
        return mostType;
    }

    struct QuestionBlock
    {
        public int correctCount;
        public int wrongCount1;
        public int wrongCount2;
        public ItemFoods correctType;
        public ItemFoods wrongType1;
        public ItemFoods wrongType2;
        public int correctPrize;
        public int wrongPrize1;
        public int wrongPrize2;
    }

    private ItemFoods[] GetItemGroup(ItemFoods correctType)
    {
        if (testGroup1.Contains(correctType)) return testGroup1;
        if (testGroup2.Contains(correctType)) return testGroup2;
        if (testGroup3.Contains(correctType)) return testGroup3;
        if (testGroup4.Contains(correctType)) return testGroup4;
        if (testGroup5.Contains(correctType)) return testGroup5;
        return null;
    }

    private ItemFoods[] RemoveCorrectType(ItemFoods[] group, ItemFoods correctType)
    {
        List<ItemFoods> result = group.ToList();
        result.Remove(correctType);
        return result.ToArray();
    }
    private int GetWrongPrize(int prize)
    {
        if (UnityEngine.Random.value > 0.5f)
            return (int)(prize * UnityEngine.Random.Range(0.2f, 0.6f));
        else
            return (int)(prize * UnityEngine.Random.Range(2f, 4f));
    }
    private QuestionBlock[] GenerateQuestions()
    {
        AnalyzeItems();
        QuestionBlock[] questions = new QuestionBlock[itemCounts.Count];
        int index = 0;

        foreach (var kvp in itemCounts)
        {
            int[] wrongCount = GetRandomAnswer(kvp.Value);
            ItemFoods[] group = GetItemGroup(kvp.Key);
            ItemFoods[] wrongTypes = RemoveCorrectType(group, kvp.Key);

            questions[index] = new QuestionBlock
            {
                correctCount = kvp.Value,
                wrongCount1 = wrongCount[0],
                wrongCount2 = wrongCount[1],

                correctType = kvp.Key,
                wrongType1 = wrongTypes[0],
                wrongType2 = wrongTypes[1],

                correctPrize = kvp.Key.price,
                wrongPrize1 = GetWrongPrize(kvp.Key.price),
                wrongPrize2 = GetWrongPrize(kvp.Key.price)
            };

            index++;
        }

        return questions;
    }
    private int[] GetRandomAnswer(int alreadyTaken)
    {
        int[] result = new int[2];
        List<int> options = new List<int> { 1, 2, 3, 4, 5 };

        options.Remove(alreadyTaken);

        result[0] = options[UnityEngine.Random.Range(0, options.Count)];
        options.Remove(result[0]);

        result[1] = options[UnityEngine.Random.Range(0, options.Count)];

        return result;
    }

    private string DetermineDifficulty(bool wasLastAnswerCorrect, int correctAnswerCount, bool hardestQuestionAsked)
    {
        if (!wasLastAnswerCorrect)
        {
            return "easy";
        }
        else if (correctAnswerCount < 3)
        {
            return "medium";
        }
        else if (!hardestQuestionAsked)
        {
            return "hard";
        }

        return "medium";
    }

    private IEnumerator PlayCountdown()
    {
        // AudioManager.PlayScannerBeep();
        yield return new WaitForSeconds(1.0f);
        yield return new WaitForSeconds(1.0f);
        yield return new WaitForSeconds(0.5f);
        // AudioManager.PlayForbidden();
    }

    private IEnumerator AskQuestion(QuestionBlock[] questions)
    {
        AnalyzeItems();
        ItemFoods prizeQuestion = GetTypeOfMostApearance();
        int correctAnswerCount = 0;
        bool wasLastAnswerCorrect = false;
        bool hardestQuestionAsked = false;

        foreach (QuestionBlock question in questions)
        {
            controllerCross.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 90f);
            string difficulty = DetermineDifficulty(wasLastAnswerCorrect, correctAnswerCount, hardestQuestionAsked);

            List<int> indices = new List<int> { 0, 1, 2 };

            int correctAnswer = indices[UnityEngine.Random.Range(0, indices.Count)];
            indices.Remove(correctAnswer);

            int wrong1 = indices[UnityEngine.Random.Range(0, indices.Count)];
            indices.Remove(wrong1);

            int wrong2 = indices[0];

            switch (difficulty)
            {
                case "easy":
                    questionmark.SetActive(true);
                    questionObject.SetActive(false);

                    answerButton[correctAnswer].GetComponent<ShopAnswer>().ShowType(question.correctType.img);
                    answerButton[wrong1].GetComponent<ShopAnswer>().ShowType(question.wrongType1.img);
                    answerButton[wrong2].GetComponent<ShopAnswer>().ShowType(question.wrongType2.img);

                    correctAnswer = 1;
                    break;

                case "medium":
                    questionmark.SetActive(true);
                    questionObject.SetActive(false);

                    answerButton[correctAnswer].GetComponent<ShopAnswer>().ShowCount(question.correctCount, question.correctType.img);
                    answerButton[wrong1].GetComponent<ShopAnswer>().ShowCount(question.wrongCount1, question.correctType.img);
                    answerButton[wrong2].GetComponent<ShopAnswer>().ShowCount(question.wrongCount2, question.correctType.img);

                    correctAnswer = 1;
                    break;

                case "hard":
                    hardestQuestionAsked = true;
                    questionmark.SetActive(false);
                    questionObject.SetActive(true);
                    questionObject.GetComponent<Image>().sprite = question.correctType.img;

                    answerButton[correctAnswer].GetComponent<ShopAnswer>().ShowPrize(question.correctPrize, dollar);
                    answerButton[wrong1].GetComponent<ShopAnswer>().ShowPrize(question.wrongPrize1, dollar);
                    answerButton[wrong2].GetComponent<ShopAnswer>().ShowPrize(question.wrongPrize2, dollar);

                    correctAnswer = 1;
                    break;
            }

            int answer = 0;
            float timeoutSeconds = 120000f;
            float countdownStartSeconds = 3f;
            float startTime = 0;
            bool countdownStarted = false;

            while (startTime < timeoutSeconds && answer == 0)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow)) answer = 1;
                if (Input.GetKeyDown(KeyCode.DownArrow)) answer = 2;
                if (Input.GetKeyDown(KeyCode.RightArrow)) answer = 3;

                startTime += Time.deltaTime;
                if (startTime > timeoutSeconds - countdownStartSeconds && !countdownStarted)
                {
                    countdownStarted = true;
                    StartCoroutine(PlayCountdown());
                }
                yield return null;
            }

            answerButton[0].GetComponent<ShopAnswer>().ShowResult(0 == correctAnswer);
            answerButton[1].GetComponent<ShopAnswer>().ShowResult(1 == correctAnswer);
            answerButton[2].GetComponent<ShopAnswer>().ShowResult(2 == correctAnswer);

            if (answer == correctAnswer)
            {
                wasLastAnswerCorrect = true;
                correctAnswerCount++;
            }
            else
            {
                wasLastAnswerCorrect = false;
            }

            switch (answer)
            {
                case 1:
                    controllerCross.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 180f);
                    break;
                case 2:
                    controllerCross.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 90f);
                    break;
                case 3:
                    controllerCross.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
                    break;
            }

            // Wait a brief moment before moving to the next question
            yield return new WaitForSeconds(1f);
        }
    }

}