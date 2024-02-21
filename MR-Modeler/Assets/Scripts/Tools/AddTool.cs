using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class AddTool : SelectToolInterface
{
    public enum AddModes
    {
        Selection, // First Select, then Add automatically (Edge, Triangle, Face)
        Attach, // No select, Add based on closest (Vertex, Edge, Triangle)
        Connect, // No select, Add based on existing Points (Edge, Triangle)
        Alignment, // First Select, the Add manually, use selection for Alignment
    }

    public override string ToolName => "Add";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{ 
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles};

    AddModes addMode = AddModes.Selection;
    bool needSelection => addMode == AddModes.Selection; // || addMode == AddModes.Alignment;
    bool hasSelected = false; // Has selected nodes for mode
    bool isAdding = false;

    private GameObject addPreview;
    private LineRenderer lineRenderer;
    [SerializeField]
    private Material lineMaterial;

    private void Start()
    {
        lineRenderer = new GameObject("LineRenderer - AddTool").AddComponent<LineRenderer>();
        lineRenderer.transform.parent = transform;
        lineRenderer.widthMultiplier = 0.002f;
        lineRenderer.material = lineMaterial;
        lineRenderer.enabled = false;
        lineRenderer.loop = true;
    }

    // Called when the Tool is selected
    public override void OnSelect()
    {
        base.OnSelect();
        lineRenderer.gameObject.SetActive(true);
        
        if(model && model.vertices.Count < 2 && addMode == AddModes.Selection)
        {
            addMode = AddModes.Attach;
        }
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        base.OnUnSelect();
        if (addPreview != null)
        {
            Destroy(addPreview);
            addPreview = null;
        }
        lineRenderer.gameObject.SetActive(false);
    }

    private Vertex[] FindVsForEdge()
    {
        var localP = model.transform.InverseTransformPoint(hand.triggerPos);
        // Get 2 closest vertecies to position
        var vs = model.vertices.OrderBy(v => (v.position - localP).magnitude);
        if (vs.Count() < 2) return null;
        Vertex first = vs.First();
        // Find best Vertex wihout edge to first
        Vertex second = vs.Skip(1).FirstOrDefault(v => model.FindEdge(first, v) == null);
        if (second == null) return null;
        return new Vertex[] { first, second };
    }

    private Vertex[] Find2VsForTriangle()
    {
        var localP = model.transform.InverseTransformPoint(hand.triggerPos);
        // Get 3 closest vertecies to position
        var vs = model.vertices.OrderBy(v => (v.position - localP).magnitude);
        if (vs.Count() < 2) return null;
        Vertex first = vs.First(), second = vs.Skip(1).First();
        return new Vertex[] { first, second };
    }

    private Vertex[] Find3VsForTriangle()
    {
        var localP = model.transform.InverseTransformPoint(hand.triggerPos);
        // Get 3 closest vertecies to position
        var vs = model.vertices.OrderBy(v => (v.position - localP).magnitude);
        if(vs.Count() < 3) return null;
        Vertex first = vs.First(), second = vs.Skip(1).First();
        Vertex third = vs.Skip(2).FirstOrDefault(v => model.FindTriangle(first, second, v) == null);
        if (third == null) return null;
        return new Vertex[] { first, second, third};
        // TODO: Check order
    }


    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
            if (!isAdding)
                addMode = addMode.Next();
            else
                EndPreview();

        if (!hasSelected && needSelection)
            base.OnUpdate();

        if (model == null || model.isLocked) return;

       
        switch (addMode)
        {
            case AddModes.Selection:
                if(hasSelected)
                {
                    AddSelected();
                    hasSelected = false;
                }
                break;
            case AddModes.Attach:
                {
                    if (isAdding)
                    {
                        UpdatePreviewAttach();
                        if (hand.TriggerUp)
                        {
                            AddAttach();
                            EndPreview();
                        }
                    }
                    if (hand.TriggerDown)
                    {
                        //Start preview
                        StartPreview();
                    }
                }
                break;
            case AddModes.Connect:
                {
                    if (isAdding)
                    {
                        UpdatePreviewConnect();
                        if (hand.TriggerUp)
                        {
                            AddConnect();
                            EndPreview();
                        }
                    }
                    if (hand.TriggerDown)
                    {
                        //Start preview
                        StartPreview();
                    }
                }
                break;
            case AddModes.Alignment:
                if (hasSelected)
                {
                    if (isAdding)
                    {
                        UpdatePreviewAlligned();
                        if (hand.TriggerUp)
                        {
                            AddAligned();
                            EndPreview();
                        }
                    }
                    if (hand.TriggerDown)
                    {
                        //Start preview
                        StartPreview();
                    }
                }
                break;
        }                 
    }

    private void AddAligned()
    {
        throw new NotImplementedException();
    }

    private void UpdatePreviewAlligned()
    {
        var aligned = AlignedHandPos();
        var alignedLocal = model.transform.InverseTransformPoint(aligned);
        switch(selectionC.selectionMode) {
            case SelectionMode.Vertecies:
                {
                    var v = selectionC.SelectedVertecies.OrderBy(v => Vector3.Distance(v.position, alignedLocal)).First();
                    addPreview.transform.position = aligned;
                    UpdateLine(aligned, v.GlobalPosition(model));
                    break;
                }
             case SelectionMode.Edges:
                {
                    var v = selectionC.SelectedEdges.OrderBy(e => Vector3.Distance(e.Center, alignedLocal)).First();
                    addPreview.transform.position = aligned;
                    UpdateLine(aligned, model.transform.TransformPoint(v.Center));
                    break;
                }
            case SelectionMode.Triangles:
                {
                    addPreview.transform.position = aligned;
                    lineRenderer.positionCount = 3;
                    // get closest selected triangle
                    var v = selectionC.SelectedTriangles.OrderBy(e => Vector3.Distance(e.Center, alignedLocal)).First();
                    // get 2 closest Vs of triangle to hand position, convert to global
                    var vs = v.Vertecies.OrderBy(v => Vector3.Distance(v.position, aligned)).Take(2).Select(v => model.transform.TransformPoint(v.position));
                    // preview triangle
                    lineRenderer.SetPositions(vs.Append(aligned).ToArray());
                    break;
                }
                case SelectionMode.Faces:
                {
                    addPreview.transform.position = aligned;
                    lineRenderer.positionCount = 3;
                    // get closest selected face
                    var f = selectionC.SelectedFaces.OrderBy(e => Vector3.Distance(e.Center(), alignedLocal)).First();
                    // get 2 closest Vs of border of face to hand position, convert to global
                    var vs = f.BorderVertices().OrderBy(v => Vector3.Distance(v.position, alignedLocal)).Take(2).Select(v => model.transform.TransformPoint(v.position));
                    // preview triangle
                    lineRenderer.SetPositions(vs.Append(aligned).ToArray());
                    break;
                }
        }
    }

    private void StartPreview()
    {
        addPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
        addPreview.transform.localScale *= 0.3f;
        lineRenderer.enabled = true;
        lineRenderer.positionCount = 0;
        isAdding = true;
    }

    private void EndPreview()
    {
        // Cleanup
        lineRenderer.enabled = false;
        Destroy(addPreview);
        addPreview = null;
        modelC.SendModelToFilter();
        isAdding = false;
    }

    private Vector3 AlignedHandPos()
    {
        var h = hand.triggerPos;
        if (selectionC.SelectionCount == 0) return h;
        return selectionC.AlignedPosition(h);
    }

    private void HideLine()
    {
        lineRenderer.positionCount = 0;
    }

    private void UpdateLine(Vector3 p1, Vector3 p2)
    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, p1);
        lineRenderer.SetPosition(1, p2);
    }

    private void UpdatePreviewAttach()
    {
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                // Preview: hand position
                addPreview.transform.position = hand.triggerPos;
                HideLine();
                break;
            case SelectionMode.Edges:
                {
                    // Preview: closest Vertecy to hand + hand pos
                    lineRenderer.positionCount = 2;

                    var p1 = hand.triggerPos;
                    var p2 = model.transform.TransformPoint(selectionC.GetClosestVertex(p1).position);
                    UpdateLine(p1, p2);
                    addPreview.transform.position = p1;
                }
                break;
            case SelectionMode.Triangles:
            case SelectionMode.Faces:
                {
                    // Preview: 2 closest Vs to hand
                    // TODO: Face => Align with closest triangle?
                    lineRenderer.positionCount = 3;
                    var vs = Find2VsForTriangle();
                    if (vs == null) break;
                    var ps = vs.Select(v => v.GlobalPosition(model)).Append(hand.triggerPos).ToArray();
                    lineRenderer.SetPositions(ps);
                    var p = (ps[0] + ps[1] + ps[2]) / 3;
                    addPreview.transform.position = p;
                }
                break;
        }
    }

    private void AddAttach()
    {
        UndoController.instance.SaveCopy();
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                {
                    var p = model.transform.InverseTransformPoint(hand.triggerPos);
                    model.AddVertex(p);
                    return;
                }
            case SelectionMode.Edges:
                {
                    var p = hand.triggerPos;
                    var v1 = selectionC.GetClosestVertex(p);
                    if (v1 == null) return;
                    var v2 = model.AddVertex(model.transform.InverseTransformPoint(p));
                    model.AddEdge(v1, v2);
                    return;
                }
            case SelectionMode.Triangles:
                {
                    var vs = Find2VsForTriangle();
                    if (vs == null) break;
                    var v3 = model.AddVertex(model.transform.InverseTransformPoint(hand.triggerPos));
                    model.AddTriangle(vs.Append(v3).ToArray());
                }
                break;
        }
    }

    private void UpdatePreviewConnect()
    {
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                // Preview: hand to aligned position of hand
                addPreview.transform.position = AlignedHandPos();
                UpdateLine(hand.triggerPos, addPreview.transform.position);
                break;
            case SelectionMode.Edges:
                {
                    // Preview: two closest Vertecies to hand
                    lineRenderer.positionCount = 2;
                    var vs = FindVsForEdge();
                    if(vs == null) break;
                    lineRenderer.SetPositions(vs.Select(v => model.transform.TransformPoint(v.position)).ToArray());
                    var p = (vs[0].position + vs[1].position) / 2;
                    addPreview.transform.position = model.transform.TransformPoint(p);
                }
                break;
            case SelectionMode.Triangles:
            case SelectionMode.Faces:
                {
                    // Preview: 3 closest Vs to hand
                    lineRenderer.positionCount = 3;
                    var vs = Find3VsForTriangle();
                    if (vs == null) break;
                    lineRenderer.SetPositions(vs.Select(v => model.transform.TransformPoint(v.position)).ToArray());
                    var p = (vs[0].position + vs[1].position + vs[2].position) / 3;
                    addPreview.transform.position = model.transform.TransformPoint(p);
                }
                break;
        }
    }

    private void AddConnect()
    {
        UndoController.instance.SaveCopy();
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                model.AddVertex(model.transform.InverseTransformPoint(AlignedHandPos()));
                break;
            case SelectionMode.Edges:
                {
                    var vs = FindVsForEdge();
                    if (vs == null) break;
                    model.AddEdge(vs[0], vs[1]);
                }
                break;
            case SelectionMode.Triangles:
                {
                    var vs = Find3VsForTriangle();
                    if (vs == null) break;
                    model.AddTriangle(vs);
                }
                break;
        }
    }

    private void AddSelected()
    {
        UndoController.instance.SaveCopy();
        // Add based on Selection
        var v = selectionC.GetAllSelectedVertices();
        switch (v.Length)
        {
            case 0:
            case 1:
                return;
            case 2:
                {
                    Vertex v1 = v[0], v2 = v[1];
                    // check if edge exists
                    if (model.FindEdge(v1, v2) != null) break;
                    // check if face with both Vs exists
                    Face f = v1.Faces().Intersect(v2.Faces()).FirstOrDefault();
                    if(f == null)
                    {
                        model.AddEdge(v1, v2);
                        break;
                    }

                    // Add Edge to face
                    // find Triangles that intersect edge
                    var tsToSplit = f.triangles.Where(t => t.Edges.Any(e => Math3d.AreLineSegmentsCrossing(e.Start.position, e.End.position, v1.position, v2.position)));
                    foreach(var t in tsToSplit)
                        model.Split(t,v1.position, v2.position);
                    modelC.SendModelToFilter();
                }
                break;
            case 3:
                model.AddTriangle(v);
                modelC.SendModelToFilter();
                break;
            case 4:
                { 
                    Triangle t1 = model.FindTriangle(v[0], v[1], v[2]);
                    Triangle t2 = model.FindTriangle(v[2], v[3], v[0]);
                    if (t1 == null && t2 == null)
                    {
                        t1 = model.FindTriangle(v[0], v[1], v[3]);
                        t2 = model.FindTriangle(v[2], v[3], v[1]);
                    }

                    if (t1 != null && t2 != null)
                    {
                        // Combine to Plane
                        var averageNormal = (t1.Normal + t2.Normal) / 2;
                        var averageCenter = (t1.Center + t2.Center) / 2;
                        foreach (var vertex in v)
                            vertex.position = Math3d.ProjectPointOnPlane(averageNormal, averageCenter, vertex.position);
                        model.RemoveTriangle(t2);
                        t1.face.AddTriangle(t2);
                        model.CheckTriangleFace(t2);
                        selectionC.UpdateSelectionMesh();
                        modelC.SendModelToFilter();
                    }
                    else
                    {
                        if (t1 == null && t2 == model.FindTriangle(v[2], v[3], v[0]))
                            model.AddTriangle(v[0], v[1], v[2]);
                        else
                            model.AddTriangle(v[0], v[1], v[3]);
                        if (t2 == null && t1 == model.FindTriangle(v[0], v[1], v[2]))
                            model.AddTriangle(v[2], v[3], v[0]);
                        else
                            model.AddTriangle(v[2], v[3], v[1]);
                        modelC.SendModelToFilter();
                    }
                }
                break;
        }
        selectionC.Clear();
    }

    public override string GetInfoText()
    {
        if (model == null || model.isLocked) return "Model is Locked";

        switch (addMode)
        {
            case AddModes.Selection:
                if (selectionC.targetMode == TargetMode.Single)
                    return "Selection mode, Since at least Two points are required, the Single mode is not supported.";
                var v = model.vertices.Count;
                if (v < 2)
                    return "Selection mode, Not enough Vertecies in Model, select a different Mode to get started.";

                v = selectionC.GetAllSelectedVertices().Length;
                if (v> 4)
                    return "Selection mode, Too many Vertecies Selected.";
                return "Selection mode, elements are added based on the number of selected points. " +
                    "Two points form an Edge, Three a Triangle, Four a Face.";
            case AddModes.Attach:
                switch (selectionC.selectionMode)
                {
                    case SelectionMode.Vertecies:
                        return "Attach mode, Add an unconnected point.";
                    case SelectionMode.Edges:
                        return "Attach mode, An Edge is added to the closest point.";
                    case SelectionMode.Triangles:
                        return "Attach mode, A Triangle is added to the 2 closest points.";
                    default:
                        return "Attach mode, The " + selectionC.selectionMode + " is not supported.";

                }
            case AddModes.Connect:
                switch (selectionC.selectionMode)
                {
                    case SelectionMode.Vertecies:
                        return "Connect mode, Add an unconnected point.";
                    case SelectionMode.Edges:
                        return "Connect mode, An Edge is added by finding the 2 closest unconnected points.";
                    case SelectionMode.Triangles:
                        return "Connect mode, A Triangle is added by finding the 3 closest unconnected points.";
                    default:
                        return "Connect mode, The " + selectionC.selectionMode + " is not supported.";

                }
        }
        return "Mode not supported";
    }

    public override string GetButtonText()
    {
        if (!hasSelected && needSelection)
            return "Select: (Trigger), Change Mode: (A)";
        if (!isAdding)
            return "Add: (Trigger), Change Mode: (A)";        
        else
            return "Add: (Release), Cancel: (A)";
    }

    public override string GetDescription()
    {
        return "The add tool can be used to add points, edges or triangles. " +
            "The Tool has the Selection, Attatch and Connect modes. " +
            "In the Selection mode, elements are added depending on the number of selected vertecies."+
            "In the others, hold (Trigger) to preview the changes, press (A) to cancel.";
    }

    protected override void OnSelected()
    {
        if (selectionC.GetAllSelectedVertices().Length == 0) return;
        hasSelected = true;
    }
}
