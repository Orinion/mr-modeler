using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class AddTool : SelectToolInterface
{
    public enum AddModes
    {
        Selection, // First Select, then Add automatically (Edge, Triangle, Face)
        Attach, // No select, Add based on closest (Vertex, Edge, Triangle)
        Connect, // No select, Add based on existing Points (Edge, Triangle)
    }

    public override string ToolName => "Add";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{ 
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, /*SelectionMode.Faces*/}; 
    // TODO Fix Add Faces

    AddModes addMode = AddModes.Attach;
    bool needSelection => addMode == AddModes.Selection;
    bool hasSelected = false; // Has selected nodes for mode
    bool isAdding = false;

    private GameObject addPreview;
    private LineRenderer lineRenderer;
    [SerializeField]
    private Material lineMaterial;
    SelectionModeController smc => SelectionModeController.Instance;
    Vector3 camera_local => model.transform.InverseTransformPoint(MrMenu.instance.center_camera.transform.position);

    private void Start()
    {
        lineRenderer = PrefabHelper.CreateLineRenderer(transform, lineMaterial,
            widthMultiplier: 0.002f, loop: true, enabled: false);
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
        UpdateSelection();
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        base.OnUnSelect();
        if (addPreview != null)
        {
            EndPreview();
        }
        lineRenderer.gameObject.SetActive(false);
    }

    private Vertex[] FindVsForEdge()
    {
        var localP = model.transform.InverseTransformPoint(hand.triggerPos);
        // Get 2 closest vertecies to position
        var vs = model.vertices.OrderBy(v => v.Distance(localP));
        if (vs.Count() < 2) return null;
        Vertex first = vs.First();
        // Find best Vertex wihout edge to first
        Vertex second = vs.Skip(1).OrderBy(v => {
            // Calculate the distance of the edge build with the first 2 Vs to the hand.
            var result = Math3d.ProjectPointOnLineSegment(first.position, v.position, localP);
            return Vector3.Distance(result, localP);
        }).FirstOrDefault(v => model.FindEdge(first, v) == null);
        if (second == null) return null;
        return new Vertex[] { first, second };
    }

    private Vertex[] Find2VsForTriangle()
    {
        if (model.vertices.Count < 2) return null;

        var localP = model.transform.InverseTransformPoint(hand.triggerPos);
        // Get 2 closest vertecies to position
        var vs = model.vertices.OrderBy(v => v.Distance(localP));
        // closest edge
        var e = model.edges.OrderBy(e => e.Distance(localP)).FirstOrDefault();
        Vertex first = vs.First(), second = vs.Skip(1).Where(v=>Triangle.CanCreateAnyDirection(first,v)).First();
        // check if edge closer than vs
        if (e == null || (first.Distance(localP) + second.Distance(localP))/2 < e.Distance(localP))
            return new Vertex[] { first, second };
        else
            return e.vertices;
    }

    private Vertex[] Find3VsForTriangle()
    {
        if (model.vertices.Count < 3) return null;
        var localP = model.transform.InverseTransformPoint(hand.triggerPos);
        // Get 3 closest vertecies to position
        var vs = model.vertices.OrderBy(v => v.Distance(localP));
        Vertex first = vs.First(), second = vs.Skip(1).First();
        int rest = Math.Min(5, vs.Count() - 2);
        var third = vs.Skip(2).Where(v=>Triangle.CanCreateAnyDirection(first,second,v)).OrderBy(v => {
            // Calculate the distance of the trianngle build with the first 2 Vs to the hand.
            Math3d.ClosestPointOnTriangleToPoint(first.position, second.position, v.position, localP, out Vector3 result);
            return Vector3.Distance(result, localP);
            // Then take 5 best matches and order by distance again
        }).Take(rest).OrderBy(v => v.Distance(localP)).FirstOrDefault(v => model.FindTriangle(first, second, v) == null);
        if (third == null) return null;
        return new Vertex[] { first, second, third};
    }

    private Triangle FindTriangleForFace()
    {
        if (model.faces.Count == 0) return null;
        var localP = model.transform.InverseTransformPoint(hand.triggerPos);

        var face = model.faces.OrderBy(f => f.Distance(localP)).First();
        return face.triangles.OrderBy(t => t.Distance(localP)).First();
    }

    void UpdateSelection()
    {
        if (addMode == AddModes.Selection)
        {
            smc.UpdateInteractable(new[] { TargetMode.Multiple, TargetMode.Box });
            smc.UpdateInteractable(new[] { SelectionMode.Vertecies });
        }
        else
        {
            smc.UpdateInteractable(new[] { TargetMode.Single });
            smc.UpdateInteractable(new[] { SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles });
        }

    }
    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            AudioHelper.PlayPoke();
            if (!isAdding)
            {
                addMode = addMode.Next();
                UpdateSelection();
            }
            else
                EndPreview();
        }
        
        // Auto switch Targetmode
        if(addMode == AddModes.Selection && model.vertices.Count < 2)
        {
                addMode = AddModes.Attach;
                UpdateSelection();
        }

        if (!hasSelected && needSelection)
            base.OnUpdate();

        switch (addMode)
        {
            case AddModes.Selection:
                modelC.DrawOnlyBorder = false;
                if (hasSelected)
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
        modelC.UpdateMesh();
        isAdding = false;
    }

    private void HideLine()
    {
        lineRenderer.positionCount = 0;
    }

    private void UpdateLine(Vector3 p1, Vector3 p2)
    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPositions(new []{p1, p2});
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
                {
                    // Preview: 2 closest Vs to hand
                    lineRenderer.positionCount = 3;
                    var vs = Find2VsForTriangle();
                    if (vs == null) break; 
                    var ps = vs.Select(v => v.GlobalPosition(model)).Append(hand.triggerPos).ToArray();
                    lineRenderer.SetPositions(ps);
                    var p = (ps[0] + ps[1] + ps[2]) / 3;
                    addPreview.transform.position = p;
                }
                break;
            case SelectionMode.Faces:
            {
                    // Preview: 2 closest Vs to hand
                    lineRenderer.positionCount = 3;
                    var t = FindTriangleForFace();
                    if (t == null) break;
                    // closest edge
                    var local = model.transform.InverseTransformVector(hand.triggerPos);
                    var aligned = OrientationHelper.AlignToTriangle(t, local);
                    var e = t.Edges.OrderBy(e => (e.Center - aligned).magnitude ).First();

                    var ps = e.vertices.Select(v => v.position).Append(aligned).Select(v => model.transform.TransformVector(v)).ToArray();
                    lineRenderer.SetPositions(ps);
                    var p = (ps[0] + ps[1] + ps[2]) / 3;
                    addPreview.transform.position = p;
            }
            break;
        }
    }

    private void AddAttach()
    {
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                {
                    var p = model.transform.InverseTransformPoint(hand.triggerPos);
                    UndoController.instance.SaveCopy();
                    model.AddVertexGlobal(hand.triggerPos);
                    return;
                }
            case SelectionMode.Edges:
                {
                    var p = hand.triggerPos;
                    var v1 = selectionC.GetClosestVertex(p);
                    if (v1 == null)
                    {
                        PopupMenu.SetMessege("No Point found.");
                        return;
                    }
                    UndoController.instance.SaveCopy();
                    var v2 = model.AddVertexGlobal(p);
                    model.AddEdge(v1, v2);
                    return;
                }
            case SelectionMode.Triangles:
                {
                    var vs = Find2VsForTriangle();
                    if (vs == null)
                    {
                        PopupMenu.SetMessege("No Points found.");
                        return;
                    }
                    UndoController.instance.SaveCopy();
                    var v3 = model.AddVertexGlobal(hand.triggerPos);
                    model.AddTriangle(vs.Append(v3).ToArray(), camera_local);
                }
                break;
            case SelectionMode.Faces:
                {
                    var t = FindTriangleForFace();
                    if (t == null) {
                        PopupMenu.SetMessege("No Triangle found.");
                        return;
                    }
                    // closest edge
                    var local = model.transform.InverseTransformVector(hand.triggerPos);
                    var aligned = OrientationHelper.AlignToTriangle(t, local);
                    // get closest edge of t to hand position
                    var e = t.Edges.OrderBy(e => (e.Center - aligned).magnitude).First();
                    var v3 = model.AddVertex(aligned);
                    model.AddTriangle(e.vertices.Append(v3).ToArray(), t.Center+t.Normal);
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
                addPreview.transform.position = hand.triggerPos;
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
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                UndoController.instance.SaveCopy();
                model.AddVertexGlobal(hand.triggerPos);
                break;
            case SelectionMode.Edges:
                {
                    var vs = FindVsForEdge();
                    if (vs == null)
                    {
                        PopupMenu.SetMessege("No 2 Points for Edge found.");
                        return;
                    }
                    UndoController.instance.SaveCopy();
                    model.AddEdge(vs[0], vs[1]);
                }
                break;
            case SelectionMode.Triangles:
                {
                    var vs = Find3VsForTriangle();
                    if (vs == null)
                    {
                        PopupMenu.SetMessege("No 3 Points for Triangle found.");
                        return;
                    }
                    UndoController.instance.SaveCopy();
                    if(model.AddTriangle(vs, camera_local) == null)
                    {
                        PopupMenu.SetMessege("Failed to create Triangle.");
                        return;
                    }
                }
                break;
        }
    }

    private void AddSelected()
    {
        // Add based on Selection
        var vs = selectionC.GetAllSelectedVertices();

        switch (vs.Length)
        {
            case 0:
            case 1:
                PopupMenu.SetMessege("Not enough Points selected.");
                return;
            case 2:
                {
                    Vertex v1 = vs[0], v2 = vs[1];
                    // check if edge exists
                    if (model.FindEdge(v1, v2) != null) break;
                    // check if face with both Vs exists
                    UndoController.instance.SaveCopy();
                    Face f = v1.Faces().Intersect(v2.Faces()).FirstOrDefault();
                    if(f == null)
                    {
                        model.AddEdge(v1, v2);
                        break;
                    }

                    // Add Edge to face
                    model.Split(f.triangles.ToArray(), v1.position, v2.position);
                    break;
                }
            case 3:
                UndoController.instance.SaveCopy();
                if(model.AddTriangle(vs, camera_local) == null)
                    PopupMenu.SetMessege("Failed to create Triangle.");
                break;
            default:
                {
                    UndoController.instance.SaveCopy();
                    List<Vertex> unordererd = vs.ToList();
                    Vertex last = unordererd.First();
                    List<Vertex> orderedList = new(){ last };
                    unordererd.Remove(last);
                    while (unordererd.Any())
                    {
                        bool found_one = false;
                        foreach(Vertex v in  unordererd)
                        {
                            if (v.GetNeighbors().Contains(last)) {
                                last = v;
                                found_one = true;
                                break;
                            }
                        }
                        if (!found_one)
                        {
                            last = unordererd.OrderBy(v => last.Distance(v)).First();
                        }
                        orderedList.Add(last);
                        unordererd.Remove(last);
                    }
                    if (orderedList.Count == 0)
                        PopupMenu.SetMessege("No Triangles to add found.");
                    for (int i = 1; i < orderedList.Count-1; i++)
                    {
                        if(model.AddTriangle(orderedList[0], orderedList[i], orderedList[i+1]) == null)
                        {
                            PopupMenu.SetMessege("Failed to create Triangle.");
                        }
                    }
                }
                break;
        }
        modelC.UpdateMesh();
        selectionC.Clear();
    }

    public override string GetInfoText()
    {
        if (model == null || model.isLocked) return "Model is Locked";

        switch (addMode)
        {
            case AddModes.Selection:
                if (selectionC.targetMode == TargetMode.Single)
                    return "<u>Selection</u>: At least Two points are required, the Single mode is not supported.";
                if (model.vertices.Count < 2)
                    return "<u>Selection</u>: Not enough Points, select a different Mode to get started.";

                var v = selectionC.GetAllSelectedVertices().Length;
                if (v > 2)
                    return "<u>Selection</u>, Three or more Points form Triangles.";
                if (v == 2)
                    return "<u>Selection</u>, Two Points form an Edge.";
                return "<u>Selection</u> mode: elements are added based on the number of selected Points. " +
                    "Two points form an Edge, Three or more form Triangles.";
            case AddModes.Attach:
                switch (selectionC.selectionMode)
                {
                    case SelectionMode.Vertecies:
                        return "Add an unconnected point.";
                    case SelectionMode.Edges:
                        return "<u>Attach</u>, An Edge is added to the closest point.";
                    case SelectionMode.Triangles:
                        return "<u>Attach</u>, A Triangle is added to the 2 closest points.";
                    case SelectionMode.Faces:
                        return "<u>Attach</u>, A Triangle is added to the closest Face.";
                    default:
                        return "<u>Attach</u>, The " + selectionC.selectionMode + " is not supported.";

                }
            case AddModes.Connect:
                switch (selectionC.selectionMode)
                {
                    case SelectionMode.Vertecies:
                        return "Add an unconnected point.";
                    case SelectionMode.Edges:
                        return "<u>Connect</u>, Add Edge between 2 closest unconnected points.";
                    case SelectionMode.Triangles:
                        return "<u>Connect</u>, Add Triangle between 3 closest unconnected points.";
                    default:
                        return "<u>Connect</u>, The " + selectionC.selectionMode + " is not supported.";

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
            "The Tool has the <u>Selection</u>, <u>Attatch</u> and <u>Connect</u> modes. " +
            "Hold (Trigger) to preview the changes, press (A) to cancel. " +
            "Added Triangles always face the user.";
    }

    protected override void OnSelected()
    {
        if (selectionC.GetAllSelectedVertices().Length == 0) return;
        hasSelected = true;
    }
}
