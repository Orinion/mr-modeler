using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ExtrudeTool : SelectToolInterface
{
    readonly float factor = 0.02f;
    public override string ToolName => "Extrude";
    public override bool BlockGrab() => isSelecting;
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Triangles, SelectionMode.Faces
    };

    public void ExtrudeGroup(Triangle[] ts)
    {
        UndoController.instance.SaveCopy();

        // split trinagles into connected groups
        List<Triangle> triangles = new(ts);
        while(triangles.Any())
        {
            // start with first triangle
            List<Triangle> currentGroup = new() { triangles[0] };
            triangles.RemoveAt(0);
            int count;
            do
            {
                count = currentGroup.Count;
                // check if any triangle can be added
                foreach (Triangle t in triangles)
                {
                    if (currentGroup.Any(t2 => t.Connected(t2)))
                    {
                        currentGroup.Add(t);
                        triangles.Remove(t);
                        break;
                    }
                }
                // if we found a new T, try again
            } while (count < currentGroup.Count);
            // found a connected group, extrude
            Extrude(currentGroup.ToArray());
        }
        modelC.UpdateMesh();
    }

    public void Extrude(Triangle[] ts)
    {

        var n = ts.Select(t=>t.Normal ).Aggregate((a,b)=>a+b) * factor / ts.Length;
        var center = ts.Select(t => t.Center).Aggregate((a, b) => a + b)  / ts.Length;
        Edge[] borderEdges = ts.SelectMany(t => t.Edges).GroupBy(e => e).
           Where(g => g.Count() == 1).Select(g => g.First()).ToArray();

        Dictionary<Vertex, Vertex> oldNewMap = new();
        Vertex[] oldVs = ts.SelectMany(t=>t.Vertecies).Distinct().ToArray();
        Vertex[] oldB = borderEdges.SelectMany(e=>e.vertices).Distinct().ToArray();
        List<Edge> edges = borderEdges.ToList();
        // Create an ordered list of border vs
        List<Vertex> orderdBorder = new() { oldB.First() };
        Vertex last = oldB.First();
        while (orderdBorder.Count < oldB.Length)
        {
            var temp = last;
            foreach (Edge e in edges)
                if (e.Connects(last) && !orderdBorder.Contains(e.Other(last)))
                {
                    last = e.Other(last);
                    orderdBorder.Add(last);
                    edges.Remove(e);
                    break;
                }
            if (temp == last) {
                // avoid infinite loop
                Debug.LogWarning("No new Edges found");
                break;
            }; 
        }

        // Replace old border Vs with new vs
        foreach (var v in oldB)
            oldNewMap[v] = model.AddVertex(v.position + n);
        // move non border vs
        foreach (var v in oldVs)
            if (!oldB.Contains(v))
                v.position += n;
        // connect non border vs with new border vs
        foreach (var t in ts)
        {
            if (t.Vertecies.Any(v => oldB.Contains(v)))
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
            oldNewMap[orderdBorder[0]], center);

        // Connect old border with new
        for (int i = 0; i < oldB.Length; i++)
        {
            /*
             * v3--v4
             *  | \ | n
             * v1--v2
             */
            Vertex v1 = orderdBorder[i], v2 = orderdBorder[(i + 1) % oldB.Length];
            Vertex v3 = oldNewMap[v1], v4 = oldNewMap[v2];

            model.AddTriangle(v1, v2, v3, invert);
            model.AddTriangle(v2, v4, v3, invert);
        }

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
    
    public override string GetInfoText()
    {
        if (!SupportedModes.Contains(selectionC.selectionMode))
            return "Only Triangle/Face supported";
        return "Extrude Closest " + selectionC.selectionMode.ToString();
    }

    public override string GetDescription()
    {
        return "This tool can be used extrude triangles or faces. This creates a copy that is connected to the original.";
    }

    protected override void OnSelected()
    {
        ExtrudeGroup(selectionC.SelectedTriangles.ToArray());
        foreach (var f in selectionC.SelectedFaces)
            Extrude(f);
        AudioHelper.PlayPress();
        selectionC.Clear();
    }
}
