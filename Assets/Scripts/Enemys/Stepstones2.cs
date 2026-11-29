using UnityEngine;
using System.Collections.Generic;

public class Stepstones2 : MonoBehaviour
{
    public enum pondType { DeepBlue, Swampy, Icy, LightBlue }
    public pondType type = pondType.DeepBlue;

    public GameObject[] permanentStones;

    private SpriteRenderer spriteRenderer;
    public int screenIndex = 0;
    private int stepstoneCount = 0;

    private float pondSize = 5.0f;
    private float offset = 0.0f;

    private int stoneType = 0;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ApplyPondType(type);

        Vector3[] skippedStepstones = RandomizeAndTrackSkipped();
        Debug.Log($"Skipped stepstones at: {string.Join(", ", skippedStepstones)}");
    }

    public Vector3[] RandomizeAndTrackSkipped()
    {
        stepstoneCount = SeededRandom.GetRandomIntInRange(1, 4);
        pondSize = stepstoneCount switch
        {
            1 => SeededRandom.GetRandomFloatInRange(5.0f, 6.5f),
            2 => SeededRandom.GetRandomFloatInRange(6.0f, 7.5f),
            _ => SeededRandom.GetRandomFloatInRange(7.0f, 8.5f),
        };

        transform.localScale = new Vector3(pondSize, 1.75f, 1.0f);
        transform.localPosition += new Vector3(offset, 0, 0);

        stoneType = SeededRandom.GetRandomIntInRange(0, permanentStones.Length);

        List<Vector3> skippedStepstones = new List<Vector3>();

        for (int i = 0; i < stepstoneCount; i++)
        {

            float posX = CalculateStepstonePosition(i, stepstoneCount);
            if (SeededRandom.GetRandomFloat() > 0.3f)
            {
                Vector3 skippedPosition = new Vector3(posX, 0.5f, 0.00f);
                skippedStepstones.Add(transform.position + skippedPosition);
                Debug.Log($"Skipped stepstone at {skippedPosition}");
            }
            else
            {
                PlacePermanentStones(i, posX);
            }
        }
        return skippedStepstones.ToArray();
    }
    private float CalculateStepstonePosition(int currentStepstone, int totalStepstones)
    {
        if (totalStepstones == 1)
        {
            return 0.0f + SeededRandom.GetRandomFloatInRange(-0.5f, 0.5f);
        }
        float fraction = (currentStepstone + 1) / (float)(totalStepstones + 1);

        return (-0.5f * transform.localScale.x) + (fraction * transform.localScale.x);
    }

    private void PlacePermanentStones(int index, float posX)
    {
        GameObject gO_Stepstone = GameObject.Instantiate(GetRandomPrefab("Prefabs/Obstacles/Stepstones"));
        string name = "Stepstone_" + (index + 1) + "/" + stepstoneCount;
        gO_Stepstone.name = name;
        gO_Stepstone.transform.SetParent(transform);
        SpriteRenderer renderer = gO_Stepstone.GetComponent<SpriteRenderer>();
        renderer.sortingLayerName = "Enemys_Back";
        renderer.sortingOrder = 755;
        gO_Stepstone.transform.localScale = new Vector3(1.25f, 1.25f, 1f);
        gO_Stepstone.transform.localPosition = new Vector3(posX, 0.5f, 0.00f);
    }

    public void ApplyPondType(pondType newType)
    {
        type = newType;
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        switch (type)
        {
            case pondType.DeepBlue:
                spriteRenderer.color = new Color(0.0f, 0.3f, 0.5f, 1f); // Deeper, darker blue
                break;
            case pondType.Swampy:
                spriteRenderer.color = new Color(0.4f, 0.35f, 0.2f, 1f); // Muddier brownish-green
                break;
            case pondType.Icy:
                spriteRenderer.color = new Color(0.7f, 0.85f, 1.0f, 1.0f); // Cool, frosty blue
                break;
            case pondType.LightBlue:
                spriteRenderer.color = new Color(0.6f, 0.8f, 1.0f, 1.0f); // Bright, sky-like blue
                break;
        }
    }
    private GameObject GetRandomPrefab(string prefabFolderName)
    {
        GameObject[] myPrefab = Resources.LoadAll<GameObject>(prefabFolderName);
        if (myPrefab.Length == 0)
        {
            Debug.LogError("No prefabs found in the specified folder: " + prefabFolderName);
            return null;
        }
        int randomIndex = Random.Range(0, myPrefab.Length);
        GameObject selectedEdgeCoverPrefab = Instantiate(myPrefab[randomIndex]);

        return selectedEdgeCoverPrefab;
    }
}

