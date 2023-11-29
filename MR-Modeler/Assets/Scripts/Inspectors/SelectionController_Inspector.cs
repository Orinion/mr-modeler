#if UNITY_EDITOR
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SelectionController), true)]
public class SelectionController_Inspector : Editor
{
    private static GameObject selectHelper;
    public static bool autoSelect = false;
    public static bool startBoxSelect = false;
    public static Vector3 boxSelect1 = Vector3.zero;
    public static float distaneStreshhold = 0.2f;
    public override void OnInspectorGUI()
    {
        var controller = target.GetComponent<SelectionController>();

        // Check if container is initialized correctly to avoid exceptions
        if (controller == null)
        {
            EditorGUILayout.LabelField("Selection controller currently not Initialized");
            DrawDefaultInspector();
            return;
        }

        // general stats
        EditorGUILayout.LabelField(string.Format("Selection: {0}V {1}T {2}E {3}F", controller.SelectedVertecies.Count, controller.SelectedTriangles.Count, controller.SelectedEdges.Count, controller.SelectedFaces.Count));
        var mesh = target.GetComponent<MeshFilter>().sharedMesh;
        if(mesh)
            EditorGUILayout.LabelField(string.Format("Selection Mesh: {0}V {1}T", mesh.vertexCount, mesh.triangles.Length / 3));

        controller.selectionMode = (SelectionMode)EditorGUILayout.EnumPopup(controller.selectionMode);

        if (GUILayout.Button("Clear"))
            controller.Clear();

        if (GUILayout.Button("Update Mesh"))
            controller.UpdateSelectionMesh();

        if (selectHelper == null)
        {
            if (GUILayout.Button("Start Select"))
            {
                selectHelper = new GameObject("Select Helper");
                selectHelper.AddComponent<AutoSelectHelper>().Controller = controller;
                selectHelper.transform.parent = controller.transform;
                selectHelper.transform.localPosition = Vector3.zero;
            }
        }
        else
        {
            autoSelect = EditorGUILayout.Toggle("Auto Select", autoSelect);
            distaneStreshhold = EditorGUILayout.Slider("Min Dist", distaneStreshhold, 0.1f, 0.5f);
            if (GUILayout.Button("Select Nearest"))
            {
                var pos = selectHelper.transform.localPosition;
                controller.SelectClosest(pos);
            }

            if (!startBoxSelect) { 
                if (GUILayout.Button("Start BoxSelect"))
                {
                    startBoxSelect = true;
                    boxSelect1 = selectHelper.transform.localPosition;
                }
            }
            else
            {
                if (GUILayout.Button("End BoxSelect"))
                {
                    startBoxSelect = false;
                    var pos2 = selectHelper.transform.localPosition;
                    controller.SelectClosestBox(boxSelect1, pos2);
                }
            }

            if (GUILayout.Button("End Select"))
            {
                Destroy(selectHelper);
                selectHelper = null;
                startBoxSelect = false;
                autoSelect = false;
            }
        }


        DrawDefaultInspector();
    }


}
#endif