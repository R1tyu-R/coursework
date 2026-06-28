
using System;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SerializableDictionary<,>), true)]
public class SerializableDictionaryDrawer : PropertyDrawer
{
    private const float Space = 4f;
    private const float DeleteButtonWidth = 24f;
    private const float ClearButtonWidth = 60f;
    private const float AddButtonWidth = 60f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty keysProperty = property.FindPropertyRelative("keys");
        SerializedProperty valuesProperty = property.FindPropertyRelative("values");

        if (keysProperty == null || valuesProperty == null)
        {
            EditorGUI.LabelField(position, label.text, "Dictionary data not found");
            return;
        }

        if (keysProperty.arraySize != valuesProperty.arraySize)
        {
            valuesProperty.arraySize = keysProperty.arraySize;
        }

        EditorGUI.BeginProperty(position, label, property);

        Rect foldoutRect = new Rect(
            position.x,
            position.y,
            position.width,
            EditorGUIUtility.singleLineHeight
        );

        string title = label.text + " (" + keysProperty.arraySize + ")";

        property.isExpanded = EditorGUI.Foldout(
            foldoutRect,
            property.isExpanded,
            title,
            true
        );

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;

            float y = position.y + EditorGUIUtility.singleLineHeight + Space;

            Rect warningRect = new Rect(
                position.x,
                y,
                position.width,
                EditorGUIUtility.singleLineHeight * 2f
            );

            EditorGUI.HelpBox(
                warningRect,
                "Ключи должны быть уникальными. Если ключи повторяются, в runtime-словарь попадет только первое значение.",
                MessageType.Info
            );

            y += warningRect.height + Space;

            Rect addButtonRect = new Rect(
                position.x,
                y,
                AddButtonWidth,
                EditorGUIUtility.singleLineHeight
            );

            Rect clearButtonRect = new Rect(
                position.x + AddButtonWidth + Space,
                y,
                ClearButtonWidth,
                EditorGUIUtility.singleLineHeight
            );

            if (GUI.Button(addButtonRect, "Add"))
            {
                keysProperty.arraySize++;
                valuesProperty.arraySize++;
            }

            if (GUI.Button(clearButtonRect, "Clear"))
            {
                keysProperty.ClearArray();
                valuesProperty.ClearArray();
            }

            y += EditorGUIUtility.singleLineHeight + Space;

            int count = Math.Min(keysProperty.arraySize, valuesProperty.arraySize);

            for (int i = 0; i < count; i++)
            {
                SerializedProperty keyProperty = keysProperty.GetArrayElementAtIndex(i);
                SerializedProperty valueProperty = valuesProperty.GetArrayElementAtIndex(i);

                float keyHeight = EditorGUI.GetPropertyHeight(keyProperty, GUIContent.none, true);
                float valueHeight = EditorGUI.GetPropertyHeight(valueProperty, GUIContent.none, true);
                float rowHeight = Mathf.Max(keyHeight, valueHeight, EditorGUIUtility.singleLineHeight);

                float availableWidth = position.width - DeleteButtonWidth - Space * 2f;
                float keyWidth = availableWidth * 0.45f;
                float valueWidth = availableWidth * 0.55f;

                Rect keyRect = new Rect(
                    position.x,
                    y,
                    keyWidth,
                    rowHeight
                );

                Rect valueRect = new Rect(
                    position.x + keyWidth + Space,
                    y,
                    valueWidth,
                    rowHeight
                );

                Rect deleteButtonRect = new Rect(
                    position.x + keyWidth + Space + valueWidth + Space,
                    y,
                    DeleteButtonWidth,
                    EditorGUIUtility.singleLineHeight
                );

                bool isDuplicateKey = IsDuplicateKey(keysProperty, i);
                Color oldBackgroundColor = GUI.backgroundColor;

                if (isDuplicateKey)
                {
                    EditorGUI.DrawRect(keyRect, new Color(1f, 0f, 0f, 0.25f));
                    GUI.backgroundColor = new Color(1f, 0.6f, 0.6f);
                }
                EditorGUI.PropertyField(keyRect, keyProperty, GUIContent.none, true);
                GUI.backgroundColor = oldBackgroundColor;

                EditorGUI.PropertyField(valueRect, valueProperty, GUIContent.none, true);

                if (GUI.Button(deleteButtonRect, "X"))
                {
                    DeleteArrayElement(keysProperty, i);
                    DeleteArrayElement(valuesProperty, i);
                    break;
                }

                y += rowHeight + Space;
            }

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (!property.isExpanded)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        SerializedProperty keysProperty = property.FindPropertyRelative("keys");
        SerializedProperty valuesProperty = property.FindPropertyRelative("values");

        if (keysProperty == null || valuesProperty == null)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        float height = 0f;

        height += EditorGUIUtility.singleLineHeight + Space; // для надписи + стрелочки 
        height += EditorGUIUtility.singleLineHeight * 2f + Space;// подсказка
        height += EditorGUIUtility.singleLineHeight + Space; // кнопки добавить удалить 

        int count = Math.Min(keysProperty.arraySize, valuesProperty.arraySize);

        for (int i = 0; i < count; i++)
        {
            SerializedProperty keyProperty = keysProperty.GetArrayElementAtIndex(i);
            SerializedProperty valueProperty = valuesProperty.GetArrayElementAtIndex(i);

            float keyHeight = EditorGUI.GetPropertyHeight(keyProperty, GUIContent.none, true);
            float valueHeight = EditorGUI.GetPropertyHeight(valueProperty, GUIContent.none, true);

            height += Mathf.Max(keyHeight, valueHeight, EditorGUIUtility.singleLineHeight) + Space;
        }

        return height;
    }

    private void DeleteArrayElement(SerializedProperty arrayProperty, int index)
    {
        int oldSize = arrayProperty.arraySize;

        arrayProperty.DeleteArrayElementAtIndex(index);

        if (arrayProperty.arraySize == oldSize)
        {
            arrayProperty.DeleteArrayElementAtIndex(index);
        }
    }

    private bool IsDuplicateKey(SerializedProperty keysProperty, int index)
    {
        SerializedProperty currentKey = keysProperty.GetArrayElementAtIndex(index);

        for (int i = 0; i < keysProperty.arraySize; i++)
        {
            if (i == index)
            {
                continue;
            }

            SerializedProperty otherKey = keysProperty.GetArrayElementAtIndex(i);

            if (SerializedProperty.DataEquals(currentKey, otherKey))
            {
                return true;
            }
        }

        return false;
    }

}
