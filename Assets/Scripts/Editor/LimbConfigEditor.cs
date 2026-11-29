#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(CharacterAnimationConfig))]
public class LimbConfigEditor : Editor
{
    public override void OnInspectorGUI()
    {
        CharacterAnimationConfig config = (CharacterAnimationConfig)target;

        DrawDefaultInspector();

        if (GUILayout.Button("Open Animation Tweaker Window"))
        {
            AnimationTweakerWindow.Open();
        }

        if (GUILayout.Button("Store Changes"))
        {
            EditorUtility.SetDirty(config);
            Debug.Log("CharacterAnimationConfig marked as dirty!");
        }
    }
}
#endif

