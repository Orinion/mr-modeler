#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TutorialController), true)]
public class Tutorial_Inspector : Editor
{
    TutorialController controller;


    public override void OnInspectorGUI()
    {
        controller = (TutorialController)target;

        // Check if container is initialized correctly to avoid exceptions
        if (controller == null || ModelController.Instance == null)
        {
            EditorGUILayout.LabelField("Menu not Initialized");
            DrawDefaultInspector();
            return;
        }
        if(controller.isFinished)
        {
            EditorGUILayout.LabelField("All Tasks Finished.");
            DrawDefaultInspector();
            return;
        }
        if(!controller.TutorialStepCanvas.activeSelf)
        {
            if (GUILayout.Button("Start Tutorial"))
                controller.StartTutorial();
            DrawDefaultInspector();
            return;
        }

        EditorGUILayout.LabelField("Progress: " + (controller.step_index+1) + "/" + controller.steps.Length);
        EditorGUILayout.LabelField("Current task: " + controller.step.name);

        GUIStyle style = new(EditorStyles.textArea)
        {
            wordWrap = true
        };
        EditorGUILayout.TextArea(controller.step.GetText(), style);
        if (controller.btn_step != null)
        {
            EditorGUILayout.LabelField("Progress: " + controller.btn_step.CompletedPercentage());
            if(GUILayout.Button("Click " + controller.btn_step.GetButtonText()))
                controller.btn_step.OnButtonPressed();
        }
        if (GUILayout.Button("Skip"))
            controller.skip = true;

       DrawDefaultInspector();
    }


}
#endif