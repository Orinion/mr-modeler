using System.Linq;
using UnityEngine;

public class AddTool : ToolInterface
{
    public override string ToolName => "Add";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{ 
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles};

    private bool AlignToSelection = true;
    private GameObject addPreview;
    private LineRenderer lineRenderer;
    [SerializeField]
    private Material lineMaterial;

    private void Start()
    {
        var lr = new GameObject("LineRenderer - AddTool");
        lr.transform.parent = transform;
        lineRenderer = lr.AddComponent<LineRenderer>();
        lineRenderer.widthMultiplier = 0.01f;
        lineRenderer.material = lineMaterial;
        lineRenderer.enabled = false;
        lineRenderer.loop = true;
        lineRenderer.positionCount = 3;
    }

    // Called when the Tool is selected
    public override void OnSelect()
    {
        lineRenderer.gameObject.SetActive(true);
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if (addPreview)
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
        Vertex second = vs.Skip(1).FirstOrDefault(v => model.FindEdge(first, v) == null);
        if (second == null) return null;
        return new Vertex[] { first, second };
    }

    private Vertex[] FindVsForTriangle()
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
        if (model == null || model.isLocked) return;

        if (addPreview != null)
        {
            UpdatePreview();
            if (hand.TriggerUp)
            {
                EndPreview();
            }
            if (OVRInput.GetDown(OVRInput.Button.One))
            {
                // Abort
                lineRenderer.enabled = false;
                Destroy(addPreview);
                addPreview = null;
            }
            return;
        }
        else
        {
            if (OVRInput.GetDown(OVRInput.Button.One))
                AlignToSelection = !AlignToSelection;
        }

        if (hand.TriggerDown)
        {
            //Start preview
            addPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            addPreview.transform.localScale *= 0.3f;
            lineRenderer.enabled = true;
            return;
        }
        if(OVRInput.GetDown(OVRInput.Button.Two))
        {
            AddSelected();
        }
    }

    private void EndPreview()
    {
        UndoController.instance.SaveCopy();
        // Add to model
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                var localP = model.transform.InverseTransformPoint(AlignedHandPos());
                model.AddVertex(localP);
                break;
            case SelectionMode.Edges:
                var vs = FindVsForEdge();
                model.AddEdge(vs.First(), vs.Last());
                break;
            case SelectionMode.Triangles:
                model.AddTriangle(FindVsForTriangle());
                break;
            case SelectionMode.Faces:
                break;
        }
        // Cleanup
        lineRenderer.enabled = false;
        Destroy(addPreview);
        addPreview = null;
        modelC.SendModelToFilter();
    }

    private Vector3 AlignedHandPos()
    {
        var h = hand.triggerPos;
        if (!AlignToSelection || selectionC.SelectionCount == 0) return h;
        return selectionC.AlignedPosition(h);
    }

    private void UpdatePreview()
    {
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                lineRenderer.positionCount = 2; 

                addPreview.transform.position = AlignedHandPos();
                lineRenderer.SetPosition(0, hand.triggerPos);
                lineRenderer.SetPosition(1, addPreview.transform.position);
                break;
            case SelectionMode.Edges:
                {
                    lineRenderer.positionCount = 2;
                    var vs = FindVsForEdge();
                    if(vs == null) break;
                    var ps = vs.Select(v => model.transform.TransformPoint(v.position)).ToArray();
                    lineRenderer.SetPositions(vs.Select(v => model.transform.TransformPoint(v.position)).ToArray());
                    var p = (vs[0].position + vs[1].position) / 2;
                    addPreview.transform.position = model.transform.TransformPoint(p);
                }
                break;
            case SelectionMode.Triangles:
                {
                    lineRenderer.positionCount = 3;
                    var vs = FindVsForTriangle();
                    if (vs == null) break;
                    var ps = vs.Select(v => model.transform.TransformPoint(v.position)).ToArray();
                    lineRenderer.SetPositions(vs.Select(v => model.transform.TransformPoint(v.position)).ToArray());
                    var p = (vs[0].position + vs[1].position + vs[2].position) / 3;
                    addPreview.transform.position = model.transform.TransformPoint(p);
                }
                break;
            case SelectionMode.Faces:
                {
                    lineRenderer.positionCount = 3;
                    var vs = FindVsForTriangle();
                    if (vs == null) break;
                    var ps = vs.Select(v => model.transform.TransformPoint(v.position)).ToArray();
                    lineRenderer.SetPositions(vs.Select(v => model.transform.TransformPoint(v.position)).ToArray());
                    var p = (vs[0].position + vs[1].position + vs[2].position) / 3;
                    addPreview.transform.position = model.transform.TransformPoint(p);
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
                }
                break;
            case 3:
                model.AddTriangle(v);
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
                        if (t1 == null)
                            model.AddTriangle(new Vertex[] { v[0], v[1], v[2] });
                        if (t2 == null)
                            model.AddTriangle(new Vertex[] { v[2], v[3], v[0] });
                        modelC.SendModelToFilter();
                    }
                }
                break;

        }
    }

    public override string GetInfoText()
    {
        if (model.isLocked) return "Model is Locked";
        if (!SupportedModes.Contains(selectionC.selectionMode))
            return "Mode not supported";
        if (AlignToSelection && (selectionC.selectionMode != SelectionMode.Vertecies)) return "Alignment only supports Vertecies";
        if (AlignToSelection && (selectionC.SelectionCount > 0)) return "Add Vertex aligned to selection";

        return "Add Vertex, Edge or Triangle.";
    }
    public override string GetButtonText()
    {
        if (addPreview == null)
            return "Add Closest: (Trigger), \nAlign: (A), Add Using Selection: (B)";        
        else
            return "Add: (Release), Cancel: (A)";
    }

    public override string GetDescription()
    {
        return "The add tool can be used to add vertecies, edges or triangles. " +
            "Using the alignment option, the vertecies can automatically get aligned to the selected parts." +
            "Hold (Trigger) to preview the changes, release to add or press (A) to cancel." +
            "Triangles can also be added by first selecting the vertecies with the select tool.";
    }
}
