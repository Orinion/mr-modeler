#if UNITY_EDITOR
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Model), true)]
public class Model_Inspector : Editor
{
    Model model => target.GetComponent<Model>();
    public override void OnInspectorGUI()
    {
        // Check if container is initialized correctly to avoid exceptions
        if (model == null || model.vertices == null)
        {
            EditorGUILayout.LabelField("Model currently not Initialized");
            DrawDefaultInspector();
            return;
        }

        // general stats
        EditorGUILayout.LabelField(string.Format("Stats: {0} {1}V {2}F {3}T {4}SE", model.ModelName, model.vertices.Count, model.faces.Count, model.TriangleCount, model.singleEdges.Count));
        var mesh = target.GetComponent<MeshFilter>().sharedMesh;
        EditorGUILayout.LabelField(string.Format("Mesh: {0}V {1}T", mesh.vertexCount, mesh.triangles.Length / 3));

        model.isVisible = GUILayout.Toggle(model.isVisible, "Visible");
        model.isLocked = GUILayout.Toggle(model.isLocked, "Locked");

        model.transform.localScale = Vector3.one * EditorGUILayout.Slider("Scale:",model.transform.localScale.x, 0.1f, 10f);

        drawVertecies = GUILayout.Toggle(drawVertecies, "Draw Vertecies");
        drawFaceNomals = GUILayout.Toggle(drawFaceNomals, "Draw Face Normals");

        DrawDefaultInspector();
    }

    static bool drawFaceNomals = false;
    static bool drawVertecies = false;

    [DrawGizmo(GizmoType.Selected | GizmoType.Active)]
    static void DrawGizmoForModel(Model model, GizmoType gizmoType)
    {
        if (drawVertecies)
        {
            foreach (var v in model.vertices)
            {
                var p = model.transform.TransformPoint(v.position);
                Gizmos.DrawSphere(p, 0.01f);
            }
        }


        if (drawFaceNomals)
            foreach (var f in model.faces)
            {
                var c = model.transform.TransformPoint(f.Center());
                Gizmos.DrawLine(c, c + f.Normal() * 0.1f);
            }

    }
}
#endif