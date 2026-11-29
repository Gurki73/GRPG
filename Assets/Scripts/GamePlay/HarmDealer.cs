using UnityEngine;

public class HarmDealer : MonoBehaviour
{
    [Range(0, 3)] public int HarmDealt;
    [Range(1f, 2f)] public float TimeProgressionPenalty;
    [Range(0, 3)] public int DirtDealt;

    public ScriptableObject[] Loot;
    public bool alreadyLooted;
}
