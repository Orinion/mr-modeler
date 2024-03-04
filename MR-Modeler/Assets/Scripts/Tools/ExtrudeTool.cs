using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

public class ExtrudeTool : SelectToolInterface
{
    protected struct TriangleGroup
    {
        public TriangleGroup(IEnumerable<Vertex> vertecies, Vector3 normal)
        {
            vs = vertecies.ToArray();
            start = vs.Select(v => v.position).ToArray();
            this.normal = normal;
        }
        public Vertex[] vs;
        public Vector3[] start;
        public Vector3 normal;
    }
    readonly float startOffset = 0.01f;
    public override string ToolName => "Extrude";

    bool hasSelected = false; // Has selected nodes for mode
    Vector3 grapPostion = Vector3.zero;
    public override bool BlockGrab() => isSelecting;
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Triangles, SelectionMode.Faces
    };
    List<TriangleGroup> groups = new();

    public override void OnUpdate()
    {
        if (!hasSelected)
            base.OnUpdate();
        else
        {
            UpdateTriangles();
            if (hand.TriggerUp)
            {
                hasSelected = false;
                AudioHelper.PlayPress();
                groups.Clear();
                selectionC.Clear();
            }
        }
    }

    private void UpdateTriangles()
    {
        float distance = Vector3.Distance(hand.triggerPos, grapPostion) / modelC.Zoom;
        foreach(var g in  groups)
        {
            for(int i = 0; i < g.vs.Length; i++)
            {
                g.vs[i].position = g.start[i] + g.normal * distance;
            }
        }
        modelC.UpdateMesh();
    }

    protected override void OnSelected()
    {
        if (selectionC.SelectionCount == 0) return;

        hasSelected = true;
        grapPostion = hand.gripPos;         
        ExtrudeGroup(selectionC.SelectedTriangles.Concat(
            selectionC.SelectedFaces.SelectMany(f => f.triangles)
            ).Distinct().ToArray());

        AudioHelper.PlayPress();
    }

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

    private void Extrude(Triangle[] ts)
    {
        // Create normal from average normal value
        var n = ts.Select(t=>t.Normal ).Aggregate((a,b)=>a+b) * startOffset / ts.Length;
        var center = ts.Select(t => t.Center).Aggregate((a, b) => a + b)  / ts.Length;
        Edge[] borderEdges = ts.SelectMany(t => t.Edges).GroupBy(e => e).
           Where(g => g.Count() == 1).Select(g => g.First()).ToArray();

        Dictionary<Vertex, Vertex> oldNewMap = new();
        Vertex[] oldVs = ts.SelectMany(t=>t.Vertecies).Distinct().ToArray();
        // Create an ordered list of border vs
        List<Vertex> orderdBorder = new() { borderEdges.First().Start };
        {
            Vertex[] oldBorder = borderEdges.SelectMany(e => e.vertices).Distinct().ToArray();
            List<Edge> edges = borderEdges.ToList();
            Vertex last = orderdBorder.First();
            while (orderdBorder.Count < oldBorder.Length)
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
        }
        // Replace old border Vs with new vs
        foreach (var v in orderdBorder)
            oldNewMap[v] = model.AddVertex(v.position + n);
        // move non border vs
        foreach (var v in oldVs)
            if (!orderdBorder.Contains(v))
                v.position += n;
        // connect non border vs with new border vs
        foreach (var t in ts)
        {
            if (t.Vertecies.Any(v => orderdBorder.Contains(v)))
            {
                Vertex v1 = orderdBorder.Contains(t.v1) ? oldNewMap[t.v1] : t.v1;
                Vertex v2 = orderdBorder.Contains(t.v2) ? oldNewMap[t.v2] : t.v2;
                Vertex v3 = orderdBorder.Contains(t.v3) ? oldNewMap[t.v3] : t.v3;

                model.RemoveTriangle(t);
                model.AddTriangle(v1, v2, v3);
            }
        }

        // check if we have to flip the triangles so they face outwards
        bool invert = !OrientationHelper.PointOnInside(orderdBorder[0], orderdBorder[1],
            oldNewMap[orderdBorder[0]], center);

        // Connect old border with new
        for (int i = 0; i < orderdBorder.Count; i++)
        {
            /*
             * v3--v4
             *  | \ | n
             * v1--v2
             */
            Vertex v1 = orderdBorder[i], v2 = orderdBorder[(i + 1) % orderdBorder.Count];
            Vertex v3 = oldNewMap[v1], v4 = oldNewMap[v2];

            model.AddTriangle(v1, v2, v3, invert);
            model.AddTriangle(v2, v4, v3, invert);
        }

        var g = new TriangleGroup(oldVs.Select(v => oldNewMap.ContainsKey(v) ? oldNewMap[v] : v).ToList(), n.normalized);

        groups.Add(g);
    }

    public void Extrude(Face f)
    {
        UndoController.instance.SaveCopy();

        var n = f.Normal * startOffset;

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
        if(hasSelected)
        {
            return "Press Trigger to confirm the Distance";
        }
        return "Extrude Closest " + selectionC.selectionMode.ToString();
    }

    public override string GetDescription()
    {
        return "This tool can be used extrude triangles or faces. This creates a copy that is connected to the original. First select with trigger, then press trigger again to confirm the distance.";
    }
}
