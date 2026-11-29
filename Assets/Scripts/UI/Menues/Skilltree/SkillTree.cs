using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;

public class SkillTree : MonoBehaviour
{
    private enum WindowInFocus { None, MiniMap, SkillTreeArea, Shop }
    private WindowInFocus windowInFocus;
    private bool Test = true;
    private Coroutine pulseCoroutine;
    private int currentSlot = 0;
    public Transform SlotInFocus;
    public Transform MinimapRoot;

    public Transform Scaler;
    private GameObject[,] MinimapCells;

    private Skill[] allSkills;

    public GameObject SortRowRudeness;
    public GameObject SortRowActiveness;
    public GameObject SortRowInteligence;
    public GameObject SortColRudeness;
    public GameObject SortColActiveness;
    public GameObject SortColInteligence;
    public Color SkillTreeAreaLight;
    public Color SkillTreeAreaDark;
    public GameObject PurseActionXP;
    public GameObject PurseTalkXP;
    public GameObject PurseMoveXP;
    public GameObject PurseJockerXP;
    public GameObject WindowSkillTree_ExitButton;
    public GameObject WindowSkillTreeArea;
    public GameObject WindowSkillTreeArea_ExitButton;
    private Vector3 PositionSkilltreeArea_Focus = new Vector3(285f, 0f, 0f);
    private Vector3 ScaleSkilltreeArea_Focus = new Vector3(1f, 1f, 1f);

    private Vector3 PositionSkilltreeArea = new Vector3(410f, -60f, 0f);
    private Vector3 ScaleSkilltreeArea = new Vector3(0.8f, 0.8f, 1f);

    public GameObject WindowSkilltreeMinimap;
    public GameObject WindowSkilltreeMinimap_ExitButton;
    private Vector3 PositionMinimap_Focus = new Vector3(-235f, 90f, 0f);
    private Vector3 PositionMinimap = new Vector3(-235f, 180f, 0f);

    public GameObject WindowSkilltreeShop;
    public GameObject WindowSkilltreeShop_ExitButton;
    private Vector3 PositionShop_Focus = new Vector3(-325f, -230f, 0f);
    private Vector3 ScaleShop_Focus = new Vector3(1f, 1f, 1f);

    private Vector3 PositionShop = new Vector3(-680f, -230f, 0f);
    private Vector3 ScaleShop = new Vector3(0.4f, 1f, 1f);

    private float playerRudeness;
    private float playerActiveness;
    private List<Skill> skills;
    private List<Skill> equippedActions;
    private List<Skill> equippedPassiveBuffs;
    private List<Skill> equippedTalks;
    private List<Skill> equippedSkills;

    private int movementXP;
    private int communicationXP;
    private int actionXP;
    private int jockerXP;

    private SortCategory sortRow;
    private SortCategory sortCol;

    public GameObject[] SlotEqupiedTalks;
    public GameObject[] SlotEqupiedTalks_Icon;
    public GameObject[] SlotEqupiedActions;
    public GameObject[] SlotEqupiedActions_Icon;
    public GameObject[] SlotEqupiedPassiveBuffs;
    public GameObject[] SlotEqupiedPassiveBuffs_Icon;

    public Sprite Sprite_SlotAvailable;

    public Color colorDisabled;
    public Color colorAvailable;
    public Color colorAction;
    public Color colorActiveBuff;
    public Color colorPassiveBuff;
    public Color colorTalk;
    public Transform SkillRoot;

    private enum SortCategory { Rudness, Intelligence, Activeness };

    void Start()
    {
        sortCol = SortCategory.Rudness;
        sortRow = SortCategory.Rudness;

        if (Test)
        {
            InitializePlayerData();
        }

        windowInFocus = WindowInFocus.None; // Initialize with no window in focus
        PopulateSkilltreeArea();
        InitializeMinimap();
        StartCoroutine(PulseSlotInFocus());
        UpdateUI();
    }

    void Update()
    {
        if (Test)
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                ChangeFocus(WindowInFocus.None);
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                ChangeFocus(WindowInFocus.Shop);
            }
            else if (Input.GetKeyDown(KeyCode.M))
            {
                ChangeFocus(WindowInFocus.MiniMap);
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                ChangeFocus(WindowInFocus.SkillTreeArea);
            }

