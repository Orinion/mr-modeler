using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Transform))]
public class Model : MonoBehaviour
{
    // if true, the model gets drawn
    public bool isVisible = true;
    // if true, the model can not be modified
    public bool isLocked = false;
    public bool isSelected => ModelController.Instance.SelectedModel == this;
    public Color32 color;
    public string ModelName = "";

    // List of all vertecies
    public List<Vertex> vertices = new();
    // List of "unconnected" Edges
    public List<Edge> singleEdges = new();
    // List of faces, that create the mesh
    public List<Face> faces = new();

    public Triangle[] triangles => faces.SelectMany(f => f.triangles).ToArray();
    public Edge[] edges => triangles.SelectMany(t => t.Edges).Distinct().Concat(singleEdges).ToArray();
    public Edge[] BorderEdges => faces.SelectMany(f => f.BorderEdges()).Distinct().Concat(singleEdges).ToArray();
    public int TriangleCount => faces.Select(f => f.triangles.Count).Sum();
    public MeshFilter meshFilter;
    public MeshRenderer meshRenderer;

    private void Awake()
    {
        ModelName = transform.name;
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public Vertex AddVertex(Vector3 position)
    {
        if (FindVertex(position) != null)
            return FindVertex(position);
        Vertex v = new(position, vertices.Count);
        vertices.Add(v);
        return v;
    }

    public void RemoveVertex(Vertex v)
    {
        // remove from vertecies
        vertices.Remove(v);
        // remove invalid edges
        singleEdges.RemoveAll(e => e.Connects(v));
        // remove from faces
        v.triangles.Select(t => t.face).Distinct().ToList().ForEach(f =>
        {
            f.Remove(v);
            // Remove invalid faces
            if(f.triangles.Count == 0)
                faces.Remove(f);
        }) ;
        // update index of following vertecies
        for(int i = v.index; i < vertices.Count; i++)
            vertices[i].index = i;
        
    }
    public void RemoveEdge(Edge e)
    {
        if(singleEdges.Contains(e))
            singleEdges.Remove(e);
        else
        {
            foreach(var et in e.triangles)
            {
                if(et == null) continue;
                RemoveTriangle(et);
                foreach(Edge te in et.Edges) { 
                    if (te==e) continue;
                    // If edge no longer part of triangle, add to singles
                    if(te.OnlyTriangle(et))
                        singleEdges.Add(te);
                }
            }
        }
    }

    /**
        * Check whether the triangle is still aligned with its Face
        * if not readd the triangle to create a new face
        */
    public void CheckTriangleFace(Triangle t)
    {
        if (t.face.Compatible(t))
            return;
        // Remove old face if only triangle
        if(t.face.triangles.Count == 1)
            faces.Remove(t.face);
        // Remove triangle from old face
        t.face.triangles.Remove(t);
        // Remove from vertecies
        foreach (var v in t.Vertecies)
            v.triangles.Remove(t);
        // Readd to Model
         AddTriangle(t.Vertecies);        
    }

    public void AddTriangle(Vertex v1, Vertex v2, Vertex v3)
    {
        AddTriangle(new Vertex[] {v1, v2, v3});
    }

    /**
    * Add trinagle using vertecy indicies
    */
    public void AddTriangle(Vertex[] t)
    {
        Assert.IsTrue(t.Length == 3, "Triangle Length is " + t.Length);
        if (FindTriangle(t) != null) return;
        var triangle = new Triangle(t[0], t[1], t[2]);

        foreach (var v in t)
            if(!vertices.Contains(v))
                vertices.Add(v);
        // Check if triangle is part of single edge
        var cEdges = singleEdges.FindAll(e => triangle.Connected(e)).ToArray();
        foreach (var c in cEdges)
            singleEdges.Remove(c);
        // Check if triangle is part of existing face, by checking triangles of Vs        
        var f = triangle.ConnectedFaces.Where(f => f!=null && f.Compatible(triangle)).ToArray();
        var fc = f.Length;
        if(fc == 0)
        {
            // No, create new Face
            faces.Add(new Face(triangle));
        }
        else
        {
            // yes multiple, combine faces into a single one
            var first = f.First();
            first.AddTriangle(triangle);

            for (int index = 1; index < fc; index++)
            {
                var face = f[index];
                foreach (var tri in face.triangles.ToArray())
                    if (first.Compatible(tri)) {
                        first.AddTriangle(tri);
                        face.triangles.Remove(tri);
                    }
                if(face.triangles.Count == 0)
                    faces.Remove(face);
            }                
        }
    }

    public void RemoveTriangle(Triangle t)
    {
        if(t==null) return;
        if (t.face.triangles.Count > 1)
            t.face.triangles.Remove(t);
        else
            faces.Remove(t.face);
        foreach (var v in t.Vertecies)
            v.triangles.Remove(t);
        foreach (Edge e in t.Edges)
            e.Remove(t);
    }

    public void RemoveFace(Face f)
    {
        foreach (var t in f.triangles)
            RemoveTriangle(t);
        // TODO: Also delete single edges / Vertecies?
    }

    private List<Vertex> FindCommonNeighbours(Vertex a, Vertex b)
    {
        return a.GetNeighbors().Intersect(b.GetNeighbors()).ToList();
    }

    public Edge FindEdge(Vertex a, Vertex b) { 
        return edges.FirstOrDefault(e => e.Connects(a) && e.Connects(b));
    }

    public Vertex FindVertex(Vector3 position) => vertices.Find(v => v.position == position);
    public Triangle FindTriangle(Vertex[] vs)
    {
        Assert.IsTrue(vs.Length == 3, "Triangle should have 3 vs");
        return FindTriangle(vs[0], vs[1], vs[2]);
    }
    public Triangle FindTriangle(Vertex a, Vertex b, Vertex c)
    {
        return triangles.FirstOrDefault(t =>  t.Connects(a, b, c));
    }

    public void AddEdge(Vertex u, Vertex v) {
        var e = new Edge(u, v);
        singleEdges.Add(e);
        /*foreach(Vertex n in FindCommonNeighbours(u,v))
        {
            // Crete new Face?
            var f = new Face(u, v, n);
            f.edges.Add(e);
            f.edges.Add(FindEdge(u,n));
            f.edges.Add(FindEdge(v, n));
            faces.Add(f);
        }*/
    }

    public void Split(Edge e, Vector3 position)
    {
        var n = AddVertex(position);
        Triangle t1 = e.GetRight(e.Start), t2 = e.GetRight(e.Start);

        if (t1 != null)
        {
            var r = t1.Vertecies.First(v => v != e.Start && v != e.End);
            RemoveTriangle(t1);
            AddTriangle(e.Start, n, r);
            AddTriangle(n, e.End, r);
        }
        if (t2 != null)
        {
            var l = t2.Vertecies.First(v => v != e.Start && v != e.End);
            RemoveTriangle(t2);
            AddTriangle(e.Start, l, n);
            AddTriangle(n, l, e.End);
        }
    }

    public void Split(Triangle t, Vector3 p1, Vector3 p2)
    { 
        List<Edge> split = new(), notSplit = new();
        foreach (Edge e in t.Edges)
        {
            if(Math3d.AreLineSegmentsCrossing(e.Start.position,e.End.position, p1, p2))
                split.Add(e);
            else
                notSplit.Add(e);
        }
        if (split.Count == 0) return;
        Assert.IsTrue(split.Count == 2, "Split count not 2, instead: " + split.Count);
        Assert.IsTrue(notSplit.Count == 1, "Not Split count not 1, instead: " + split.Count);

        foreach (Edge e in split)
        {
            var p = OrientationHelper.EdgeIntersection(e, p1, p2);
            Split(e, p);
        }
    }
}
