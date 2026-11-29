using UnityEngine;
using UnityEngine.UI;

public class VPUiManager : MonoBehaviour
{
    public Text exploreVPText;
    public Text cookingVPText;
    public Text skillsVPText;
    public Image pieChartImage;
    public Transform detailedTableContent;
    public GameObject tableEntryPrefab;

    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        // Update VP text
        exploreVPText.text = "Explore: " + VPManager.Instance.CurrentVP["Explore_Africa"] + "/" + VPManager.Instance.PossibleVP["Explore_Africa"];
        cookingVPText.text = "Cooking: " + VPManager.Instance.CurrentVP["Cooking_Breakfast"] + "/" + VPManager.Instance.PossibleVP["Cooking_Breakfast"];
        skillsVPText.text = "Skills: " + VPManager.Instance.CurrentVP["Skills_Action"] + "/" + VPManager.Instance.PossibleVP["Skills_Action"];

        // Update pie chart (example, implementation will vary)
        UpdatePieChart();

        // Update detailed table
        foreach (Transform child in detailedTableContent)
        {
            Destroy(child.gameObject);
        }
        PopulateDetailedTable();
    }

    private void UpdatePieChart()
    {
        // Implement pie chart update logic here
    }

    private void PopulateDetailedTable()
    {
        // Populate the table with entries
        foreach (var vp in VPManager.Instance.CurrentVP)
        {
            var entry = Instantiate(tableEntryPrefab, detailedTableContent);
            var entryText = entry.GetComponentInChildren<Text>();
            entryText.text = vp.Key + ": " + vp.Value + "/" + VPManager.Instance.PossibleVP[vp.Key];
        }
    }
}

