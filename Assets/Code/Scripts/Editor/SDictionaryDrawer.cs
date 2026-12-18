
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SDictionary<,>), true)]
public class SDictionaryDrawer : PropertyDrawer
{
    private const float ButtonWidth = 22f;
    private const float Spacing = 4f;

    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var array = property.FindPropertyRelative("m_array");

        if (array == null)
        {
            EditorGUI.LabelField(position, label.text, "Array not found");
            EditorGUI.EndProperty();
            return;
        }

        property.isExpanded = EditorGUI.Foldout(
            new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight),
            property.isExpanded,
            $"{label.text} ({array.arraySize})",
            true
        );

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;

            float y = position.y + EditorGUIUtility.singleLineHeight + Spacing;

            for (int i = 0; i < array.arraySize; i++)
            {
                var element = array.GetArrayElementAtIndex(i);

                var key = element.FindPropertyRelative("key");
                var value = element.FindPropertyRelative("value");

                float height = EditorGUI.GetPropertyHeight(
                    key, GUIContent.none, true);

                height = Mathf.Max(height,
                    EditorGUI.GetPropertyHeight(value, GUIContent.none, true));

                Rect row = new Rect(
                    position.x,
                    y,
                    position.width,
                    height
                );

                float availableWidth = row.width - ButtonWidth - Spacing;

                Rect keyRect = new Rect(
                    row.x,
                    row.y,
                    availableWidth * 0.4f,
                    height
                );

                Rect valueRect = new Rect(
                    keyRect.xMax + Spacing,
                    row.y,
                    availableWidth * 0.6f - Spacing,
                    height
                );

                Rect removeRect = new Rect(
                    row.xMax - ButtonWidth,
                    row.y,
                    ButtonWidth,
                    EditorGUIUtility.singleLineHeight
                );

                EditorGUI.PropertyField(keyRect, key, GUIContent.none, true);
                EditorGUI.PropertyField(valueRect, value, GUIContent.none, true);

                if (GUI.Button(removeRect, "-"))
                {
                    array.DeleteArrayElementAtIndex(i);
                    break;
                }

                y += height + Spacing;
            }

            // Add button
            Rect addRect = new Rect(
                position.x,
                y,
                position.width,
                EditorGUIUtility.singleLineHeight
            );

            if (GUI.Button(addRect, "Add Element"))
            {
                array.arraySize++;
            }

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight;

        if (!property.isExpanded)
            return height;

        var array = property.FindPropertyRelative("m_array");

        if (array == null)
            return height;

        height += Spacing;

        for (int i = 0; i < array.arraySize; i++)
        {
            var element = array.GetArrayElementAtIndex(i);

            var key = element.FindPropertyRelative("key");
            var value = element.FindPropertyRelative("value");

            float elementHeight = Mathf.Max(
                EditorGUI.GetPropertyHeight(key, GUIContent.none, true),
                EditorGUI.GetPropertyHeight(value, GUIContent.none, true)
            );

            height += elementHeight + Spacing;
        }

        height += EditorGUIUtility.singleLineHeight + Spacing;

        return height;
    }
}
