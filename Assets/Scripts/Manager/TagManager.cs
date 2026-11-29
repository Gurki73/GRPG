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
        var log = new System.Text.StringBuilder();
        log.AppendLine($"[TagManager] ActivateForState scene='{sceneTag}' player='{playerTag}'");

        foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>(true))
        {
            if (obj.CompareTag(NeverTag))
            {
                log.AppendLine($"Never -> off: {obj.name} (was {obj.activeSelf})");
                obj.SetActive(false);
                continue;
            }

            if (obj.CompareTag(AlwaysTag))
            {
                log.AppendLine($"Always -> on: {obj.name} (was {obj.activeSelf})");
                obj.SetActive(true);
                continue;
            }

            if (obj.CompareTag(sceneTag) || obj.CompareTag(playerTag))
            {
                log.AppendLine($"match -> on: {obj.name} (tag {obj.tag}, was {obj.activeSelf})");
                obj.SetActive(true);
                continue;
            }

            if (obj.tag.StartsWith(GameStateTagPrefix))
            {
                log.AppendLine($"GameState_ -> off: {obj.name} (tag {obj.tag})");
                obj.SetActive(false);
            }
        }

        Debug.Log(log.ToString());
    }
}
