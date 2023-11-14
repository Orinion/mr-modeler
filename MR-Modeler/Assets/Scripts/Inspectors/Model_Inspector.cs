#if UNITY_EDITOR
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Model), true)]
public class Model_Inspector : Editor
{

    public override void OnInspectorGUI()
    {
        var model = target.GetComponent<Model>();

        // Check if container is initialized correctly to avoid exceptions
        if (model == null || model.vertices == null)
        {
            EditorGUILayout.LabelField("Model currently not Initialized");
            DrawDefaultInspector();
            return;
        }

        // general stats
        EditorGUILayout.LabelField(string.Format("Stats: {0} {1}V {2}F {3}T {4}SE", model.name, model.vertices.Count, model.faces.Count, model.TriangleCount, model.singleEdges.Count));
        var mesh = target.GetComponent<MeshFilter>().sharedMesh;
        EditorGUILayout.LabelField(string.Format("Mesh: {0}V {1}T", mesh.vertexCount, mesh.triangles.Length / 3));

        model.isVisible = GUILayout.Toggle(model.isVisible, "Visible");
        model.isLocked = GUILayout.Toggle(model.isLocked, "Locked");

        model.transform.localScale = Vector3.one * EditorGUILayout.Slider("Scale:",model.transform.localScale.x, 0.1f, 10f);
        

        DrawDefaultInspector();
    }


}
#endif