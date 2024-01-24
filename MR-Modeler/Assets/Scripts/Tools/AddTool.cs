using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AddTool : ToolInterface
{
    public override string ToolName => "Add";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{ 
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles};

    private ModelController controller => ModelController.Instance;
    private SelectionController selectionC => SelectionController.Instance;
    private Model model => controller.SelectedModel;


    private GameObject addPreview;
    private LineRenderer lineRenderer;
    [SerializeField]
    Material lineMaterial;

    // Called when the Tool is selected
    public override void OnSelect()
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

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if (addPreview)
        {
            Destroy(addPreview);
            addPreview = null;
        }
        Destroy(lineRenderer.gameObject);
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
        if (model.isLocked) return;

        if (addPreview != null)
        {
            // Update preview position
            switch (selectionC.selectionMode)
            {
                case SelectionMode.Vertecies:
                    addPreview.transform.position = hand.triggerPos;
                    break;
                case SelectionMode.Edges:
                    {
                        lineRenderer.positionCount = 2;
                        var vs = FindVsForEdge();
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
                        var ps = vs.Select(v => model.transform.TransformPoint(v.position)).ToArray();
                        lineRenderer.SetPositions(vs.Select(v => model.transform.TransformPoint(v.position)).ToArray());
                        var p = (vs[0].position + vs[1].position + vs[2].position) / 3;
                        addPreview.transform.position = model.transform.TransformPoint(p);
                    }
                    break;
            }
            // End Prevíew?
            if (hand.TriggerUp )
            {
                // Add to model
                switch (selectionC.selectionMode)
                {
                    case SelectionMode.Vertecies:
                        var localP = model.transform.InverseTransformPoint(hand.triggerPos);
                        model.AddVertex(localP);
                        break;
                    case SelectionMode.Edges:
                        var vs = FindVsForEdge();
                        controller.SelectedModel.AddEdge(vs.First(), vs.Last());
                        break;
                    case SelectionMode.Triangles:
                        controller.SelectedModel.AddTriangle(FindVsForTriangle());
                        break;
                    case SelectionMode.Faces:
                        break;
                }
                // Cleanup
                lineRenderer.enabled = false;
                Destroy(addPreview);
                addPreview = null;
                controller.SendModelToFilter();
            }
            if(OVRInput.GetDown(OVRInput.Button.One))
            {
                // Abort
                lineRenderer.enabled = false;
                Destroy(addPreview);
                addPreview = null;
            }
            return;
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
            // Add based on Selection
            var v = selectionC.GetAllSelectedVertices();
            if (v.Length == 0 || v.Length == 1) return;
            if (v.Length == 2) {
                model.AddEdge(v[0], v[1]);
            } else if (v.Length == 3) {
                model.AddTriangle(v);
            } else if (v.Length == 4) {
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
                    foreach(var vertex in v)
                        vertex.position = Math3d.ProjectPointOnPlane(averageNormal, averageCenter, vertex.position);
                    Debug.Log(t1.Normal + ", " + t2.Normal);
                    model.RemoveTriangle(t2);
                    t1.face.AddTriangle(t2);
                    model.CheckTriangleFace(t2);
                    selectionC.UpdateSelectionMesh();
                    controller.SendModelToFilter();
                }
                else
                {
                    if (t1 == null)
                        model.AddTriangle(new Vertex[] { v[0], v[1], v[2] });
                    if (t2 == null)
                        model.AddTriangle(new Vertex[] { v[2], v[3], v[0]});
                    controller.SendModelToFilter();
                }
            }
        }
    }

    public override string GetInfoText()
    {
        if (model.isLocked) return "Model is Locked";
        if (!SupportedModes.Contains(selectionC.selectionMode))
            return "Mode not supported";
        return "Add Vertex, Edge or Triangle";
    }
    public override string GetButtonText()
    {
        if (addPreview == null)
            return "Add Closest: (Trigger), \nAdd Using Selection: (B)";
        else
            return "Add: (Release), Cancel: (A)";
    }
}
