using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WaveSystem))]

public class WaveSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(10);

        WaveSystem waveSystem = (WaveSystem)target;

        // Adds a button to the WaveSystem script editor that adds a new room controller script
        if (GUILayout.Button("Add Room Controller"))
        {
            GameObject roomController = new GameObject("Room Controller");

            Undo.RegisterCreatedObjectUndo(roomController, "Add Spawn Location");

            Undo.SetTransformParent(roomController.transform, waveSystem.transform, "Parent Spawn Location");

            roomController.transform.localPosition = Vector3.zero;
            roomController.transform.localRotation = Quaternion.identity;

            Undo.AddComponent<RoomController>(roomController);

            Selection.activeGameObject = roomController;
        }
    }
}
