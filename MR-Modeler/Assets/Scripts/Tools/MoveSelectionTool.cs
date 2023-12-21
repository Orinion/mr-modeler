using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class MoveSelectionTool : ToolInterface
{
    public override string ToolName => "Move Tool";

    private enum moveType
    {
        Selection,
        Closest,
        Object
    }
    private moveType mode = moveType.Object;
    private Model model;
    [SerializeField]
    GameObject controllerPos;
    ModelController modelC;
    MoveController moveController;
    SelectionController selectionC;

    bool isMoving = false;
    Vector3 lastPos = Vector3.zero;
    Vertex[] vertices = null;
    // Called when the Tool is selected
    public override void OnSelect()
    {
        moveController = FindObjectOfType<MoveController>();
        modelC = FindFirstObjectByType<ModelController>();
        model = modelC.SelectedModel;
        selectionC = FindObjectOfType<SelectionController>();

        if(mode== moveType.Selection && selectionC.SelectionCount == 0)
            mode = moveType.Object;
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {

    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
            mode = (moveType)((((int)mode)+1) % 3);

         if (mode == moveType.Selection) { 
            // only move selected vertecies
            if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
            {
                moveController.StartTracking(controllerPos.transform);
            }
            if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
            {
                moveController.StopTracking();
            }
        }
        if (mode == moveType.Object)
        {
            // Move model position
            if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
            {
                lastPos = controllerPos.transform.position;
                isMoving = true;
            }
            if (isMoving)
            {
                var diff = controllerPos.transform.position - lastPos;
                model.transform.position += diff;
                modelC.SendModelToFilter();
                lastPos = controllerPos.transform.position;
            }
            if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
            {
                isMoving = false;
            }
        }
        if (mode == moveType.Closest)
        {
            // Move closest position
            if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
            {
                lastPos = controllerPos.transform.position;
                isMoving = true; 
                switch (selectionC.selectionMode)
                {
                    case SelectionMode.Vertecies:
                        vertices = new Vertex[]{ selectionC.GetClosestVertex(lastPos)};
                        break;
                    case SelectionMode.Triangles:
                        vertices = selectionC.GetClosestTriangle(lastPos).Vertecies;
                        break;
                    case SelectionMode.Faces:
                        vertices = selectionC.GetClosestFace(lastPos).Vertices();
                        break;
                }
                if (vertices == null)
                    isMoving = false;
            }
            if (isMoving)
            {
                var diff = model.transform.InverseTransformVector(controllerPos.transform.position - lastPos);
                foreach (var v in vertices)
                    v.position += diff;
                modelC.SendModelToFilter();
                lastPos = controllerPos.transform.position;
            }
            if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
            {
                isMoving = false;
                vertices = null;
            }
        }
    }

    public override string GetInfoText()
    {
        return "Mode: "+ mode.ToString() + " Moving: " + (moveController.isTracking || isMoving);
    }
    public override string GetButtonText()
    {
        return "Move: (Grip), Mode: (A)";
    }
}
