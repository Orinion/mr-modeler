using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;

public class SubdivideTool : ToolInterface
{
    public override string ToolName => "Divide";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces};
    private bool edgeSplit = false; // Split by adding Edge
    private GameObject closestPreview;
    private GameObject edgeStartPreview;
    private Edge edgeSplitStart;

    // Called when the Tool is selected
    public override void OnSelect()
    {

    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if(closestPreview)
        {
            Destroy(closestPreview);
            closestPreview = null;
        }
        if (edgeStartPreview)
        {
            Destroy(edgeStartPreview);
            edgeStartPreview = null;
            edgeSplitStart = null;
        }
    }
    private Vector3 FindCenterPos(Triangle t)
    {
        // Find closest point on Edge to hand position
        var center = OrientationHelper.PlaceOnTriangle(model, t, hand.triggerPos);
        if (center == Vector3.zero) return t.Center;
        center = model.transform.InverseTransformPoint(center);
        // if position is already end, choose center
        if (center == t.v1.position || center == t.v2.position || center == t.v3.position)
            return t.Center;
        return center;
    }

    public void Subdivide(Triangle t)
    {
        if (t == null) return;
        var center = FindCenterPos(t);
        var n = model.AddVertex(center);

        model.AddTriangle(new Vertex[] { t.v1, t.v2, n });
        model.AddTriangle(new Vertex[] { t.v2, t.v3, n });
        model.AddTriangle(new Vertex[] { t.v3, t.v1, n });

        model.RemoveTriangle(t);
    }

    private Vector3 FindCenterPos(Edge e)
    {
        // Find closest point on Edge to hand position
        var center = OrientationHelper.PlaceOnEdge(model, e, hand.triggerPos);
        if (center == Vector3.zero) return e.Center;
        center = model.transform.InverseTransformPoint(center);
        // if position is already end, choose center
        if (center == e.Start.position || center == e.End.position)
            return e.Center;
        return center;
    }

    public void Subdivide(Edge e)
    {
        if (e == null) return;
        Vector3 center = FindCenterPos(e);
        model.Split(e, center);        
    }

    private void EdgeSplit()
    {
        Vector3 p1 = model.transform.InverseTransformPoint(edgeStartPreview.transform.position);
        var edgeSplitEnd = selectionC.GetClosestEdge(hand.triggerPos);
        if (edgeSplitStart == edgeSplitEnd) return;
        if (!edgeSplitStart.Connects(edgeSplitEnd)) return;
        var vs = edgeSplitStart.vertices.Concat(edgeSplitEnd.vertices).Distinct();
        Assert.IsTrue(vs.Count() == 3, "Edges should share vertecy");
        var t = model.FindTriangle(vs.ToArray());
        if (t == null) return;
        var p2 = model.transform.InverseTransformPoint(FindCenterPos(edgeSplitEnd));
        model.Split(t, p1, p2);
    }
    private void updatePreview(Vector3 position)
    {
        closestPreview.transform.position = model.transform.TransformPoint(position);
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if(model == null) return;
        
        if (hand.TriggerDown)
        {
            //Start preview
            closestPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            if (edgeSplit)
            {
                edgeSplitStart = selectionC.GetClosestEdge(hand.triggerPos);
                if(edgeSplitStart != null) { 
                    edgeStartPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
                    edgeStartPreview.transform.position = model.transform.TransformPoint(
                        FindCenterPos(edgeSplitStart));
                }
            }
        }
        if(closestPreview != null)
        {
            // Update preview position
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Edges:
                    updatePreview(FindCenterPos(selectionC.GetClosestEdge(hand.triggerPos)));
                    break;
                case SelectionMode.Triangles:
                    if(edgeSplit)
                    {
                        updatePreview(FindCenterPos(selectionC.GetClosestEdge(hand.triggerPos)));
                    }
                    else
                        updatePreview(FindCenterPos(selectionC.GetClosestTriangle(hand.triggerPos)));
                    break;
                case SelectionMode.Faces:
                    if (edgeSplit)
                    {
                        updatePreview(FindCenterPos(selectionC.GetClosestEdge(hand.triggerPos)));
                    }
                    break;
            }
        }
        else
            if(OVRInput.GetDown(OVRInput.Button.One))
                edgeSplit = !edgeSplit;
        if (hand.TriggerUp)
        {

            UndoController.instance.SaveCopy();
            // Add to model
            switch (selectionC.selectionMode)
            {
                case SelectionMode.Edges:
                    Subdivide(selectionC.GetClosestEdge(hand.triggerPos));
                    break;
                case SelectionMode.Triangles:
                    if (edgeSplit)
                        EdgeSplit();
                    else
                        Subdivide(selectionC.GetClosestTriangle(hand.triggerPos));
                    break;
                case SelectionMode.Faces:
                    {
                        Vector3 p1 = model.transform.InverseTransformPoint(edgeStartPreview.transform.position);
                        var edgeSplitEnd = selectionC.GetClosestEdge(hand.triggerPos);
                        if (edgeSplitStart == edgeSplitEnd) return;
                        var fs = model.faces.Where(f =>
                        {
                            var b = f.BorderEdges();
                            return b.Contains(edgeSplitStart) && b.Contains(edgeSplitEnd);
                        });
                        if (!fs.Any()) return;
                        var f = fs.First();

                        var p2 = model.transform.InverseTransformPoint(FindCenterPos(edgeSplitEnd));
                        foreach(var t in f.triangles)
                            model.Split(t,p1,p2);
                    }
                    break;
            }
            // Cleanup
            Destroy(closestPreview);
            closestPreview = null;
            if (edgeSplit)
                Destroy(edgeStartPreview);
            edgeStartPreview = null;
            edgeSplitStart = null;
            modelC.SendModelToFilter();
        }
    }

    public override string GetInfoText()
    {
        if(!edgeSplit && selectionC.selectionMode != SelectionMode.Triangles && selectionC.selectionMode != SelectionMode.Edges)
            return "Only Edges/Triangles supported in add vertex selection mode";
        if (edgeSplit && selectionC.selectionMode != SelectionMode.Triangles && selectionC.selectionMode != SelectionMode.Faces)
            return "Only Triangles/Faces supported in add edge selection mode";

        if (edgeSplit)
            return "Subdivide by adding an Edge";
        return "Subdivide by adding a Vertex";
    }

    public override string GetButtonText()
    {
        if(edgeSplit)
            return "Closest: (Trigger), add Edge split: (A)";
        return "Closest: (Trigger), add Vertex split: (A)";
    }

    public override string GetDescription()
    {
        return "This tool can be used to split edges or triangles. " +
            "Triangles can be split by adding a vertex or by adding an edge";
    }
}
