using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AudioClipThemeMapping", menuName = "Ambiente Sound/AudioClipThemeMapping", order = 1)]
public class AudioClipThemeMapping : ScriptableObject
{
    public enum AmbientTheme { cold, hot, danger, frolock, happy, busy};
    [Serializable]
    public class ClipThemePair
    {
        public AudioClip clip;
        public List<AmbientTheme> themes;
    }

    public List<ClipThemePair> clipThemePairs = new List<ClipThemePair>();
}
