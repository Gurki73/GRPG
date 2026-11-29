using UnityEngine;
using UnityEditor;

public class Char
{

}

[CustomEditor(typeof(Char))]
public class Char_Editor : Editor
{
    public override void OnInspectorGUI()
    {
        // base.OnInspectorGUI();

        GUILayout.BeginHorizontal();

            // Char.Value  = EditorGUILayou.Slider ("Value Text", Char.value, 1f, 2f);

            if (GUILayout.Button("Update"))
            {   
                // Char myChar = (Char) target;

                Debug.Log("we pressed button");
            }

            if (GUILayout.Button("Other"))
            {   
                // Char myChar = (Char) target;

                Debug.Log("we pressed other button");
            }

        GUILayout.EndHorizontal();
    }
}
