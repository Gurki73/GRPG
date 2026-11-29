using UnityEditor;
using UnityEngine;
using System.Collections.Generic;


public class Skill_Editor : EditorWindow
{
    private List<Skill> unassignedSkills;
    private Skill[] skills;
    // private int selectedIndex = 0;
    private int gridSize = 13;
    private Skill[][] matrix;
    private bool fetchFromPool = false;
    private Skill selectedForMouseSwap;

    private enum SortCategory
    {
        Rudeness,
        Aggressiveness,
        Intelligence
    }
  
    private SortCategory sortBy = SortCategory.Rudeness;

    [MenuItem("Tools/Skill Editor")]
    public static void ShowWindow()
    {
        GetWindow<Skill_Editor>("Skill Editor");
    }

    private Skill[] PopulateSkillsArray()
    {
        List<Skill> assignedSkills = new List<Skill>();
        unassignedSkills = new List<Skill>();

        Skill[] allSkills = Resources.LoadAll<Skill>("Skills");

        foreach (Skill skill in allSkills)
        {
            bool isAssigned = false;
            switch (sortBy)
            {
                case SortCategory.Aggressiveness:
                    isAssigned = skill.isActivenessAssigned;
                    break;
                case SortCategory.Intelligence:
                    isAssigned = skill.isIntelligenceAssigned;
                    break;
                case SortCategory.Rudeness:
                    isAssigned = skill.isRudenessAssigned;
                    break;
            }
            if (isAssigned)
            {
                assignedSkills.Add(skill);
            }
            else
            {
                unassignedSkills.Add(skill);
            }
        }
        return assignedSkills.ToArray();
    }
    
    private void Reset()
    {
        skills = PopulateSkillsArray();
        matrix = new Skill[gridSize][];
        for (int i = 0; i < gridSize; i++)
        {
            matrix[i] = new Skill[gridSize];
        }
        SortSkills();
        writeSkills();
        OnGUI();
    }

    private void OnEnable()
    {
        Reset();
    }

