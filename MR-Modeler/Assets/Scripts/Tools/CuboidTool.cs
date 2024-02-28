using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CuboidTool : ToolInterface
{
    private enum CuboidStep
    {
        empty,
        firstPosition, // preview/place first position
        firstPositionWait, // wait for triggerDown
        secondPosition, // preview Edge/Place second position
        secondPositionWait, // wait
        thirdPosition, // preview Plane/Place third position
        thirdPositionWait, // wait 
        fourthPosition, // preview Cuboid/Place last position
    }
    public override bool BlockGrab() => new[]{ CuboidStep.firstPosition,
    CuboidStep.secondPosition,CuboidStep.thirdPosition, CuboidStep.fourthPosition
    }.Contains(current_step);

    Vertex firstV = null, secondV = null, thirdV = null, fourthV = null;
    Vertex firstV2 = null; // created when placing third
    Vertex firstV3 = null, secondV3 = null, thirdV3 = null; // created when placing fourth
    GameObject preview_position = null;

    List<LineRenderer> lines = new();

    CuboidStep current_step = CuboidStep.empty;
    public override string ToolName => "Cuboid";
    public override SelectionMode[] SupportedModes => new SelectionMode[0];
    public override string GetDescription()
    {
        return "Form a 3D cuboid by placing 4 corner points with the trigger button. " +
            "Hold Trigger to preview the action.";
    }
    public void Cancel()
    {
        current_step = CuboidStep.empty;
        foreach (var v in new[] { firstV, secondV, thirdV, fourthV, firstV2, firstV3, secondV3, thirdV3 })
            if (v != null)
                model.RemoveVertex(v);
        modelC.UpdateMesh();
        EndPreview();
    }

    public override void OnUnSelect()
    {
        Cancel();
    }

    public override string GetInfoText()
    {
        switch (current_step)
        {
            case CuboidStep.empty:
                return "Press Trigger to start placing the first point";
            case CuboidStep.firstPosition:
                return "Release Trigger to place the first point";
            case CuboidStep.firstPositionWait:
                return "Press Trigger to start placing the second point";
            case CuboidStep.secondPosition:
                return "Release Trigger to place the second point";
            case CuboidStep.secondPositionWait:
                return "Press Trigger to start placing the third point";
            case CuboidStep.thirdPosition:
                return "Release Trigger to place the third point";
            case CuboidStep.thirdPositionWait:
                return "Press Trigger to start placing the fourth point";
            case CuboidStep.fourthPosition:
                return "Release Trigger to place the fourth point";
            default:
                return "";
        }       
    }

    public override string GetButtonText()
    {
        if(current_step == CuboidStep.empty)
            return "Mark Position: (Trigger)";
        return "Mark Position: (Trigger), Cancel: (A)";
    }

    void UpdatePreview()
    {
        Vector3 handP = hand.triggerPos;
        switch (current_step)
        {
            case CuboidStep.firstPosition:
                if(preview_position == null)
                    preview_position = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
                break;
            case CuboidStep.firstPositionWait:
                preview_position.SetActive(false);
                return;
            case CuboidStep.secondPosition:
                if(lines.Count == 0)
                {
                    preview_position.SetActive(true);
                    lines.Add(PrefabHelper.prefabs.CreateLineRenderer(transform, positionCount: 2));
                    lines[0].SetPosition(0, firstV.GlobalPosition(model));
                }
                lines[0].SetPosition(1, handP);
                break;
            case CuboidStep.secondPositionWait:
                if(lines.Count > 0)
                {
                    preview_position.SetActive(false);
                    foreach (var line in lines)
                        Destroy(line.gameObject);
                    lines.Clear();
                }
                return;
            case CuboidStep.thirdPosition:
                /**
                 * 1---x
                 *  \ / \
                 *   2---3*
                 */
                if (lines.Count == 0)
                {
                    preview_position.SetActive(true);
                    lines.Add(PrefabHelper.prefabs.CreateLineRenderer(transform, positionCount: 4));
                    lines[0].SetPosition(0, firstV.GlobalPosition(model));
                    lines[0].SetPosition(3, secondV.GlobalPosition(model));
                    lines.Add(PrefabHelper.prefabs.CreateLineRenderer(transform, positionCount: 2));
                    lines[1].SetPosition(0, secondV.GlobalPosition(model));
                    lines.Add(PrefabHelper.prefabs.CreateLineRenderer(transform, positionCount: 2));
                    lines[2].SetPosition(0, firstV.GlobalPosition(model));
                }
                // update 1-x-3-2*
                var t = firstV.GlobalPosition(model) + handP - secondV.GlobalPosition(model);
                lines[0].SetPosition(1, t);
                lines[0].SetPosition(2, handP);
                // update  2-x
                lines[1].SetPosition(1, t);
                // update  1-3*
                lines[2].SetPosition(1, handP);
                break;

            case CuboidStep.thirdPositionWait:
                if (lines.Count > 0)
                {
                    preview_position.SetActive(false);
                    foreach (var line in lines)
                        Destroy(line.gameObject);
                    lines.Clear();
                }
                return;
            case CuboidStep.fourthPosition:
                {

                    /**
                    * 1*--4*
                    * |\  |\
                    * | \ 1'\
                    * 1 2*--3*   3*=handTrigger.pos
                    *  \|   |
                    *   2---3
                    **/
                    if (lines.Count == 0)
                    {
                        preview_position.SetActive(true);
                        foreach (var v in new Vertex[] { firstV, secondV, thirdV, firstV2 })
                        {
                            var lr = PrefabHelper.prefabs.CreateLineRenderer(transform, positionCount: 2);
                            lines.Add(lr);
                            lr.SetPosition(0, v.GlobalPosition(model));
                        }
                        lines.Add(PrefabHelper.prefabs.CreateLineRenderer(transform, positionCount: 4, loop: true));
                    }
                    var diff = handP - thirdV.GlobalPosition(model);
                    // calc pos of 1*-4*
                    var firstS = firstV.GlobalPosition(model) + diff;
                    var secondS = secondV.GlobalPosition(model) + diff;
                    var thirdS = handP;
                    var fourthS = firstV2.GlobalPosition(model) + diff;
                    // update horizontal edges
                    lines[0].SetPosition(1, firstS);
                    lines[1].SetPosition(1, secondS);
                    lines[2].SetPosition(1, thirdS);
                    lines[3].SetPosition(1, fourthS);
                    // update Top edges
                    lines[4].SetPositions(new Vector3[] {firstS, secondS, thirdS, fourthS });
                }
                break;
        }
        preview_position.transform.position = handP;
    }

    void EndPreview()
    {
        foreach (var line in lines)
            Destroy(line.gameObject);
        lines.Clear();

        Destroy(preview_position);
        preview_position = null;

        firstV = secondV = thirdV = fourthV = null;
        firstV2 = firstV3 = secondV3 = thirdV3 = null;
    }

    void PlaceNextPosition()
    {
        /**
         * second:
         * 1---1' (firstV2)
         *  \   \
         *   2---3
         *   
         * third:
         * 1+--3+ (firstV3, ...)
         * |\  |\
         * 1 2+--4
         *  \|   |
         *   2---3
         */
        switch (current_step)
        {
            case CuboidStep.firstPosition:
                UndoController.instance.SaveCopy();
                firstV = model.AddVertexGlobal(hand.triggerPos);
                break;
            case CuboidStep.secondPosition:
                secondV = model.AddVertexGlobal(hand.triggerPos);
                model.AddEdge(firstV, secondV);
                break;
            case CuboidStep.thirdPosition:
                thirdV = model.AddVertexGlobal(hand.triggerPos);
                firstV2 = model.AddVertex(thirdV.position - secondV.position + firstV.position);
                model.AddEdge(secondV, thirdV); 
                model.AddEdge(thirdV, firstV2);
                model.AddEdge(firstV, firstV2);
                break;
            case CuboidStep.fourthPosition:
                {
                    fourthV = model.AddVertexGlobal(hand.triggerPos);
                    Vector3 diff = fourthV.position - thirdV.position;
                    Vector3 center = firstV.position + (secondV.position - firstV.position) / 2
                        + (thirdV.position - secondV.position) / 2 + (fourthV.position - thirdV.position) / 2;
                    firstV3 = model.AddVertex(firstV.position + diff);
                    secondV3 = model.AddVertex(secondV.position + diff);
                    thirdV3 = model.AddVertex(firstV2.position + diff);
                    void AddFaceAuto(Vertex v1, Vertex v2, Vertex v3, Vertex v4)
                    {
                        model.AddTriangle(v1, v2, v3, !OrientationHelper.PointOnInside(v1, v2, v3, center));
                        model.AddTriangle(v3, v4, v1, !OrientationHelper.PointOnInside(v2, v4, v1, center));
                    }
                    AddFaceAuto(firstV, secondV, thirdV, firstV2); // bottom
                    AddFaceAuto(firstV3, secondV3, fourthV, thirdV3); // top
                    AddFaceAuto(firstV, firstV3, secondV3, secondV); // left
                    AddFaceAuto(thirdV3, firstV2, thirdV, fourthV); // right
                    AddFaceAuto(firstV, firstV3, thirdV3, firstV2); // back
                    AddFaceAuto(secondV, thirdV, fourthV, secondV3); // front
                }
                break;
        }
        modelC.UpdateMesh();
        AudioHelper.PlayPress();
    }

    // Update is called once per frame
    public override void OnUpdate()
    {

        if(current_step != CuboidStep.empty)
        {
            if (OVRInput.GetDown(OVRInput.Button.One))
            {
                PopupMenu.SetMessege("Canceled", PopupMenu.MessageType.Info);
                AudioHelper.PlayStop();
                Cancel();
                return;
            }

            UpdatePreview();
            if (hand.TriggerDown)
            {
                // leave wait state
                current_step = current_step.Next();
                AudioHelper.PlayPoke();
            }

            if (hand.TriggerUp)
            {
                PlaceNextPosition();
                // go into wait state
                current_step = current_step.Next();
                if (current_step == CuboidStep.empty)
                    EndPreview();
            }
        }
        else if (hand.TriggerDown)
        {
            current_step = CuboidStep.firstPosition;
            if(model == null)
            {
                modelC.AddModel();
                modelC.transform.position = hand.triggerPos;
                modelC.UpdateMesh();
            }
            AudioHelper.PlayPoke();
        }
    }

    public override bool RequiresModel() => false;
}
