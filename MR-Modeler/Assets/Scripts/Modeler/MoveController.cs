using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MoveController : MonoBehaviour
{
    public Transform movingObject = null;
    public Vector3 lastPosition = Vector3.zero;
    public bool drawDebugLines = false;

    public bool isTracking => movingObject != null;
    private SelectionController selection => transform.parent.GetComponentInChildren<SelectionController>(); 
    private ModelController modelC => transform.GetComponentInParent<ModelController>();

    public void StartTracking(Transform t)
    {
        movingObject = t;
        lastPosition = t.position;
        UndoController.instance.SaveCopy();
    }

    public void StopTracking()
    {
        movingObject = null;
    }

    void OnDrawGizmos()
    {
        if (!drawDebugLines || movingObject == null)
            return;
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(movingObject.position, 0.01f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (modelC.SelectedModel == null) return;
        var model = modelC.SelectedModel;
        // Copy scale
        transform.localScale = model.transform.localScale;
        if (!isTracking)
            return;
        // update position
        var newPosition = movingObject.position;
        if (newPosition == lastPosition) return;
        var newMovement = newPosition - lastPosition;
        lastPosition = newPosition;
        // Apply to vertecies
        var vs = selection.GetAllSelectedVertices();
        foreach (Vertex v in vs)
            v.position += model.transform.InverseTransformVector(newMovement);
        // Check for new faces
        foreach (var t in vs.SelectMany(v => v.triangles).Distinct().ToArray())
            modelC.SelectedModel.CheckTriangleFace(t);

        modelC.SendModelToFilter();
        selection.UpdateSelectionMesh();
    }
}