    private void DrawPool()
    {
        int skillsPerRow = 8;  // Set how many skills you want per row

        for (int i = 0; i < unassignedSkills.Count; i += skillsPerRow)
        {
            EditorGUILayout.BeginHorizontal();

            for (int j = i; j < i + skillsPerRow && j < unassignedSkills.Count; j++)
            {
                Skill skillInSlot = unassignedSkills[j];

                if (skillInSlot == null)
                {
                    if (GUILayout.Button("", GUILayout.Width(66), GUILayout.Height(66)))
                    {
                        HandleSkillClick(null, -1, -1);  // Row and Col are not relevant here
                    }
                    continue;
                }

                Sprite skillIcon = skillInSlot.img;
                EditorGUILayout.BeginVertical(GUILayout.Width(72), GUILayout.Height(72));

                if (skillIcon != null)
                {
                    Texture2D iconTexture = SpriteToTexture(skillIcon);

                    Color backgroundColor = Color.white;
                    if (skillInSlot.Type == Skill.Category.Action)
                    {
                        backgroundColor = new Color(1f, 0.8f, 0.8f);
                    }
                    else if (skillInSlot.Type == Skill.Category.activeBuff)
                    {
                        backgroundColor = new Color(0.8f, 1f, 0.8f);
                    }
                    else if (skillInSlot.Type == Skill.Category.passiveBuff)
                    {
                        backgroundColor = new Color(0.4f, 0.4f, 0.4f);
                    }
                    if (skillInSlot == selectedForMouseSwap)
                    {
                        backgroundColor = new Color(0.0f, 0.0f, 1.0f);
                    }

                    GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                    buttonStyle.normal.background = MakeTex(2, 2, backgroundColor);

                    if (GUILayout.Button(iconTexture, buttonStyle, GUILayout.Width(64), GUILayout.Height(64)))
                    {
                        // selectedIndex = unassignedSkills.IndexOf(skillInSlot);
                        if (skillInSlot == selectedForMouseSwap)
                        {
                            selectedForMouseSwap = null;
                            fetchFromPool = false;
                        }
                        else
                        {
                            if (selectedForMouseSwap == null)
                            {
                                selectedForMouseSwap = skillInSlot;
                                fetchFromPool = true;
                            }
                            else
                            {
                                selectedForMouseSwap = null;
                                fetchFromPool = false;
                            }
                        }
                    }
                }
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndHorizontal();
        }
    }


    private void DrawTable()
    {
        EditorGUILayout.LabelField(" Current Selection ==> " + sortBy);

        for (int row = 0; row < gridSize; row++)
        {
            EditorGUILayout.BeginHorizontal();

            for (int col = 0; col < gridSize; col++)
            {
                Skill skillInSlot = matrix[row][col];

                if (skillInSlot == null)
                {
                    DrawEmptySlot(row, col);
                }
                else
                {
                    DrawSkillSlot(skillInSlot, row, col);
                }
            }

            EditorGUILayout.EndHorizontal();
        }
    }

    private void DrawEmptySlot(int row, int col)
    {
        if (GUILayout.Button("", GUILayout.Width(66), GUILayout.Height(66)))
        {
            HandleSkillClick(null, row, col);
        }
    }

    private void DrawSkillSlot(Skill skill, int row, int col)
    {
        Sprite skillIcon = skill.img;
        EditorGUILayout.BeginVertical(GUILayout.Width(72), GUILayout.Height(72));

        if (skillIcon != null)
        {
            DrawSkillButton(skill, skillIcon, row, col);
        }
        else
        {
            DrawEmptySkillButton(skill, row, col);
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawSkillButton(Skill skill, Sprite skillIcon, int row, int col)
    {
        Texture2D iconTexture = SpriteToTexture(skillIcon);
        Color backgroundColor = GetSkillBackgroundColor(skill);
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            normal = { background = MakeTex(2, 2, backgroundColor) }
        };

        if (GUILayout.Button(iconTexture, buttonStyle, GUILayout.Width(64), GUILayout.Height(64)))
        {
            HandleSkillButtonClick(skill, row, col);
        }
    }

    private void DrawEmptySkillButton(Skill skill, int row, int col)
    {
        Color backgroundColor = Color.red;
        if (selectedForMouseSwap != null && selectedForMouseSwap.Type == Skill.Category.Action)
        {
            backgroundColor = new Color(1f, 0.8f, 0.8f);
        }
        else if (selectedForMouseSwap != null && selectedForMouseSwap.Type == Skill.Category.activeBuff)
        {
            backgroundColor = new Color(0.8f, 1f, 0.8f);
        }

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            normal = { background = MakeTex(2, 2, backgroundColor) }
        };

        if (GUILayout.Button("", buttonStyle, GUILayout.Width(64), GUILayout.Height(64)))
        {
            HandleSkillClick(null, row, col);
        }
    }

    private Color GetSkillBackgroundColor(Skill skill)
    {
        Color backgroundColor = Color.white;
        if (skill.Type == Skill.Category.Action)
        {
            backgroundColor = new Color(1f, 0.8f, 0.8f);
        }
        else if (skill.Type == Skill.Category.activeBuff)
        {
            backgroundColor = new Color(0.8f, 1f, 0.8f);
        }
        else if (skill.Type == Skill.Category.passiveBuff)
        {
            backgroundColor = new Color(0.4f, 0.4f, 0.4f);
        }
        if (skill == selectedForMouseSwap)
        {
            backgroundColor = new Color(0.0f, 0.0f, 1.0f);
        }
        return backgroundColor;
    }

    private void HandleSkillButtonClick(Skill skill, int row, int col)
    {
        // selectedIndex = System.Array.IndexOf(skills, skill);

        if (skill == selectedForMouseSwap)
        {
            selectedForMouseSwap = null;
        }
        else
        {
            if (selectedForMouseSwap == null)
            {
                selectedForMouseSwap = skill;
            }
            else
            {
                PerformSkillSwap(skill, row, col);
            }
        }
    }

    private void PerformSkillSwap(Skill skill, int row, int col)
    {
        if (fetchFromPool)
        {
            SwapFromPool(row, col);
        }
        else
        {
            for (int r = 0; r < gridSize; r++)
            {
                for (int c = 0; c < gridSize; c++)
                {
                    if (matrix[r][c] == selectedForMouseSwap)
                    {
                        SwapSkills(row, col, r, c);
                        selectedForMouseSwap = null;
                        return;
                    }
                }
            }
        }
    }

    private void SwapFromPool(int row, int col)
    {
        switch (sortBy)
        {
            case SortCategory.Rudeness:
                selectedForMouseSwap.isRudenessAssigned = true;
                break;
            case SortCategory.Aggressiveness:
                selectedForMouseSwap.isActivenessAssigned = true;
                break;
            case SortCategory.Intelligence:
                selectedForMouseSwap.isIntelligenceAssigned = true;
                break;
        }

        matrix[row][col] = selectedForMouseSwap;
        selectedForMouseSwap = null;
        fetchFromPool = false;
        Reset();
    }

    private void SwapSkills(int row, int col, int targetRow, int targetCol)
    {
        if (row < 0) return;
        if (col < 0) return;
        if (targetCol < 0) return;
        if (targetRow < 0) return;

        Skill temp = matrix[row][col];
        matrix[row][col] = matrix[targetRow][targetCol];
        matrix[targetRow][targetCol] = temp;
    }


    private void HandleSkillClick(Skill clickedSkill, int row, int col)
    {

        if (clickedSkill == selectedForMouseSwap)
        {
            selectedForMouseSwap = null;
            return;
        }

        if (selectedForMouseSwap == null)
        {
            selectedForMouseSwap = clickedSkill;
            return;
        }

        int selectedRow = -1;
        int selectedCol = -1;

        for (int r = 0; r < gridSize; r++)
        {
            for (int c = 0; c < gridSize; c++)
            {
                if (matrix[r][c] == selectedForMouseSwap)
                {
                    selectedRow = r;
                    selectedCol = c;
                    break;
                }
            }
            if (selectedRow != -1) break;
        }
        if (!(selectedCol < 0) && !(selectedRow < 0)) return;

        if (row == -1 && col == -1)
        {
            SwapFromPool(row, col);
            return;
        }
        SwapSkills(row, col, selectedRow, selectedCol);
        selectedForMouseSwap = null;
    }

    private void DrawPanel()
    {
        EditorGUILayout.BeginHorizontal();


        if (GUILayout.Button("Rudness"))
        {
            sortBy = SortCategory.Rudeness;
            SortSkills();
            OnGUI();
        }
        if (GUILayout.Button("Aggressiveness"))
        {
            sortBy = SortCategory.Aggressiveness;
            SortSkills();
            OnGUI();
        }
        if (GUILayout.Button("Intelligence"))
        {
            sortBy = SortCategory.Intelligence;
            SortSkills();
            OnGUI();
        }
        EditorGUILayout.EndHorizontal();

        if (selectedForMouseSwap != null)
        {
            Skill selectedSkill = selectedForMouseSwap;
            EditorGUILayout.LabelField("Selected Skill: " + selectedSkill.name);
            EditorGUI.indentLevel++;

            EditorGUI.BeginChangeCheck();

            selectedSkill.img = (Sprite)EditorGUILayout.ObjectField("Image", selectedSkill.img, typeof(Sprite), false);
            selectedSkill.Type = (Skill.Category)EditorGUILayout.EnumPopup("Category", selectedSkill.Type);

            if (selectedSkill.Type == Skill.Category.Talk)
            {
                selectedSkill.communicationTopic = (Skill.Topic)EditorGUILayout.EnumPopup("Topic", selectedSkill.communicationTopic);

                EditorGUILayout.Space(20);

                Dictionary<Skill.Topic, int> topicStatistics = CalculateTopicStatistics();
                foreach (var entry in topicStatistics)
                {
                    EditorGUILayout.LabelField(entry.Key.ToString() + ": " + entry.Value);
                }
                EditorGUILayout.Space(20);
            }

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(selectedSkill);
            }

            EditorGUILayout.Space(20);

            if (sortBy == SortCategory.Rudeness)
            {
                EditorGUILayout.Space(8);
                selectedSkill.Rudeness = EditorGUILayout.IntSlider("Rudeness", selectedSkill.Rudeness, -6, 6);
                selectedSkill.SubRudeness = EditorGUILayout.IntSlider("SubRudeness", selectedSkill.SubRudeness, -6, 6);
                selectedSkill.isRudenessAssigned = EditorGUILayout.Toggle("Is Rudeness Assigned", selectedSkill.isRudenessAssigned);
                EditorUtility.SetDirty(selectedSkill);
            }
            if (sortBy == SortCategory.Intelligence)
            {
                EditorGUILayout.Space(8);
                selectedSkill.Intelligence = EditorGUILayout.IntSlider("Intelligence", selectedSkill.Intelligence, -6, 6);
                selectedSkill.SubIntelligence = EditorGUILayout.IntSlider("SubIntelligence", selectedSkill.SubIntelligence, -6, 6);
                selectedSkill.isIntelligenceAssigned = EditorGUILayout.Toggle("Is Rudeness Assigned", selectedSkill.isIntelligenceAssigned);
                EditorUtility.SetDirty(selectedSkill);
            }
            if (sortBy == SortCategory.Aggressiveness)
            {
                EditorGUILayout.Space(8);
                selectedSkill.Agressivness = EditorGUILayout.IntSlider("Aggressiveness", selectedSkill.Agressivness, -6, 6);
                selectedSkill.SubAgressivness = EditorGUILayout.IntSlider("SubAggressiveness", selectedSkill.SubAgressivness, -6, 6);
                selectedSkill.isActivenessAssigned = EditorGUILayout.Toggle("Is Rudeness Assigned", selectedSkill.isActivenessAssigned);
                EditorUtility.SetDirty(selectedSkill);
            }
        }
        else
        {
            EditorGUILayout.LabelField("No skill selected.");
        }
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Refresh"))
        {
            Reset();
        }
        EditorGUILayout.EndHorizontal();
    }

