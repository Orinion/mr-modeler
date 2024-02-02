using Oculus.Interaction;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MoveSelectionTool : ToolInterface
{
    public override string ToolName => "Move";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces};
    bool alignToSelection = true;
    private enum TargetType
    {
        Selection,
        Closest,
        Object
    }
    private enum MoveType
    {
        Relative, // copy xyz change
        Turn, // copy rotation change
        Grab // realistic Grab
    }

    private MoveType moveType = MoveType.Grab;
    private TargetType mode = TargetType.Closest;

    bool isMoving = false;
    //Vector3 lastPos = Vector3.zero;
    Dictionary<Vertex, Vector3> vOffsets = new();
    Pose objectOffset;
    Vertex[] vertices = null;
    // Called when the Tool is selected
    public override void OnSelect()
    {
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
        if (moveType == MoveType.Relative) return (position - hand.triggerPos);
        if (moveType == MoveType.Turn) return position;
        return Quaternion.Inverse(hand.triggerT.rotation) * (position - hand.triggerPos);
    }
    Pose GetHandOffset(Vector3 position, Quaternion rotation)
    {
        if (moveType == MoveType.Relative)
            return new Pose(GetHandOffset(position), rotation);
        return new Pose(GetHandOffset(position), Quaternion.Inverse(hand.triggerT.rotation) * rotation);
    }
    Vector3 GetHandPoseUpdated(Vector3 offset)
    {
        if (moveType == MoveType.Relative) return (offset + hand.triggerPos);
        if (moveType == MoveType.Turn) return offset;
        return hand.triggerPos + hand.triggerT.rotation * offset;
    }
    Pose GetHandPoseUpdated(Pose offset)
    {
        if(moveType == MoveType.Relative) 
            return new Pose(GetHandPoseUpdated(offset.position), offset.rotation);
        return new Pose(GetHandPoseUpdated(offset.position), hand.triggerT.rotation * offset.rotation);
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (!isMoving) {
            if (OVRInput.GetDown(OVRInput.Button.One))
                mode = mode.Next();

            if (OVRInput.GetDown(OVRInput.Button.Three))
                moveType = moveType.Next();
            if (OVRInput.GetDown(OVRInput.Button.Two))
                alignToSelection = !alignToSelection;
             if(mode != TargetType.Closest)
                alignToSelection = false;
        }
        if (model == null || model.isLocked || model.vertices.Count == 0) return;

        if (mode == TargetType.Object)
        {
            // Move model position
            if (hand.TriggerDown)
            {
                UndoController.instance.SaveCopy();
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
                UndoController.instance.SaveCopy();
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
                {
                    var h = GetHandPoseUpdated(vOffsets[v]);
                    if(alignToSelection && selectionC.SelectionCount > 0)
                    {
                        h = selectionC.AlignedPosition(h);
                    }
                    v.position = model.transform.InverseTransformPoint(h);
                }
                foreach (var t in vertices.SelectMany(v => v.triangles).Distinct().ToArray())
                    model.CheckTriangleFace(t);
                selectionC.UpdateSelectionMesh();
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
        if (model == null || model.isLocked) return "Model is Locked";
        var aligned = alignToSelection ? " Aligned" : "";
        return "Target: "+ mode.ToString()+ "\n Movement:" + moveType.ToString() + aligned;
    }
    public override string GetButtonText()
    {
        if (isMoving) return "Stop: (Trigger)";
        if (mode == TargetType.Closest)
            return "Move: (Trigger), Target: (X), Movement: (A), Align: (B)";
        return "Move: (Trigger), Target: (X), Movement: (A)";
    }

    public override string GetDescription()
    {
        return "This Tool can move parts of the object. " +
            "The target can be set to the closest vertex/edge/triangle, the parts selected with the select tool or the entire object. " +
            "The type of movement can also be choosen. Relative copys the movements of the hand, grab works as if you physicaly hold it.";
    }
}
