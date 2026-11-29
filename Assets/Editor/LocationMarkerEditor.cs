using System.Collections.Generic;
using Codice.Client.Common.GameUI;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LocationMarker))]
public class LocationMarkerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        SerializedProperty locationName = serializedObject.FindProperty("locationName");
        SerializedProperty spawnRadius = serializedObject.FindProperty("spawnRadius");
        SerializedProperty waves = serializedObject.FindProperty("waves");

        EditorGUILayout.PropertyField(locationName);
        EditorGUILayout.PropertyField(spawnRadius);

        EditorGUILayout.Space(10);

        for (int i = 0; i < waves.arraySize; i++)
        {
            EditorGUILayout.PropertyField(waves.GetArrayElementAtIndex(i), new GUIContent($"Wave {i + 1}"),true);
        }

        serializedObject.ApplyModifiedProperties();
    } 
}