    private void OnGUI()
    {
        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.BeginVertical(GUILayout.Width(position.width * 0.17f));
        DrawPanel();
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(GUILayout.Width(position.width * 0.50f));
        DrawTable();
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(GUILayout.Width(position.width * 0.33f));
        DrawPool();
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();
    }

    private void writeSkills()
    {
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                if (matrix[i][j] == null)
                {
                    continue;
                }
                switch (sortBy)
                {
                    case SortCategory.Rudeness:
                        matrix[i][j].Rudeness = j - 6;
                        matrix[i][j].SubRudeness = i - 6;
                        break;
                    case SortCategory.Intelligence:
                        matrix[i][j].Intelligence = j - 6;
                        matrix[i][j].SubIntelligence = i - 6;
                        break;
                    case SortCategory.Aggressiveness:
                        matrix[i][j].Agressivness = j - 6;
                        matrix[i][j].SubAgressivness = i - 6;
                        break;
                }
                EditorUtility.SetDirty(matrix[i][j]);
            }
        }
    }

    private void SortSkills()
    {
        Skill[] sortedSkills = new Skill[skills.Length];
        skills.CopyTo(sortedSkills, 0);

        switch (sortBy)
        {
            case SortCategory.Rudeness:
                System.Array.Sort(sortedSkills, CompareSkillsByRudeness);
                break;
            case SortCategory.Intelligence:
                System.Array.Sort(sortedSkills, CompareSkillsByIntelligence);
                break;
            case SortCategory.Aggressiveness:
                System.Array.Sort(sortedSkills, CompareSkillsByAggressiveness);
                break;
        }

        ClearMatrix();

        foreach (Skill skill in sortedSkills)
        {
            AssignSkillToMatrix(skill);
        }
        EditorUtility.SetDirty(this);
    }

    private int CompareSkillsByRudeness(Skill a, Skill b)
    {
        int columnA = a.Rudeness + 6;
        int rowA = a.SubRudeness + 6;
        int columnB = b.Rudeness + 6;
        int rowB = b.SubRudeness + 6;
        return rowA == rowB ? columnA - columnB : rowA - rowB;
    }

    private int CompareSkillsByIntelligence(Skill a, Skill b)
    {
        int columnA = a.Intelligence + 6;
        int rowA = a.SubIntelligence + 6;
        int columnB = b.Intelligence + 6;
        int rowB = b.SubIntelligence + 6;
        return rowA == rowB ? columnA - columnB : rowA - rowB;
    }

    private int CompareSkillsByAggressiveness(Skill a, Skill b)
    {
        int columnA = a.Agressivness + 6;
        int rowA = a.SubAgressivness + 6;
        int columnB = b.Agressivness + 6;
        int rowB = b.SubAgressivness + 6;
        return rowA == rowB ? columnA - columnB : rowA - rowB;
    }

    private void ClearMatrix()
    {
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                matrix[i][j] = null;
            }
        }
    }

    private void AssignSkillToMatrix(Skill skill)
    {
        int row = -1;
        int column = -1;

        switch (sortBy)
        {
            case SortCategory.Rudeness:
                column = skill.Rudeness + 6;
                row = skill.SubRudeness + 6;
                break;
            case SortCategory.Intelligence:
                column = skill.Intelligence + 6;
                row = skill.SubIntelligence + 6;
                break;
            case SortCategory.Aggressiveness:
                column = skill.Agressivness + 6;
                row = skill.SubAgressivness + 6;
                break;
        }

        while (matrix[row][column] != null)
        {
            row = (row + 1) % gridSize;
            if (row == 0)
            {
                column = (column + 1) % gridSize;
            }
        }
        matrix[row][column] = skill;
    }

    private Texture2D SpriteToTexture(Sprite sprite)
    {
        if (sprite == null)
        {
            Debug.LogError("Sprite is null.");
            return null;
        }

        if (!sprite.texture.isReadable)
        {
            Debug.LogError("SPRITE TO TEXTURE Texture is not readable." + sprite.name);
            return null;
        }

        Texture2D texture = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);
        try
        {
            texture.SetPixels(sprite.texture.GetPixels((int)sprite.rect.x, (int)sprite.rect.y, (int)sprite.rect.width, (int)sprite.rect.height));
            texture.Apply();
        }
        catch (System.Exception e)
        {
            Debug.LogError(" +++ Error +++ converting Sprite to Texture2D: " + e.Message);
            return null;
        }

        return texture;
    }

    private Texture2D MakeTex(int width, int height, Color color)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
        {
            pix[i] = color;
        }
        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }

    private Dictionary<Skill.Topic, int> CalculateTopicStatistics()
    {
        Dictionary<Skill.Topic, int> topicCounts = new Dictionary<Skill.Topic, int>();

        foreach (Skill.Topic topic in System.Enum.GetValues(typeof(Skill.Topic)))
        {
            topicCounts[topic] = 0;
        }

        foreach (Skill skill in skills)
        {
            if (skill.Type == Skill.Category.Talk)
            {
                topicCounts[skill.communicationTopic]++;
            }
        }

        return topicCounts;
    }

}
