using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Serializable2DArray<>), true)]
public class Serializable2DArrayDrawer : PropertyDrawer
{
    private const float Space = 4f;
    private const float MinCellWidth = 45f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty widthProperty = property.FindPropertyRelative("width");
        SerializedProperty heightProperty = property.FindPropertyRelative("height");
        SerializedProperty valuesProperty = property.FindPropertyRelative("values");

        if (widthProperty == null || heightProperty == null || valuesProperty == null)
        {
            EditorGUI.LabelField(position, label.text, "2D array data not found");
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        Rect foldoutRect = new Rect(
            position.x,
            position.y,
            position.width,
            EditorGUIUtility.singleLineHeight
        );

        string title = label.text + " (" + widthProperty.intValue + " x " + heightProperty.intValue + ")";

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

            Rect sizeRect = new Rect(
                position.x,
                y,
                position.width,
                EditorGUIUtility.singleLineHeight
            );

            DrawSizeFields(sizeRect, widthProperty, heightProperty, valuesProperty);

            y += EditorGUIUtility.singleLineHeight + Space;

            int width = Mathf.Max(1, widthProperty.intValue);
            int height = Mathf.Max(1, heightProperty.intValue);

            int targetSize = width * height;

            if (valuesProperty.arraySize != targetSize)
            {
                valuesProperty.arraySize = targetSize;
            }

            float availableWidth = position.width;
            float cellWidth = availableWidth / width;

            if (cellWidth < MinCellWidth)
            {
                cellWidth = MinCellWidth;
            }

            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    int index = row * width + column;

                    SerializedProperty cellProperty = valuesProperty.GetArrayElementAtIndex(index);

                    Rect cellRect = new Rect(
                        position.x + column * cellWidth,
                        y,
                        cellWidth - Space,
                        EditorGUIUtility.singleLineHeight
                    );

                    EditorGUI.PropertyField(cellRect, cellProperty, GUIContent.none, true);
                }

                y += EditorGUIUtility.singleLineHeight + Space;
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

        SerializedProperty heightProperty = property.FindPropertyRelative("height");

        int height = 1;

        if (heightProperty != null)
        {
            height = Mathf.Max(1, heightProperty.intValue);
        }

        float totalHeight = 0f;

        totalHeight += EditorGUIUtility.singleLineHeight + Space;
        totalHeight += EditorGUIUtility.singleLineHeight + Space;
        totalHeight += height * (EditorGUIUtility.singleLineHeight + Space);

        return totalHeight;
    }

    private void DrawSizeFields(
        Rect rect,
        SerializedProperty widthProperty,
        SerializedProperty heightProperty,
        SerializedProperty valuesProperty
    )
    {
        float labelWidth = 45f;
        float fieldWidth = 50f;

        Rect widthLabelRect = new Rect(
            rect.x,
            rect.y,
            labelWidth,
            rect.height
        );

        Rect widthFieldRect = new Rect(
            rect.x + labelWidth,
            rect.y,
            fieldWidth,
            rect.height
        );

        Rect heightLabelRect = new Rect(
            rect.x + labelWidth + fieldWidth + Space * 3f,
            rect.y,
            labelWidth,
            rect.height
        );

        Rect heightFieldRect = new Rect(
            heightLabelRect.x + labelWidth,
            rect.y,
            fieldWidth,
            rect.height
        );

        EditorGUI.LabelField(widthLabelRect, "Width");
        EditorGUI.LabelField(heightLabelRect, "Height");

        int oldWidth = Mathf.Max(1, widthProperty.intValue);
        int oldHeight = Mathf.Max(1, heightProperty.intValue);

        int newWidth = Mathf.Max(1, EditorGUI.IntField(widthFieldRect, oldWidth));
        int newHeight = Mathf.Max(1, EditorGUI.IntField(heightFieldRect, oldHeight));

        if (newWidth != oldWidth || newHeight != oldHeight)
        {
            widthProperty.intValue = newWidth;
            heightProperty.intValue = newHeight;

            int newSize = newWidth * newHeight;
            valuesProperty.arraySize = newSize;
        }
    }
}