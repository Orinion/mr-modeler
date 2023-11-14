#if UNITY_EDITOR
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ModelController), true)]
public class ModelController_Inspector : Editor
{

    public void DrawModelMenu(ModelController controller, Model m)
    {

        EditorGUILayout.LabelField(string.Format("Selected: {0}, {1}V {2}F {3}T {4}SE", m.name, m.vertices.Count, m.faces.Count, m.TriangleCount, m.singleEdges.Count));
        m.isVisible = GUILayout.Toggle(m.isVisible, "Visible");
        m.isLocked = GUILayout.Toggle(m.isLocked, "Locked");
        EditorGUILayout.BeginHorizontal("box");
        if (GUILayout.Button("Load From Mesh"))
            controller.LoadModelFromFilter();
        if (GUILayout.Button("Update Mesh"))
            controller.SendModelToFilter();
        if (GUILayout.Button("Select"))
        {
            Selection.activeGameObject = m.gameObject;
            SceneView.FrameLastActiveSceneView();
        }
        EditorGUILayout.EndHorizontal();
    }

    public override void OnInspectorGUI()
    {
        var controller = target.GetComponent<ModelController>();

        // Check if container is initialized correctly to avoid exceptions
        if (controller == null || controller.models == null)
        {
            EditorGUILayout.LabelField("controller currently not Initialized");
            DrawDefaultInspector();
            return;
        }

        // general stats
        EditorGUILayout.LabelField(string.Format("{0} Models", controller.models.Count));
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("R"))
            controller.transform.localScale = Vector3.one;
        controller.transform.localScale = Vector3.one * EditorGUILayout.Slider("Global Zoom:",controller.transform.localScale.x, 0.1f, 10f);
        EditorGUILayout.EndHorizontal ();
        controller.selected = EditorGUILayout.IntSlider("Selected: ",controller.selected, 0, controller.models.Count-1);
        // content
        if (controller.SelectedModel == null)
        {
            EditorGUILayout.LabelField("currently no Model selected");
        }
        else
        {
            var s = controller.SelectedModel;
            DrawModelMenu(controller, s);
        }
        if (GUILayout.Button("Add Model"))
            controller.AddModel();

        GUILayout.Space(50);

        DrawDefaultInspector();
    }


}
#endif