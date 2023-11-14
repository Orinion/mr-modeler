#if UNITY_EDITOR
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MoveController), true)]
public class MoveCntroller_Inspector : Editor
{
    private static GameObject moveHelper;

    public override void OnInspectorGUI()
    {
        var controller = target.GetComponent<MoveController>();

        // Check if container is initialized correctly to avoid exceptions
        if (controller == null)
        {
            EditorGUILayout.LabelField("Move controller currently not Initialized");
            DrawDefaultInspector();
            return;
        }

        // general stats
        EditorGUILayout.LabelField(string.Format("Move: {0}", controller.isTracking));
        controller.drawDebugLines = EditorGUILayout.Toggle("Draw Center", controller.drawDebugLines);

        if (moveHelper == null)
        {
            if (GUILayout.Button("Start Move"))
            {
                moveHelper = new GameObject("Move Helper");
                moveHelper.transform.parent = controller.transform;
                moveHelper.transform.localPosition = Vector3.zero;
                controller.StartTracking(moveHelper.transform);
            }
        }
        else
        {
            if (GUILayout.Button("End Move"))
            {
                controller.StopTracking();
                if(moveHelper!= null)
                {
                    Destroy(moveHelper);
                    moveHelper = null;
                }
            }
        }


        DrawDefaultInspector();
    }


}
#endif