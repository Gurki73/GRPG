using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/SceneSettings")]
public class SceneSettings : ScriptableObject
{
    public string sceneTag;
    public bool isBackgroundBlured;
    public bool showSky;
    public bool isZoom;
    public bool isPan;
    public bool isCityMode;
}
