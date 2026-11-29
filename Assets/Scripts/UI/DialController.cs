using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct ActionOption
{
    public Sprite icon;
    public Skill[] skills;
    public System.Action[] executeActions;

    public ActionOption(Sprite icon, Skill[] skills, System.Action[] executeActions)
    {
        this.icon = icon;
        this.skills = skills;
        this.executeActions = executeActions;
    }
}

public class DialController : MonoBehaviour
{
    private static DialController instance;

    public static DialController Instance { get { return instance; } }

    public Transform actionMenu;
    public Transform wheel;
    public Transform subMenu;

    public GameObject OptionList;

    private float CellHeight = 2f;

    public Sprite Dial2;
    public Sprite Dial3;
    public Sprite Dial4;
    public Sprite Dial5;

    public Sprite Column2;
    public Sprite Column3;
    public Sprite Column4;
    public Sprite Column5;

    public Sprite spriteClose;
    public Sprite spriteTest;

    public GameObject actionTemplate;
    public GameObject optionTemplate;
    private float radius = 6f;
    private Color highlightColor = new Color32(188, 62, 73, 255);
    private Color defaultColor = new Color32(91, 88, 88, 255);
    private float scale = 1.0f;

    private List<GameObject> actionObjects = new List<GameObject>();

    private List<GameObject> optionObjects = new List<GameObject>();
    private ActionOption[] currentActions;
    private int currentIndex = 0;

    private int currentSubIndex = 0;

    private bool reactToInput = true;

