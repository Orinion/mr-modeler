using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MoveSelectionTool : SelectToolInterface
{
    public override string ToolName => "Move";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces};

    public bool alignToSelection = false;

    public enum MoveType
    {
        Relative, // copy xyz change
        Grab // realistic Grab
    }

    public MoveType moveType = MoveType.Grab;

    bool hasAlignmentSelection = false;
    bool isMoving = false;
    public override bool BlockGrab() => isMoving || base.BlockGrab();
    Dictionary<Vertex, Vector3> vOffsets = new();
    Vertex[] vertices = null;
 
    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        base.OnUnSelect();
        isMoving = false;
    }

    Vector3 GetHandOffset(Vector3 position)
    {
        if (moveType == MoveType.Relative) return (position - hand.triggerPos);
        return Quaternion.Inverse(hand.triggerT.rotation) * (position - hand.triggerPos);
    }

    Vector3 GetHandPoseUpdated(Vector3 offset)
    {
        if (moveType == MoveType.Relative) return (offset + hand.triggerPos);
        return hand.triggerPos + hand.triggerT.rotation * offset;
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (!isMoving && !hasAlignmentSelection) {
            base.OnUpdate();

            if (OVRInput.GetDown(OVRInput.Button.One))
            {
                moveType = moveType.Next();
                AudioHelper.PlayPoke();
            }
        }

        if (OVRInput.GetDown(OVRInput.Button.Two))
        {
            alignToSelection = !alignToSelection;
            AudioHelper.PlayPoke();
        }

        if(hasAlignmentSelection && !isMoving )
        {
            if (OVRInput.GetDown(OVRInput.Button.One))
            {
                hasAlignmentSelection = false;
                AudioHelper.PlayPoke();
            }
            if(hand.TriggerDown)
            {
                var cv = selectionC.GetClosestVertex(hand.triggerPos);
                vertices = new Vertex[] { cv };

                isMoving = true;
                UndoController.instance.SaveCopy();
                foreach (var v in vertices)
                    vOffsets[v] = GetHandOffset(v.GlobalPosition(model));
                AudioHelper.PlayPress();
                return;

            }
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
            modelC.UpdateMesh();

            if (hand.TriggerDown)
            {
                isMoving = false;
                vertices = null;
                hasAlignmentSelection = false;
                vOffsets.Clear();
                selectionC.Clear();
                AudioHelper.PlayPress();
            }
        }
    }

    public override string GetInfoText()
    {
        if (model == null || model.isLocked) return "No valid Model";

        if (hasAlignmentSelection && !isMoving) return "<u>Align</u> mode. Select the point you want to move";
        if (isMoving) return "Moving...";
        if (alignToSelection) return "<u>Align</u> mode. Select the parts you want to Align to";
        return moveType.ToString() + " "+ selectionC.selectionMode.ToString() +" mode";
    }

    public override string GetButtonText()
    {
        if (hasAlignmentSelection && !isMoving) return "Select Point to Move: (Trigger), Cancel: (A)";
        if (isMoving) return "Stop Movement: (Trigger)";
        string trigger = alignToSelection ? "Select Alignment: (Trigger), " : "Select: (Trigger), ";
        string other_movement = moveType == MoveType.Relative ? "Grab Mode: (A), " : "Relative Mode: (A), " ;
        string align = alignToSelection ? "Stop Align : (B)" : "Align: (B)";
        return trigger + other_movement + align;
    }

    public override string GetDescription()
    {
        return "This Tool can move parts of the model. " +
            "Which parts can be selected depending on the selection mode. " +
            "The <u>Alignment</u> mode has two steps: with the first Trigger press, the elements for alignment are selected. Pressing it again selects a single Point, that is aligned to the element from step one. " +
            "<u>Relative</u> copies the position of the hand, <u>Grab</u> also retains the rotation to the hand.";
    }

    protected override void OnSelected()
    {
        if (selectionC.GetAllSelectedVertices().Length == 0)
        {
            PopupMenu.SetMessege("Nothing selected", PopupMenu.MessageType.Error);
            return;
        }

        if (alignToSelection)
        {
            hasAlignmentSelection = true;
            return;
        }

        vertices = selectionC.GetAllSelectedVertices();
        foreach (var v in vertices)
            vOffsets[v] = GetHandOffset(v.GlobalPosition(model));

        isMoving = true;
        UndoController.instance.SaveCopy();
    }
}
