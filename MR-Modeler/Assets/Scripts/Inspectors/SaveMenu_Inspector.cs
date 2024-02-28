#if UNITY_EDITOR
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SaveMenu), true)]
public class SaveMenu_Inspector : Editor
{
    public static string fileName = "";
    public static string[] files = new string[] {};
    public static int fileIndex = 0;

    public override void OnInspectorGUI()
    {
        var controller = (SaveMenu)target;

        // Check if container is initialized correctly to avoid exceptions
        if (controller == null || ModelController.Instance == null)
        {
            EditorGUILayout.LabelField("SaveMenu not Initialized");
            DrawDefaultInspector();
            return;
        }
        if (GUILayout.Button("Save"))
        {
            controller.SaveModel();
        }
        files = Directory.GetFiles(Application.persistentDataPath);
        if(files.Length > 0 ) { 
            fileIndex = EditorGUILayout.Popup("Element:", fileIndex, files.Select(f => Path.GetFileName(f)).ToArray());

            if (files[fileIndex].EndsWith(".stl")) { 
                if (GUILayout.Button("Load"))
                {
                    controller.selectedFile = files[fileIndex];
                    controller.LoadModel();
                }
            } else if (GUILayout.Button("LoadModelLegacy"))
            {
                controller.selectedFile = files[fileIndex];
                controller.LoadModelLegacy();
            }
            if (GUILayout.Button("Delete"))
                controller.DeleteFile();
        }
        DrawDefaultInspector();
    }


}
#endif