    private bool Test = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }
    void Start()
    {
        if (Test)
        {
            Skill[] allSkills = Resources.LoadAll<Skill>("Skills");

            int randy = Random.Range(2, 6);
            currentActions = new ActionOption[randy];
            currentActions[0] = new ActionOption(spriteClose, new Skill[0], null);

            for (int i = 1; i < randy; i++)
            {
                int skillCount = Random.Range(3, 6);
                Skill[] skills = new Skill[skillCount];

                for (int j = 0; j < skillCount; j++)
                {
                    skills[j] = allSkills[Random.Range(0, allSkills.Length)];
                }
                currentActions[i] = new ActionOption(spriteTest, skills, null);
                Show(currentActions);
            }
        }
    }

    public void turnClockwise(bool clockwise)
    {
        float newX = wheel.localScale.x;
        float newY = Mathf.Abs(wheel.localScale.y);
        float newZ = wheel.localScale.z;

        if (!clockwise) newY *= -1;
        wheel.localScale = new Vector3(newX, newY, newZ);
    }

    public void ClearDial()
    {
        foreach (var obj in actionObjects)
        {
            Destroy(obj);
        }
        actionObjects.Clear();

    }

    public void Show(ActionOption[] actions)
    {

        ClearDial();

        currentActions = actions;
        int actionCount = actions.Length;

        SpriteRenderer BubbleRenderer = wheel.GetComponent<SpriteRenderer>();

        switch (actionCount)
        {
            case 3:
                BubbleRenderer.sprite = Dial3;
                break;
            case 4:
                BubbleRenderer.sprite = Dial4;
                break;
            case 5:
                BubbleRenderer.sprite = Dial5;
                break;
            default:
                BubbleRenderer.sprite = Dial2;
                break;
        }

        for (int i = 0; i < actionCount; i++)
        {
            GameObject actionObj = Instantiate(actionTemplate, transform);
            actionObj.SetActive(true);
            actionObj.name = "Option_" + i;

            Transform iconTransform = actionObj.transform.Find("Image");
            if (iconTransform != null)
            {
                SpriteRenderer iconRenderer = iconTransform.GetComponent<SpriteRenderer>();
                if (iconRenderer != null)
                {
                    iconRenderer.sprite = actions[i].icon;
                }
            }

            float angle = i * Mathf.PI * 2f / actionCount;
            Vector3 position = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), -9f / radius) * radius;
            actionObj.transform.localPosition = position;
            actionObjects.Add(actionObj);
        }

        UpdateHighlight();
    }
    private void showSubmenu(int index)
    {
        subMenu.gameObject.SetActive(true);
        currentSubIndex = 0;

        if (currentActions[index].skills == null) return;

        switch (currentActions[index].skills.Length)
        {
            case 2:
                subMenu.GetComponent<SpriteRenderer>().sprite = Column2;
                subMenu.localScale = new Vector3(2.8f, 3.75f, 1f);
                break;
            case 3:
                subMenu.GetComponent<SpriteRenderer>().sprite = Column3;
                subMenu.localScale = new Vector3(2.8f, 3.75f, 1f);
                break;
            case 4:
                subMenu.GetComponent<SpriteRenderer>().sprite = Column4;
                subMenu.localScale = new Vector3(2.8f, 3.5f, 1f);
                break;
            default:
                subMenu.GetComponent<SpriteRenderer>().sprite = Column5;
                subMenu.localScale = new Vector3(2.8f, 4f, 1f);
                break;
        }
        subMenu.localPosition = new Vector3(7.75f, -4.45f, 0f);

        foreach (var obj in optionObjects)
        {
            Destroy(obj);
        }
        optionObjects.Clear();

        for (int i = 0; i < currentActions[index].skills.Length; i++)
        {
            GameObject optionObj = Instantiate(optionTemplate, OptionList.transform);
            optionObj.SetActive(true);
            optionObj.transform.localPosition = new Vector3(10f, (i * 5.0f) - 2f, 0f);
            optionObj.name = "Sub_Option_" + i;
            optionObj.GetComponent<SpriteRenderer>().color = Color.yellow;
            Transform iconTransform = optionObj.transform.Find("Image");
            if (iconTransform != null)
            {
                SpriteRenderer iconRenderer = iconTransform.GetComponent<SpriteRenderer>();
                if (iconRenderer != null)
                {
                    iconRenderer.sprite = currentActions[index].skills[i].img;
                }
            }
            optionObjects.Add(optionObj);
        }
        HighlightSubmenu();
    }

    void UpdateHighlight()
    {
        OptionList.gameObject.SetActive(false);
        for (int i = 0; i < actionObjects.Count; i++)
        {
            if (i > 5) continue;
            SpriteRenderer renderer = actionMenu.Find("Option_" + i).GetComponent<SpriteRenderer>();
            renderer.color = defaultColor;
            if (i == currentIndex)
            {
                if (currentActions[i].skills != null && currentActions[i].skills.Length < 1)
                {
                    OptionList.gameObject.SetActive(false);
                    renderer.color = highlightColor;
                    actionMenu.Find("Option_" + i).GetComponent<AnimateButton>().PlayAnimation();
                    currentSubIndex = -1;
                }
                else
                {
                    currentSubIndex = 0;
                    showSubmenu(i);
                }
            }
        }
    }

    private void HighlightSubmenu()
    {
        OptionList.gameObject.SetActive(false);
        if (optionObjects.Count < 1) return;
        OptionList.gameObject.SetActive(true);
        for (int i = 0; i < optionObjects.Count; i++)
        {
            SpriteRenderer renderer = OptionList.transform.Find("Sub_Option_" + i).GetComponent<SpriteRenderer>();
            renderer.color = Color.yellow;
            if (i == currentSubIndex)
            {
                renderer.color = Color.red;
                OptionList.transform.Find("Sub_Option_" + i).GetComponent<AnimateButton>().PlayAnimation();
            }
        }
    }

    void Update()
    {
        if (!Test && reactToInput)
        {
            HandleInput();
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            reactToInput = false;
            currentIndex = (currentIndex + 1) % currentActions.Length;
            turnClockwise(true);
            StartCoroutine(RotateDial(true)); // Rotate clockwise
        }
        else if (Input.GetKeyDown(KeyCode.N))
        {
            reactToInput = false;
            currentIndex = (currentIndex - 1 + currentActions.Length) % currentActions.Length;
            turnClockwise(false);
            StartCoroutine(RotateDial(false)); // Rotate counterclockwise
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            if (currentActions[currentIndex].skills.Length < 1)
            {
                reactToInput = false;
                currentActions[currentIndex].executeActions[0].Invoke();
            }
            if ( currentActions[currentIndex].skills.Length > 1)
            {
                reactToInput = false;
                currentActions[currentIndex].executeActions[currentSubIndex].Invoke();
                
            }
        }
    }

    IEnumerator RotateDial(bool clockwise)
    {
        float duration = 0.5f; // Duration of the rotation in seconds
        float elapsedTime = 0f;
        float angleStep = 360f / currentActions.Length;
        float startAngle = transform.eulerAngles.z;
        float endAngle = startAngle + (clockwise ? -angleStep : angleStep);

        while (elapsedTime < duration)
        {
            float oldZ = transform.eulerAngles.z;
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            float currentAngle = Mathf.Lerp(startAngle, endAngle, t);
            transform.eulerAngles = new Vector3(0, 0, currentAngle);

            float delta = oldZ - transform.eulerAngles.z;
            // Rotate icons counterwise to keep them upright
            foreach (var actionObj in actionObjects)
            {
                actionObj.transform.Rotate(new Vector3(0, 0, delta));
            }
            yield return null;
        }
        reactToInput = true;
        transform.eulerAngles = new Vector3(0, 0, endAngle);
        UpdateHighlight();
        HighlightSubmenu();
    }
}
