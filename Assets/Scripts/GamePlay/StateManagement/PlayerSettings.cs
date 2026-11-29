using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/PlayerSettings")]
public class PlayerSettings : ScriptableObject
{
    public string playerTag;
    public bool isPlayerVisible;
}
