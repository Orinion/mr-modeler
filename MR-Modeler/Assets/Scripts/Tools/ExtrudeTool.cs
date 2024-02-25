using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ExtrudeTool : ToolInterface
{
    readonly float factor = 0.01f;
    public override string ToolName => "Extrude";
    public override bool BlockGrab() => isSelecting;
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Triangles, SelectionMode.Faces
    };

    bool isSelecting = false;

    public void Extrude(Triangle t)
    {
        UndoController.instance.SaveCopy();
        var n = t.Normal * factor;
        // Duplicate Vs
        var v1 = model.AddVertex(t.v1.position + n);
        var v2 = model.AddVertex(t.v2.position + n);
        var v3 = model.AddVertex(t.v3.position + n);

        model.AddTriangle(v1, v2, v3);

        model.AddTriangle(t.v1, t.v2, v1);
        model.AddTriangle(t.v2, v2, v1);

        model.AddTriangle(t.v2, t.v3, v2);
        model.AddTriangle(t.v3, v3, v2);

        model.AddTriangle(t.v3, t.v1, v3);
        model.AddTriangle(t.v1, v1, v3);

        model.RemoveTriangle(t);

        modelC.UpdateMesh();
    }

    public void Extrude(Face f)
    {
        UndoController.instance.SaveCopy();

        var n = f.Normal * factor;

        Dictionary<Vertex, Vertex> oldNewMap = new();
        var oldVs = f.Vertices();
        var oldB = f.BorderVertices();
        List<Edge> edges = f.BorderEdges().ToList();
        // Create an ordered list of border vs
        List<Vertex> orderdBorder = new(){ oldB.First() };
        Vertex last = oldB.First();
        while (orderdBorder.Count < oldB.Length)
        {
            var temp = last;
            foreach(Edge e in edges)
                if (e.Connects(last) && !orderdBorder.Contains(e.Other(last)))
                {
                    last = e.Other(last);
                    orderdBorder.Add(last);
                    edges.Remove(e);
                    break;
                }
            if (temp == last) break; // avoid infinite loop
        }
        var oldTriangles = f.triangles.ToArray();

        // Replace old border Vs with new vs
        foreach ( var v in oldB)
            oldNewMap[v] = model.AddVertex(v.position + n);
        // move non border vs
        foreach (var v in oldVs)
            if (!oldB.Contains(v))
                v.position += n;
        // connect non border vs with new border vs
        foreach (var t in oldTriangles)
        {
            if(t.Vertecies.Any(v => oldB.Contains(v)))
            {
                Vertex v1 = oldB.Contains(t.v1) ? oldNewMap[t.v1] : t.v1;
                Vertex v2 = oldB.Contains(t.v2) ? oldNewMap[t.v2] : t.v2;
                Vertex v3 = oldB.Contains(t.v3) ? oldNewMap[t.v3] : t.v3;

                model.RemoveTriangle(t);
                model.AddTriangle(v1, v2, v3);
            }
        }

        // check if we have to flip the triangles so they face outwards
        bool invert = !OrientationHelper.PointOnInside(orderdBorder[0], orderdBorder[1], 
            oldNewMap[orderdBorder[0]], f.Center());

        // Connect old border with new
        for (int i=0; i< oldB.Length; i++)
        {
            /*
             * v3--v4
             *  | \ | n
             * v1--v2
             */
            Vertex v1 = orderdBorder[i], v2 = orderdBorder[(i+1) % oldB.Length];
            Vertex v3 = oldNewMap[v1], v4 = oldNewMap[v2];
                        
            model.AddTriangle(v1, v2, v3, invert);
            model.AddTriangle(v2, v4, v3, invert);
        }

        modelC.UpdateMesh();
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (!model.faces.Any())
            return;

        if (hand.TriggerDown)
        {
            //Start preview
            isSelecting = true;
        }
        modelC.DrawOnlyBorder = selectionC.selectionMode == SelectionMode.Faces;
        if (isSelecting)
        {
            // Update preview position
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Triangles:
                case SelectionMode.Faces:
                    selectionC.Clear();
                    selectionC.SelectClosest(hand.triggerPos);
                    break;
            }
        }
        if (hand.TriggerUp)
        {
            // Add to model
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Triangles:
                    Extrude(selectionC.GetClosestTriangle(hand.triggerPos));
                    break;
                case SelectionMode.Faces:
                    Extrude(selectionC.GetClosestFace(hand.triggerPos));
                    break;
            }
            AudioHelper.PlayPress();
            isSelecting = false;
            selectionC.Clear();
        }
    }

    public override string GetInfoText()
    {
        if (!SupportedModes.Contains(selectionC.selectionMode))
            return "Only Triangle/Face supported";
        return "Extrude Closest " + selectionC.selectionMode.ToString();
    }

    public override string GetButtonText()
    {
        return "Closest: (Trigger)";
    }

    public override string GetDescription()
    {
        return "This tool can be used extrude a triangle. This creates a copy that is connected to the original.";
    }
}
