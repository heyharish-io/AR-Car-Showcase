
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ProductAutoRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 25f;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;

    [Header("Touch Settings")]
    [SerializeField] private bool enableRotation = true;
    [SerializeField] private bool pauseWhileTouching = true;

    [FormerlySerializedAs("resumeDelay")]
    [SerializeField] private float resumeDelaySeconds = 3f;

    private float resumeRotationTime;

    private void Update()
    {
        if (!enableRotation)
            return;

        if (pauseWhileTouching && IsUserTouching())
        {
            resumeRotationTime = Time.time + resumeDelaySeconds;
            return;
        }

        if (Time.time < resumeRotationTime)
            return;

        transform.Rotate(
            rotationAxis.normalized *
            rotationSpeed *
            Time.deltaTime,
            Space.Self
        );
    }

    private bool IsUserTouching()
    {
        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.press.isPressed)
                    return true;
            }
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            return true;
        }

        return false;
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(ProductAutoRotation))]
public class ProductAutoRotationEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField(
            "Rotation Settings",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("rotationSpeed")
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("rotationAxis")
        );

        EditorGUILayout.Space();

        EditorGUILayout.LabelField(
            "Touch Settings",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("enableRotation")
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("pauseWhileTouching")
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("resumeDelaySeconds"),
            new GUIContent("ResumeDelay (in Seconds)")
        );

        serializedObject.ApplyModifiedProperties();
    }
}

#endif
