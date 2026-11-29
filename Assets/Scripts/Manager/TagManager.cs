using UnityEngine;

public static class TagManager
{
    private const string GameStateTagPrefix = "GameState_";
    private const string AlwaysTag = "Always";
    private const string NeverTag = "Never";

    public static GameObject FindGameObjectWithTag(string tag)
    {
        GameObject result = GameObject.FindWithTag(tag);
        if (result != null) return result;

        foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>(true))
        {
            if (obj.tag == tag) return obj;
        }

        Debug.LogError($"GameObject with tag \"{tag}\" was not found.");
        return null;
    }

    public static void ActivateForState(string sceneTag, string playerTag)
    {
        foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>(true))
        {
            if (obj.CompareTag(NeverTag))
            {
                obj.SetActive(false);
                continue;
            }

            if (obj.CompareTag(AlwaysTag))
            {
                obj.SetActive(true);
                continue;
            }

            if (obj.CompareTag(sceneTag) || obj.CompareTag(playerTag))
            {
                obj.SetActive(true);
                continue;
            }

            if (obj.tag.StartsWith(GameStateTagPrefix))
            {
                obj.SetActive(false);
            }
        }
    }
}
