using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(TagSelectorAttribute))]
public class TagSelectorDrawer : PropertyDrawer
{
    // Define the prefix to filter tags
    private const string TagPrefix = "GameState_";

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType == SerializedPropertyType.String)
        {
            // Get all tags
            string[] allTags = UnityEditorInternal.InternalEditorUtility.tags;

            // Filter tags by prefix "GameState_"
            string[] filteredTags = System.Array.FindAll(allTags, tag => tag.StartsWith(TagPrefix));

            // Get the currently selected tag
            int index = System.Array.IndexOf(filteredTags, property.stringValue);
            if (index == -1) index = 0;

            // Display the filtered tag list in a dropdown
            index = EditorGUI.Popup(position, label.text, index, filteredTags);

            // Update the property value with the selected tag
            property.stringValue = filteredTags[index];
        }
        else
        {
            EditorGUI.PropertyField(position, property, label);
        }
    }
}
