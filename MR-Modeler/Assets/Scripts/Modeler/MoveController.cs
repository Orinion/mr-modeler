using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveController : MonoBehaviour
{
    public Transform movingObject = null;
    public Vector3 lastPosition = Vector3.zero;
    public bool drawDebugLines =false;

    public bool isTracking => movingObject != null;
    private SelectionController selection => transform.parent.GetComponentInChildren<SelectionController>(); 
    private ModelController modelC => transform.GetComponentInParent<ModelController>();

    public void StartTracking(Transform t)
    {
        movingObject = t;
        lastPosition = t.localScale;
    }

    public void StopTracking()
    {

    }

    void OnDrawGizmos()
    {
        if (!drawDebugLines || movingObject == null)
            return;
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(movingObject.position, 1f);
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (modelC.SelectedModel == null) return;
        // Copy scale
        transform.localScale = modelC.SelectedModel.gameObject.transform.localScale;
        if (!isTracking)
            return;
        var newPosition = movingObject.transform.localPosition;
        if (newPosition == lastPosition) return;
        var newMovement = newPosition - lastPosition;
        lastPosition = newPosition;

        foreach (Vertex v in selection.GetAllSelectedVertices())
            v.position += newMovement;
        modelC.SendModelToFilter();
    }
}
