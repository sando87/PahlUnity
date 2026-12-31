#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace PahlUnity
{
    [CustomPropertyDrawer(typeof(FloatRange))]
    public class FloatRangeDrawer : PropertyDrawer
    {
        private const float TildeWidth = 16f;
        private const float FieldSpacing = 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty minProp = property.FindPropertyRelative("mMin");
            SerializedProperty maxProp = property.FindPropertyRelative("mMax");

            EditorGUI.BeginProperty(position, label, property);

            Rect contentRect = EditorGUI.PrefixLabel(position, label);
            float fieldWidth = (contentRect.width - TildeWidth - (FieldSpacing * 2f)) * 0.5f;

            Rect minRect = new Rect(contentRect.x, contentRect.y, fieldWidth, contentRect.height);
            Rect tildeRect = new Rect(minRect.xMax + FieldSpacing, contentRect.y, TildeWidth, contentRect.height);
            Rect maxRect = new Rect(tildeRect.xMax + FieldSpacing, contentRect.y, fieldWidth, contentRect.height);

            EditorGUI.BeginChangeCheck();
            EditorGUI.showMixedValue = minProp.hasMultipleDifferentValues;
            float minValue = EditorGUI.FloatField(minRect, minProp.floatValue);
            EditorGUI.showMixedValue = false;
            if (EditorGUI.EndChangeCheck())
            {
                minProp.floatValue = minValue;
            }

            EditorGUI.LabelField(tildeRect, "~");

            EditorGUI.BeginChangeCheck();
            EditorGUI.showMixedValue = maxProp.hasMultipleDifferentValues;
            float maxValue = EditorGUI.FloatField(maxRect, maxProp.floatValue);
            EditorGUI.showMixedValue = false;
            if (EditorGUI.EndChangeCheck())
            {
                maxProp.floatValue = maxValue;
            }

            EditorGUI.EndProperty();
        }
    }
}
#endif
