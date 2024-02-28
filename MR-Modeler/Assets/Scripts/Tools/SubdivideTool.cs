using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;

public class SubdivideTool : ToolInterface
{
    public override string ToolName => "Divide";
    public override SelectionMode[] SupportedModes => new[]{ SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces };
    private bool edgeSplit = true; // Split by adding Edge
    private bool boxSplit = false; // Split by adding a box
    private GameObject closestPreview;
    private GameObject edgeStartPreview;
    private Edge edgeSplitStart;

    private LineRenderer boxRenderer;
    private GameObject box1, box2;
    private Face boxSplitFace;

    public override bool BlockGrab() => closestPreview != null;
    public override TargetMode[] SupportedTargets => new[] { TargetMode.Single};

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        CleanUp();
    }

    private Vector3 FindCenterPos(Triangle t)
    {
        var p = model.transform.InverseTransformPoint(hand.triggerPos);
        // Find closest point on Edge to hand position
        var center = OrientationHelper.PlaceOnTriangle(t, p);
        // if position is on border, choose center
        if (t.Edges.Any(e => e.Distance(center) == 0f))
            return t.Center;
        return center;
    }

    private void SubdivideTriangle()
    {
        var t = selectionC.GetClosestTriangle(hand.triggerPos);
        if (t == null)
        {
            PopupMenu.SetMessege("No Triangle found.", PopupMenu.MessageType.Info); 
            return; 
        }
        var center = FindCenterPos(t);
        var vs = t.Vertecies;
        model.RemoveTriangle(t);

        var n = model.AddVertex(center);
        model.AddTriangle(vs[0], vs[1], n);
        model.AddTriangle(vs[1], vs[2], n);
        model.AddTriangle(vs[2], vs[0], n);

    }

    private Vector3 FindCenterPos(Edge e)
    {
        var lp = model.transform.InverseTransformPoint(hand.triggerPos);
        // Find closest point on Edge to hand position
        var center = OrientationHelper.PlaceOnEdge(e, lp);
        // if position is already end, choose center
        if (center == e.Start.position || center == e.End.position)
            return e.Center;
        return center;
    }

    private void SubdivideEdge()
    {
        var e = selectionC.GetClosestEdge(hand.triggerPos);
        if (e == null)
        {
            PopupMenu.SetMessege("No Edge selected");
            return;
        }
        Vector3 center = FindCenterPos(e);
        model.Split(e, center);
        AudioHelper.PlayPress();
    }

    private void EdgeSplitTriangle()
    {
        var edgeSplitEnd = selectionC.GetClosestEdge(hand.triggerPos);
        if (edgeSplitStart == edgeSplitEnd ||
            !edgeSplitStart.Connects(edgeSplitEnd)) { 
            PopupMenu.SetMessege("The second Edge has to be part of the same triangle."); 
            return; 
        }
        var vs = edgeSplitStart.vertices.Concat(edgeSplitEnd.vertices).Distinct();
        Assert.IsTrue(vs.Count() == 3, "Edges should share vertex");
        var t = model.FindTriangle(vs.ToArray());
        if (t == null)
        {
            PopupMenu.SetMessege("No Triangle found.", PopupMenu.MessageType.Error); 
            return; 
        }

        Vector3 p1 = model.transform.InverseTransformPoint(edgeStartPreview.transform.position);
        Vector3 p2 = model.transform.InverseTransformPoint(closestPreview.transform.position);
       
        model.Split(t, p1, p2);
    }

    private void EdgeSplitFace()
    {
        if (edgeSplitStart == null) { PopupMenu.SetMessege("No Edge found."); return; }
        var edgeSplitEnd = selectionC.GetClosestEdge(hand.triggerPos);
        if (edgeSplitStart == edgeSplitEnd) { PopupMenu.SetMessege("You have to select two Edges."); return; }
        var fs = model.faces.Where(f =>
        {
            var b = f.BorderEdges();
            return b.Contains(edgeSplitStart) && b.Contains(edgeSplitEnd);
        });
        if (!fs.Any()) { PopupMenu.SetMessege("Failed Split: the points are on different faces."); return; }
        var f = fs.First();

        Vector3 p1 = model.transform.InverseTransformPoint(edgeStartPreview.transform.position);
        Vector3 p2 = model.transform.InverseTransformPoint(closestPreview.transform.position);
        model.Split(f.triangles.ToArray(), p1, p2);
        modelC.DrawOnlyBorder = false;
        AudioHelper.PlayPress();
    }

    private void updateClosest(Vector3 position)
    {
        closestPreview.transform.position = model.transform.TransformPoint(position);
    }


    private void BoxSplitFace()
    {
        if (boxSplitFace == null || !boxSplitFace.triangles.Any()) { PopupMenu.SetMessege("Failed Split: no face found."); return; }
        /* p1--p2
         * |    |
         * p4--p3
         */
        var p1 = model.transform.InverseTransformPoint(edgeStartPreview.transform.position);
        var p3 = model.transform.InverseTransformPoint(closestPreview.transform.position);
        var diagonal_half = (p3 - p1) * 0.5f;
        float center_d = diagonal_half.magnitude;
        var center = diagonal_half + p1;
        var other_diagonal = Vector3.Cross(diagonal_half, boxSplitFace.Normal).normalized;
        var p2 = center + other_diagonal * center_d;
        var p4 = center - other_diagonal * center_d;

        if (selectionC.GetClosestFace(model.transform.TransformPoint(p2)) != boxSplitFace
            || selectionC.GetClosestFace(model.transform.TransformPoint(p3)) != boxSplitFace
            || selectionC.GetClosestFace(model.transform.TransformPoint(p4)) != boxSplitFace)
        { 
            PopupMenu.SetMessege("Box Split failed. The box has to be inside the Face.");
            return;
        }

        Vector3[,] lines = new Vector3[4, 2]
        {
            {p1, p2}, {p2, p3}, {p3, p4}, {p1, p4}
        };
        // add splits
        var ts = boxSplitFace.triangles.ToArray();
        for (int i = 0; i < 4; i++)
            ts = model.Split(ts, lines[i, 0], lines[i, 1]);
        foreach (var t in ts)
            if(Math3d.IsPointInRectangle(t.Center,p1,p3,p2,p4))
                model.RemoveTriangle(t);
    }

    private void updateBox()
    {
        if (boxSplitFace == null || !boxSplitFace.triangles.Any()) return;
        /* p1--p2
         * | c  |
         * p4--p3
         */
        var p1 = model.transform.InverseTransformPoint(edgeStartPreview.transform.position);
        var h = OrientationHelper.AlignToFaceGobal(model, boxSplitFace, hand.triggerPos);
        var p3 = model.transform.InverseTransformPoint(h);
        var diagonal_half = (p3 - p1) * 0.5f;
        float center_d = diagonal_half.magnitude;
        var center = diagonal_half + p1;
        var other_diagonal = Vector3.Cross(diagonal_half, boxSplitFace.Normal).normalized;
        var p2 = center + other_diagonal * center_d;
        var p4 = center - other_diagonal * center_d;

        boxRenderer.SetPositions(new Vector3[] {
            model.transform.TransformPoint(p1),
            model.transform.TransformPoint(p2),
            model.transform.TransformPoint(p3),
            model.transform.TransformPoint(p4)
        });
        closestPreview.transform.position = model.transform.TransformPoint(p3);
        box1.transform.position = model.transform.TransformPoint(p2);
        box2.transform.position = model.transform.TransformPoint(p4);
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        base.OnUpdate();   

        if (hand.TriggerDown && model.edges.Any())
        {
            SetupPreview();
            AudioHelper.PlayPoke();
        }

        if (closestPreview != null)
        {
            UpdatePreview();

            if (hand.TriggerUp)
                ApplyChange();
        }
        if(OVRInput.GetDown(OVRInput.Button.One))
        {
            if(closestPreview == null  && selectionC.selectionMode != SelectionMode.Edges)
            {
                if(selectionC.selectionMode == SelectionMode.Triangles)
                    edgeSplit = !edgeSplit;
                if (selectionC.selectionMode == SelectionMode.Faces)
                    boxSplit = !boxSplit;
            }
            if (closestPreview != null)
            {
                CleanUp();
                AudioHelper.PlayPoke();
            }
        }
    }

    private void SetupPreview()
    {
        
        // Show borders to visualize result
        modelC.DrawOnlyBorder = selectionC.selectionMode == SelectionMode.Faces;
        //Start preview
        if ((selectionC.selectionMode == SelectionMode.Triangles && edgeSplit ||
            selectionC.selectionMode == SelectionMode.Faces) && model.faces.Any())
        {
            edgeStartPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            if (selectionC.selectionMode == SelectionMode.Faces && boxSplit)
            {
                // find closest face + Align
                boxSplitFace = selectionC.GetClosestFace(hand.triggerPos);
                edgeStartPreview.transform.position = OrientationHelper.AlignToFaceGobal(model, boxSplitFace, hand.triggerPos);
                boxRenderer = PrefabHelper.prefabs.CreateLineRenderer(transform, true, 4);
                box1 = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
                box2 = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            }
            else
            {
                // set to closest Edge
                edgeSplitStart = selectionC.GetClosestEdge(hand.triggerPos);
                var p = FindCenterPos(edgeSplitStart);
                edgeStartPreview.transform.position = model.transform.TransformPoint(p);
            }
        }
        closestPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
    }

    private void ApplyChange()
    {
        UndoController.instance.SaveCopy();
        // Add to model
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Edges:
                SubdivideEdge();
                break;
            case SelectionMode.Triangles:
                if (edgeSplit)
                    EdgeSplitTriangle();
                else
                    SubdivideTriangle();
                break;
            case SelectionMode.Faces:
                if (boxSplit)
                    BoxSplitFace();
                else
                    EdgeSplitFace();                
                break;
        }
        CleanUp();

        modelC.UpdateMesh();
    }

    private void CleanUp()
    {
        if(closestPreview)
            Destroy(closestPreview);
        closestPreview = null;
        if (edgeStartPreview)
            Destroy(edgeStartPreview);
        if (boxRenderer)
            Destroy(boxRenderer);
        if(box1)
            Destroy(box1);
        if (box2)
            Destroy(box2);
        
        edgeSplitStart = null;
        boxSplitFace = null;
    }

    private void UpdatePreview()
    {
        // Update preview position
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Edges:
                updateClosest(FindCenterPos(selectionC.GetClosestEdge(hand.triggerPos)));
                break;
            case SelectionMode.Triangles:
                if (edgeSplit)
                    updateClosest(FindCenterPos(selectionC.GetClosestEdge(hand.triggerPos)));
                else
                    updateClosest(FindCenterPos(selectionC.GetClosestTriangle(hand.triggerPos)));
                break;
            case SelectionMode.Faces:
                if (boxSplit)
                    updateBox();
                else                
                    updateClosest(FindCenterPos(selectionC.GetClosestEdge(hand.triggerPos)));
                break;
        }
    }

    public override string GetInfoText()
    {
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Edges:
                return "Divide Edge by adding a Point";
            case SelectionMode.Triangles:
                return "Subdivide Triangle by adding a " + (edgeSplit ? "Edge" : "Point");
            case SelectionMode.Faces:
                return "Subdivide Face by adding a " + (boxSplit ? "Box" : "Edge");
        }
        return "Only Edges/Triangles/Faces supported";
    }

    public override string GetButtonText()
    {
        if(closestPreview != null)
            return "Select: (Trigger), Cancel: (A)";

        switch (selectionC.selectionMode)
        {
            case SelectionMode.Edges:
                return "Select: (Trigger)";
            case SelectionMode.Triangles:
                return "Select: (Trigger), " + (!edgeSplit ? "Edge" : "Point") + " split: (A)";
            case SelectionMode.Faces:
                return "Select: (Trigger), " + (!boxSplit ? "Box" : "Edge") + " split: (A)";
        }
        return "Only Edges/Triangles/Faces supported";
    }

    public override string GetDescription()
    {
        return "This tool can be used to split Edges Triangles or Faces. " +
            "Triangles are split with a Point or an Edge. " +
            "Faces are split with an Edge or a Box. ";
    }

}
