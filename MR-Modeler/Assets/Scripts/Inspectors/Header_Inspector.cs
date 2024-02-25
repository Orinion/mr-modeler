#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(HeaderController), true)]
public class Header_Inspector : Editor
{
    HeaderController controller;

    private void SetAll(bool active)
    {
        controller.ObjectMenuCanvas.SetActive(active);
        controller.ToolMenuCanvas.SetActive(active);
        controller.MrMenuCanvas.SetActive(active);
        controller.SaveCanvas.SetActive(active);
        controller.TutorialCanvas.SetActive(active);
    }
    private void DisableAll() { SetAll(false); }

    private void EnableAll() { 
        SetAll(true);
        EditorUtility.SetDirty(controller.transform.parent);
    }

    private void SelectOnly(int index) {
        DisableAll();
        controller.SetMenuActive(index, true);
    }
    bool AllEnabled => controller.ObjectMenuCanvas.activeSelf
        && controller.ToolMenuCanvas.activeSelf
        && controller.MrMenuCanvas.activeSelf;

    public int callbackOrder => throw new System.NotImplementedException();

    public override void OnInspectorGUI()
    {
        controller = (HeaderController)target;

        // Check if container is initialized correctly to avoid exceptions
        if (controller == null || ModelController.Instance == null)
        {
            EditorGUILayout.LabelField("Menu not Initialized");
            DrawDefaultInspector();
            return;
        }
        if (!AllEnabled)
            if (GUILayout.Button("Show All"))        
                EnableAll();
        
        if (GUILayout.Button("Select Models"))
            SelectOnly(0);
        if (GUILayout.Button("Select Tools"))
            SelectOnly(1);
        if (GUILayout.Button("Select MR"))
            SelectOnly(2);
        if (GUILayout.Button("Select Save"))
            SelectOnly(3);
        if (GUILayout.Button("Select Tutorial"))
            SelectOnly(4);

        DrawDefaultInspector();
    }

}
#endif