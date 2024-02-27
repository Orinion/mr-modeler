#if UNITY_EDITOR
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ToolController), true)]
public class ToolController_Inspector : Editor
{
    ToolController toolC => (ToolController)target;
    static int selected = 0;
    public override void OnInspectorGUI()
    {
        // Check if container is initialized correctly to avoid exceptions
        if (toolC == null || toolC.tools == null)
        {
            EditorGUILayout.LabelField("ToolC currently not Initialized");
            DrawDefaultInspector();
            return;
        }
        if(toolC.currentTool == null)
        {
            EditorGUILayout.LabelField("No Tool selected");
        }

        // general stats

        selected = EditorGUILayout.IntSlider("Selected: ", selected, 0, Mathf.Max(0, toolC.tools.Length - 1));
        if(selected < toolC.tools.Length)
        {
            var t = toolC.tools[selected];
            EditorGUILayout.LabelField(string.Format("Tool {0} can sel: {1}", t.ToolName, t.CanSelect()));
            if(t != toolC.currentTool && t.CanSelect())
                if (GUILayout.Button("Select"))
                {
                    toolC.Select(selected);
                }
        }

        if(toolC.currentTool != null)
        {
            var t = toolC.currentTool;
            EditorGUILayout.LabelField(string.Format("Tool {0} block: {1}", toolC.currentTool.ToolName, toolC.currentTool.BlockGrab()));
            EditorGUILayout.LabelField(string.Format("Info: ", toolC.currentTool.ToolName, toolC.currentTool.BlockGrab()));

            GUIStyle style = new(EditorStyles.textArea)
            {
                wordWrap = true
            };
            EditorGUILayout.TextArea(t.GetInfoText(), style);
            EditorGUILayout.TextArea(t.GetDescription(), style);
            EditorGUILayout.TextArea(t.GetButtonText(), style);
        }


        DrawDefaultInspector();
    }
}
#endif