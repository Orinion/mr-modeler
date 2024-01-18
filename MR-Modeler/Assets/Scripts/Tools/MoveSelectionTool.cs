using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static TreeEditor.TreeEditorHelper;

public class MoveSelectionTool : ToolInterface
{
    public override string ToolName => "Move";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces};

    private enum TargetType
    {
        Selection,
        Closest,
        Object
    }
    private enum MoveType
    {
        Relative,
        Grab
    }

    private MoveType moveType = MoveType.Grab;
    private TargetType mode = TargetType.Closest;
    private Model model;

    ModelController modelC;
    SelectionController selectionC;

    bool isMoving = false;
    //Vector3 lastPos = Vector3.zero;
    Dictionary<Vertex, Vector3> vOffsets = new Dictionary<Vertex, Vector3>();
    Pose objectOffset;
    Vertex[] vertices = null;
    // Called when the Tool is selected
    public override void OnSelect()
    {
        modelC = FindFirstObjectByType<ModelController>();
        model = modelC.SelectedModel;
        selectionC = FindObjectOfType<SelectionController>();
        if (selectionC.SelectionCount > 0)
            mode = TargetType.Selection;
        if (mode== TargetType.Selection && selectionC.SelectionCount == 0)
            mode = TargetType.Object;
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {

    }

    Vector3 GetHandOffset(Vector3 position)
    {
        return Quaternion.Inverse(hand.triggerT.rotation) * (position - hand.triggerPos);
    }
    Pose GetHandOffset(Vector3 position, Quaternion rotation)
    {
        return new Pose(GetHandOffset(position), Quaternion.Inverse(hand.triggerT.rotation) * rotation);
    }
    Pose GetHandPoseUpdated(Pose offset)
    {
        return new Pose(GetHandPoseUpdated(offset.position), hand.triggerT.rotation * offset.rotation);
    }
    Vector3 GetHandPoseUpdated(Vector3 offset)
    {
        return hand.triggerPos + hand.triggerT.rotation * offset;
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
            mode = (TargetType)((((int)mode)+1) % 3);

        if (OVRInput.GetDown(OVRInput.Button.Two))
            moveType = (MoveType)((((int)moveType) + 1) % 2);

        if (model.isLocked) return;

        if (mode == TargetType.Object)
        {
            // Move model position
            if (hand.TriggerDown)
            {
                objectOffset = GetHandOffset(model.transform.position, model.transform.rotation);
                isMoving = true;
            }
            if (isMoving)
            {
                var p = GetHandPoseUpdated(objectOffset);
                model.transform.SetPose(p);                
                modelC.SendModelToFilter();
            }
            if (hand.TriggerUp)
            {
                isMoving = false;
            }
        }
        if (mode == TargetType.Closest || mode == TargetType.Selection)
        {
            // Move closest position
            if (hand.TriggerDown)
            {
                isMoving = true; 
                if(mode == TargetType.Selection)
                    vertices = selectionC.GetAllSelectedVertices();
                else
                    switch (selectionC.selectionMode)
                    {
                        case SelectionMode.Vertecies:
                            vertices = new Vertex[]{ selectionC.GetClosestVertex(hand.triggerPos) };
                            break;
                        case SelectionMode.Edges:
                            vertices = selectionC.GetClosestEdge(hand.triggerPos).vertices;
                            break;
                        case SelectionMode.Triangles:
                            vertices = selectionC.GetClosestTriangle(hand.triggerPos).Vertecies;
                            break;
                        case SelectionMode.Faces:
                            vertices = selectionC.GetClosestFace(hand.triggerPos).Vertices();
                            break;
                    }
                if (vertices == null)
                    isMoving = false;
                else
                    foreach (var v in vertices)
                        vOffsets[v] = GetHandOffset(v.GlobalPosition(model));
            }
            if (isMoving)
            {
                foreach (var v in vertices)
                    v.position = model.transform.InverseTransformPoint(GetHandPoseUpdated(vOffsets[v]));
                foreach (var t in vertices.SelectMany(v => v.triangles).Distinct().ToArray())
                    modelC.SelectedModel.CheckTriangleFace(t);
                modelC.SendModelToFilter();
            }
            if (hand.TriggerUp)
            {
                isMoving = false;
                vertices = null;
                vOffsets.Clear();
            }
        }
    }

    public override string GetInfoText()
    {
        if (model.isLocked) return "Model is Locked";
        return "Mode: "+ mode.ToString()+ "\n Type:" + moveType.ToString();
    }
    public override string GetButtonText()
    {
        return "Move: (Trigger), Mode: (A), Type: (B)";
    }
}
