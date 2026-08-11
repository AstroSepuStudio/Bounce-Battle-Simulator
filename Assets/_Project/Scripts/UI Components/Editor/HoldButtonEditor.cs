using UnityEditor;
using UnityEditor.UI;

namespace UnityEngine.UI
{
    [CustomEditor(typeof(HoldButton), true)]
    [CanEditMultipleObjects]
    public class HoldButtonEditor : ButtonEditor
    {
        SerializedProperty _HoldDurationProperty;
        SerializedProperty _OnHoldProperty;

        protected override void OnEnable()
        {
            base.OnEnable();
            _HoldDurationProperty = serializedObject.FindProperty("_HoldDuration");
            _OnHoldProperty = serializedObject.FindProperty("_OnHold");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Space();
            serializedObject.Update();

            EditorGUILayout.LabelField("Hold Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_HoldDurationProperty);

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_OnHoldProperty);

            serializedObject.ApplyModifiedProperties();
        }
    }
}