            // if ( windowInFocus == WindowInFocus.SkillTreeArea)
            // {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                ChangeSortCategory(ref sortRow, -1);
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                ChangeSortCategory(ref sortRow, 1);
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                ChangeSortCategory(ref sortCol, -1);
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                ChangeSortCategory(ref sortCol, 1);
            }
            //}
            if (Input.GetKeyDown(KeyCode.P))
            {
                currentSlot++;
                if (currentSlot > equippedSkills.Count - 1) currentSlot = 0;
                UpdateUI();

            }
        }
    }

    void ChangeSortCategory(ref SortCategory category, int direction)
    {
        int maxIndex = Enum.GetValues(typeof(SortCategory)).Length;
        int newIndex = ((int)category + direction + maxIndex) % maxIndex;
        category = (SortCategory)newIndex;

        switch (sortCol)
        {
            case SortCategory.Rudness:
                SortColRudeness.GetComponent<Image>().color = SkillTreeAreaLight;
                SortColActiveness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortColInteligence.GetComponent<Image>().color = SkillTreeAreaDark;
                break;
            case SortCategory.Activeness:
                SortColRudeness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortColActiveness.GetComponent<Image>().color = SkillTreeAreaLight;
                SortColInteligence.GetComponent<Image>().color = SkillTreeAreaDark;
                break;
            case SortCategory.Intelligence:
                SortColRudeness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortColActiveness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortColInteligence.GetComponent<Image>().color = SkillTreeAreaLight;
                break;
        }
        switch (sortRow)
        {
            case SortCategory.Rudness:
                SortRowRudeness.GetComponent<Image>().color = SkillTreeAreaLight;
                SortRowActiveness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortRowInteligence.GetComponent<Image>().color = SkillTreeAreaDark;
                break;
            case SortCategory.Activeness:
                SortRowRudeness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortRowActiveness.GetComponent<Image>().color = SkillTreeAreaLight;
                SortRowInteligence.GetComponent<Image>().color = SkillTreeAreaDark;
                break;
            case SortCategory.Intelligence:
                SortRowRudeness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortRowActiveness.GetComponent<Image>().color = SkillTreeAreaDark;
                SortRowInteligence.GetComponent<Image>().color = SkillTreeAreaLight;
                break;
        }
        UpdateMinimap();
    }

    private void InitializeMinimap()
    {
        MinimapCells = new GameObject[13, 13];

        for (int row = 0; row < 13; row++)
        {
            string rowStr = row.ToString("D2");

            for (int col = 0; col < 13; col++)
            {
                string colStr = col.ToString("D2");

                string name = "hexagon_" + rowStr + "_" + colStr;

                Transform cellTransform = MinimapRoot.Find(name);

                if (cellTransform != null)
                {
                    GameObject newCell = cellTransform.gameObject;
                    MinimapCells[row, col] = newCell;
                }
                else
                {
                    Debug.LogError("Minimap cell not found: " + name);
                }
            }
        }
    }

    private Vector2Int extractCell(Skill skill)
    {
        Vector2Int result = new Vector2Int();

        switch (sortRow)
        {
            case SortCategory.Rudness:
                result.x = skill.Rudeness + 6;
                break;
            case SortCategory.Activeness:
                result.x = skill.Agressivness + 6;
                break;
            case SortCategory.Intelligence:
                result.x = skill.Intelligence + 6;
                break;
        }
        switch (sortCol)
        {
            case SortCategory.Rudness:
                result.y = (sortRow == SortCategory.Rudness) ? skill.SubRudeness + 6 : skill.Rudeness + 6;
                break;
            case SortCategory.Activeness:
                result.y = (sortRow == SortCategory.Activeness) ? skill.SubAgressivness + 6 : skill.Agressivness + 6;
                break;
            case SortCategory.Intelligence:
                result.y = (sortRow == SortCategory.Intelligence) ? skill.SubIntelligence + 6 : skill.Intelligence + 6;
                break;
        }
        return result;
    }

    private void InitializePlayerData()
    {
        allSkills = Resources.LoadAll<Skill>("Skills");

        List<Skill> skills = new List<Skill>(allSkills);

        playerRudeness = UnityEngine.Random.Range(-12, 13);
        playerActiveness = UnityEngine.Random.Range(-12, 13);

        movementXP = UnityEngine.Random.Range(0, 100);
        communicationXP = UnityEngine.Random.Range(0, 100);
        actionXP = UnityEngine.Random.Range(0, 100);
        jockerXP = UnityEngine.Random.Range(0, 100);

        equippedSkills = new List<Skill>();
        equippedTalks = new List<Skill>();
        equippedActions = new List<Skill>();
        equippedPassiveBuffs = new List<Skill>();

        equippedTalks.AddRange(GetRandomSkillsByCategory(skills, Skill.Category.Talk, UnityEngine.Random.Range(1, 5)));

        int totalActionsAndBuffs = UnityEngine.Random.Range(1, 6);
        int actionCount = UnityEngine.Random.Range(1, totalActionsAndBuffs);
        int activeBuffCount = totalActionsAndBuffs - actionCount;

        equippedActions.AddRange(GetRandomSkillsByCategory(skills, Skill.Category.Action, actionCount));
        equippedActions.AddRange(GetRandomSkillsByCategory(skills, Skill.Category.activeBuff, activeBuffCount));
        equippedPassiveBuffs.AddRange(GetRandomSkillsByCategory(skills, Skill.Category.passiveBuff, UnityEngine.Random.Range(0, 4)));

        equippedSkills.AddRange(equippedPassiveBuffs);
        equippedSkills.AddRange(equippedTalks);
        equippedSkills.AddRange(equippedActions);

        equippedSkills = equippedSkills.Distinct().ToList();
    }

    private List<Skill> GetRandomSkillsByCategory(List<Skill> skills, Skill.Category category, int count)
    {
        return skills.Where(skill => skill.Type == category).OrderBy(x => UnityEngine.Random.value).Take(count).ToList();
    }

    private List<Skill> GetRandomSkillsByCategory(Skill.Category category, int count)
    {
        var skillsByCategory = skills.Where(skill => skill.Type == category).ToList();
        List<Skill> selectedSkills = new List<Skill>();

        for (int i = 0; i < count; i++)
        {
            if (skillsByCategory.Count == 0) break;
            int index = UnityEngine.Random.Range(0, skillsByCategory.Count);
            selectedSkills.Add(skillsByCategory[index]);
            skillsByCategory.RemoveAt(index);
        }

        return selectedSkills;
    }

    private Sprite GetPlayerFaceSprite()
    {
        // Placeholder for getting the player's face sprite
        return null;
    }
    private void ChangeFocus(WindowInFocus newFocus)
    {

        Debug.Log(" new Focus ==> " + newFocus);

        if (windowInFocus == newFocus) return;

        StartCoroutine(ShrinkCurrentWindow(windowInFocus));
        windowInFocus = newFocus;
        StartCoroutine(EnlargeNewWindow(newFocus));
    }

    private IEnumerator ShrinkCurrentWindow(WindowInFocus focus)
    {
        switch (focus)
        {
            case WindowInFocus.Shop:
                yield return StartCoroutine(AnimateScale(WindowSkilltreeShop, ScaleShop, 0.2f));
                yield return StartCoroutine(AnimatePosition(WindowSkilltreeShop, PositionShop, 0.2f));
                break;
            case WindowInFocus.MiniMap:
                yield return StartCoroutine(AnimatePosition(WindowSkilltreeMinimap, PositionMinimap, 0.2f));
                break;
            case WindowInFocus.SkillTreeArea:
                yield return StartCoroutine(AnimateScale(WindowSkillTreeArea, ScaleSkilltreeArea, 0.2f));
                yield return StartCoroutine(AnimatePosition(WindowSkillTreeArea, PositionSkilltreeArea, 0.2f));
                break;
        }
    }

    private IEnumerator EnlargeNewWindow(WindowInFocus focus)
    {
        switch (focus)
        {
            case WindowInFocus.Shop:
                yield return StartCoroutine(AnimatePosition(WindowSkilltreeShop, PositionShop_Focus, 0.2f));
                yield return StartCoroutine(AnimateScale(WindowSkilltreeShop, ScaleShop_Focus, 0.2f));
                break;
            case WindowInFocus.MiniMap:
                yield return StartCoroutine(AnimatePosition(WindowSkilltreeMinimap, PositionMinimap_Focus, 0.2f));
                break;
            case WindowInFocus.SkillTreeArea:
                yield return StartCoroutine(AnimateScale(WindowSkillTreeArea, ScaleSkilltreeArea_Focus, 0.2f));
                yield return StartCoroutine(AnimatePosition(WindowSkillTreeArea, PositionSkilltreeArea_Focus, 0.2f));
                break;
        }

        UpdateUI();
    }

    private void UpdatePlayerWindow()
    {
        for (int i = 0; i < 4; i++)
        {
            if (i < equippedTalks.Count)
            {
                SlotEqupiedTalks[i].GetComponent<Image>().color = colorTalk;
                SlotEqupiedTalks_Icon[i].SetActive(true);
                SlotEqupiedTalks_Icon[i].GetComponent<Image>().sprite = equippedTalks[i].img;

                if (equippedSkills[currentSlot] == equippedTalks[i])
                {
                    SlotInFocus.transform.localPosition = SlotEqupiedTalks[i].transform.localPosition;
                }
            }

            if (i == equippedTalks.Count)
            {
                SlotEqupiedTalks[i].GetComponent<Image>().color = colorAvailable;
                SlotEqupiedTalks_Icon[i].SetActive(true);
                SlotEqupiedTalks_Icon[i].GetComponent<Image>().sprite = Sprite_SlotAvailable;
            }

            if (i > equippedTalks.Count)
            {
                SlotEqupiedTalks[i].GetComponent<Image>().color = colorDisabled;
                SlotEqupiedTalks_Icon[i].SetActive(false);
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (i < equippedActions.Count)
            {
                Color background = (equippedActions[i].Type == Skill.Category.Action) ? colorAction : colorActiveBuff;

                SlotEqupiedActions[i].GetComponent<Image>().color = background;
                SlotEqupiedActions_Icon[i].SetActive(true);
                SlotEqupiedActions_Icon[i].GetComponent<Image>().sprite = equippedActions[i].img;

                if (equippedSkills[currentSlot] == equippedActions[i])
                {
                    SlotInFocus.transform.localPosition = SlotEqupiedActions[i].transform.localPosition;
                }
            }

            if (i == equippedActions.Count)
            {
                SlotEqupiedActions[i].GetComponent<Image>().color = colorAvailable;
                SlotEqupiedActions_Icon[i].SetActive(true);
                SlotEqupiedActions_Icon[i].GetComponent<Image>().sprite = Sprite_SlotAvailable;
            }

            if (i > equippedActions.Count)
            {
                SlotEqupiedActions[i].GetComponent<Image>().color = colorDisabled;
                SlotEqupiedActions_Icon[i].SetActive(false);
            }
        }

        for (int i = 0; i < 3; i++)
        {
            if (i < equippedPassiveBuffs.Count)
            {
                SlotEqupiedPassiveBuffs[i].GetComponent<Image>().color = colorPassiveBuff;
                SlotEqupiedPassiveBuffs_Icon[i].SetActive(true);
                SlotEqupiedPassiveBuffs_Icon[i].GetComponent<Image>().sprite = equippedPassiveBuffs[i].img;

                if (equippedSkills[currentSlot] == equippedPassiveBuffs[i])
                {
                    SlotInFocus.transform.localPosition = SlotEqupiedPassiveBuffs[i].transform.localPosition;
                }
            }

            if (i == equippedPassiveBuffs.Count)
            {
                SlotEqupiedPassiveBuffs[i].GetComponent<Image>().color = colorAvailable;
                SlotEqupiedPassiveBuffs_Icon[i].SetActive(true);
                SlotEqupiedPassiveBuffs_Icon[i].GetComponent<Image>().sprite = Sprite_SlotAvailable;
            }

            if (i > equippedPassiveBuffs.Count)
            {
                SlotEqupiedPassiveBuffs[i].GetComponent<Image>().color = colorDisabled;
                SlotEqupiedPassiveBuffs_Icon[i].SetActive(false);
            }
        }


    }

    private void UpdatePurse()
    {
        PurseActionXP.GetComponent<Text>().text = actionXP.ToString();
        PurseTalkXP.GetComponent<Text>().text = communicationXP.ToString();
        PurseMoveXP.GetComponent<Text>().text = movementXP.ToString();
        PurseJockerXP.GetComponent<Text>().text = jockerXP.ToString();
    }

    private void DisableMinimap()
    {
        for (int i = 0; i < MinimapCells.GetLength(0); i++)
        {
            for (int j = 0; j < MinimapCells.GetLength(1); j++)
            {
                GameObject go = MinimapCells[i, j];
                if (go != null)
                {
                    go.SetActive(false);
                }
            }
        }
    }

    private void UpdateMinimap()
    {
        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
            pulseCoroutine = null;
        }

        DisableMinimap();

        foreach (Skill skill in allSkills)
        {
            Vector2Int cell = extractCell(skill);

            if (cell.x < 0 || cell.x >= MinimapCells.GetLength(0) || cell.y < 0 || cell.y >= MinimapCells.GetLength(1)) continue;

            GameObject go = MinimapCells[cell.x, cell.y];

            if (go == null) continue;

            go.SetActive(true);

            Color back = Color.gray;

            switch (skill.Type)
            {
                case Skill.Category.Action:
                    back = colorAction;
                    break;
                case Skill.Category.activeBuff:
                    back = colorActiveBuff;
                    break;
                case Skill.Category.passiveBuff:
                    back = colorPassiveBuff;
                    break;
                case Skill.Category.Talk:
                    back = colorTalk;
                    break;
            }

            Image image = go.GetComponent<Image>();

            if (image == null)
            {
                Debug.LogWarning("GameObject does not have an Image component: " + go.name);
                continue;
            }

            back.a = equippedSkills.Contains(skill) ? 1f : 0.35f;
            image.color = back;

            if (equippedSkills[currentSlot] == skill)
            {
                // Start the Coroutine and store the reference
                pulseCoroutine = StartCoroutine(PulseMinimapFocus(go));
            }
        }
    }

    private void UpdateUI()
    {
        UpdatePlayerWindow();
        UpdatePurse();
        UpdateMinimap();
        Vector2Int targetCoords2 = extractCell(equippedSkills[currentSlot]);
        Debug.Log(" target 2 ==>> " + targetCoords2.x + "   " + targetCoords2.y );
        Vector3 targetCoords3 = -1 * CalculateHexagonPosition(targetCoords2);
        Debug.Log(" target 3 ==>> " + targetCoords3.x + "   " + targetCoords3.y );
        
        StartCoroutine(LerpPosition( targetCoords3, 0.5f ));

        WindowSkillTree_ExitButton.SetActive(windowInFocus == WindowInFocus.None);
        WindowSkilltreeShop_ExitButton.SetActive(windowInFocus == WindowInFocus.Shop);
        WindowSkilltreeMinimap_ExitButton.SetActive(windowInFocus == WindowInFocus.MiniMap);
        WindowSkillTreeArea_ExitButton.SetActive(windowInFocus == WindowInFocus.SkillTreeArea);
    }

    private IEnumerator AnimateScale(GameObject window, Vector3 targetScale, float duration)
    {
        Vector3 initialScale = window.transform.localScale;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            window.transform.localScale = Vector3.Lerp(initialScale, targetScale, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        window.transform.localScale = targetScale;
    }

    private IEnumerator AnimatePosition(GameObject window, Vector3 targetPosition, float duration)
    {
        Vector3 initialPosition = window.transform.localPosition;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            window.transform.localPosition = Vector3.Lerp(initialPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        window.transform.localPosition = targetPosition;
    }

    IEnumerator PulseSlotInFocus()
    {
        float pulseDuration = 0.5f;
        Vector3 originalScale = SlotInFocus.localScale;
        float pulseScaleFactor = 0.1f;
        while (true)
        {
            float timeElapsed = 0f;
            while (timeElapsed < pulseDuration)
            {
                timeElapsed += Time.deltaTime;
                float t = Mathf.Sin(timeElapsed * Mathf.PI / pulseDuration);
                SlotInFocus.localScale = originalScale * (1f + t * pulseScaleFactor);
                yield return null;
            }
            SlotInFocus.localScale = originalScale;
        }
    }
    IEnumerator PulseMinimapFocus(GameObject cell)
    {
        float pulseDuration = 1f;
        Vector3 originalScale = new Vector3(1.05f, 1.25f, 1f);
        float pulseScaleFactor = 0.35f;
        while (true)
        {
            float timeElapsed = 0f;
            while (timeElapsed < pulseDuration)
            {
                timeElapsed += Time.deltaTime;
                float t = Mathf.Sin(timeElapsed * Mathf.PI / pulseDuration);
                cell.transform.localScale = originalScale * (1f + t * pulseScaleFactor);
                yield return null;
            }
            cell.transform.localScale = originalScale;
        }
    }

    private GameObject[] skilltreeHexagons;
    public GameObject defaultHexagonPrefab;

    private void PopulateSkilltreeArea()
    {
        skilltreeHexagons = new GameObject[allSkills.Length];

        for (int i = 0; i < allSkills.Length; i++)
        {
            Skill skill = allSkills[i];
            GameObject hexagon = Instantiate(defaultHexagonPrefab, SkillRoot);

            hexagon.name = skill.name;

            Vector2Int position = extractCell(skill);
            hexagon.transform.localPosition = CalculateHexagonPosition(position);

            SetHexagonData(hexagon, skill);

            skilltreeHexagons[i] = hexagon;
        }
    }

    private Vector3 CalculateHexagonPosition(Vector2Int position)
    {
        float columnVerticalOffset = -105f;
        float columnHorizontalOffset = 54f;

        float averageColDistance = 178f;
        float averageRowDistance = 20f;

        float correcturHorizontal = 24f;
        float correrturVertical = 52f;

        float x = position.y * columnHorizontalOffset;
        float y = position.y * columnVerticalOffset;

        x += position.x * averageColDistance;
        y += position.x * averageRowDistance;

        if (position.x % 2 != 0)
        {
            x += correcturHorizontal;
            y -= correrturVertical;
        }
        return new Vector3(x, y, 0);
    }


    private IEnumerator LerpPosition(Vector3 targetPosition, float speed)
    {
        while (Vector3.Distance(SkillRoot.localPosition, targetPosition) > 0.01f)
        {
            SkillRoot.localPosition = Vector3.Lerp(SkillRoot.localPosition, targetPosition, Time.deltaTime * speed);
            yield return null;
        }
        SkillRoot.localPosition = targetPosition;
    }

    private IEnumerator LerpScale(Vector3 targetScale, float speed)
    {
        while (Vector3.Distance(SkillRoot.localScale, targetScale) > 0.01f)
        {
            Scaler.localScale = Vector3.Lerp(SkillRoot.localScale, targetScale, Time.deltaTime * speed);
            yield return null;
        }
        SkillRoot.localScale = targetScale;

    }

    private Vector3 GetTargetPosition(Transform skill)
    {
        // Implement your logic to get the new target position for each skill here.
        // This is just a placeholder and should be replaced with actual logic.
        return skill.localPosition;
    }

    private void SetHexagonData(GameObject hexagon, Skill skill)
    {
        hexagon.transform.Find("Focus").gameObject.SetActive(equippedSkills[currentSlot].name == skill.name);
        hexagon.transform.Find("Executed").gameObject.SetActive(skill.wasExecuded && !skill.wasSuccessfull);
        hexagon.transform.Find("Succseeded").gameObject.SetActive(!skill.wasExecuded && skill.wasSuccessfull);
        hexagon.transform.Find("Bubble").gameObject.SetActive(skill.Type == Skill.Category.Talk);
        hexagon.transform.Find("Topic").gameObject.SetActive(skill.Type == Skill.Category.Talk);
        hexagon.transform.Find("Skill").gameObject.SetActive(skill.Type != Skill.Category.Talk);
        hexagon.transform.Find("Knob").gameObject.SetActive(skill.Type != Skill.Category.Talk);

        hexagon.transform.Find("Topic").gameObject.GetComponent<Image>().sprite = skill.img;
        hexagon.transform.Find("Skill").gameObject.GetComponent<Image>().sprite = skill.img;

        Image hexagonImage = hexagon.transform.Find("Knob").gameObject.GetComponent<Image>();

        switch (skill.Type)
        {
            case Skill.Category.Action:
                hexagonImage.color = colorAction;
                break;
            case Skill.Category.activeBuff:
                hexagonImage.color = colorActiveBuff;
                break;
            case Skill.Category.passiveBuff:
                hexagonImage.color = colorPassiveBuff;
                break;
        }
    }
    private void UpdateSkilltreeArea()
    {
        foreach (GameObject hexagon in skilltreeHexagons)
        {
            Skill skill = allSkills.First(s => s.name == hexagon.name);
            Vector2Int position = extractCell(skill);
            Vector3 targetPosition = CalculateHexagonPosition(position);

            StartCoroutine(AnimatePosition(hexagon, targetPosition, 0.5f));
        }
    }

    private IEnumerator AnimateHexagonPosition(GameObject hexagon, Vector3 targetPosition, float duration)
    {
        Vector3 initialPosition = hexagon.transform.localPosition;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            hexagon.transform.localPosition = Vector3.Lerp(initialPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        hexagon.transform.localPosition = targetPosition;
    }

}
