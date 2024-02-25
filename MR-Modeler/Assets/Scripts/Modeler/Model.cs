using OVR.OpenVR;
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
    public bool CanBeModified => isVisible && !isLocked;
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
    public Edge[] edges => faces.SelectMany(f => f.Edges()).Distinct().Concat(singleEdges).ToArray();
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
    public Vertex AddVertexGlobal(Vector3 position)
    {
        return AddVertex(transform.InverseTransformPoint(position));
    }

    public Vertex AddVertex(Vector3 position)
    {
        if (FindVertex(position) != null)
            return FindVertex(position);
        Vertex v = new(position, vertices.Count);
        vertices.Add(v);
        return v;
    }

    public void Recenter()
    {
        if (vertices.Count == 0) return;
        float x = float.MaxValue, y = float.MaxValue, z = float.MaxValue;
        foreach(var v in vertices)
        {
            x = Mathf.Min(x, v.position.x);
            y = Mathf.Min(y, v.position.y);
            z = Mathf.Min(z, v.position.z);
        }
        Vector3 min = new Vector3(x, y, z);
        if (min == Vector3.zero) return;
        transform.position = transform.TransformPoint(min);
        foreach (var v in vertices)
            v.position -= min;
        ModelController.Instance.UpdateMesh();
    }

    public void RemoveVertex(Vertex v)
    {
        // remove from vertecies
        vertices.Remove(v);
        // update index of following vertecies
        for (int i = v.index; i < vertices.Count; i++)
            vertices[i].index = i;
        // remove sinle edges
        foreach (Edge e in singleEdges.ToArray())
            if(e.Connects(v))
                RemoveEdge(e);
        // remove triangles
        v.triangles.ToList().ForEach(t =>
        {
            RemoveTriangle(t);
        }) ;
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
                var es = et.Edges;
                RemoveTriangle(et);
                foreach(Edge te in es) { 
                    if (te==e || te == null) continue;
                    // If edge no longer part of triangle, add to singles
                    if (te.NoTriangles)
                    {
                        singleEdges.Add(te);
                        // restore link in vs
                        foreach (var v in te.vertices)
                            v.edges.Add(te);                        
                    }
                }
            }
        }
        foreach (var v in e.vertices)
            v?.edges.Remove(e);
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
        if(t.face.triangles.Count <= 1)
            faces.Remove(t.face);
        // Remove triangle from old face
        t.face.triangles.Remove(t);
        // Remove from vertecies
        foreach (var v in t.Vertecies)
            v.triangles.Remove(t);
        // Readd to Model
         AddTriangle(t.Vertecies); 
        // check other ts of face
        foreach (var t2 in t.face.triangles.ToArray())
            CheckTriangleFace(t2);
    }

    public Triangle AddTriangle(Vertex v1, Vertex v2, Vertex v3, bool flip = false)
    {
        if(!flip)
            return AddTriangle(new Vertex[] {v1, v2, v3});
        else
            return AddTriangle(new Vertex[] {v1, v3, v2});
    }

    public Triangle AddTriangle(Vertex v1, Vertex v2, Vertex v3, Vector3 positionOnOutside)
    {
        bool flip = OrientationHelper.PointOnInside(v1, v2, v3, positionOnOutside);
        return AddTriangle(v1, v2, v3, flip);
    }

    public Triangle AddTriangle(Vertex[] vs, Vector3 positionOnOutside)
    {
        bool flip = OrientationHelper.PointOnInside(vs, positionOnOutside);
        return AddTriangle(vs[0], vs[1], vs[2], flip);
    }

    /**
    * Add trinagle using vertecy indicies
    */
    public Triangle AddTriangle(Vertex[] t)
    {
        Assert.IsTrue(t.Length == 3, "Triangle Length is " + t.Length);
        if (FindTriangle(t) != null) 
            RemoveTriangle(FindTriangle(t));

        var triangle = new Triangle(t[0], t[1], t[2]);

        foreach (var v in t)
            if(!vertices.Contains(v))
                vertices.Add(v);
        // Check if triangle is part of single edge
        var cEdges = singleEdges.FindAll(e => triangle.Connected(e)).ToArray();
        foreach (var c in cEdges)
            singleEdges.Remove(c);
        // Check if triangle is part of existing face, by checking triangles of Vs        
        var f = triangle.ConnectedFaces.Where(f => f !=null && f.Compatible(triangle)).ToArray();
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
        return triangle;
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
        {
            e.Remove(t);
            if(e.NoTriangles) 
                foreach (var v in e.vertices)
                    v.edges.Remove(e);
        }
    }

    public void RemoveFace(Face f)
    {
        var innterVs = f.Vertices().Except(f.BorderVertices());
        foreach (var t in f.triangles.ToArray())
            RemoveTriangle(t);
        // Remove inner Vs that are now single
        foreach(var v in innterVs)
            if(v.triangles.Count == 0)
                RemoveVertex(v);

    }

    public Edge FindEdge(Vertex a, Vertex b) { 
        return edges.FirstOrDefault(e => e != null && e.Connects(a) && e.Connects(b));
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
        if (FindEdge(u, v) != null) return;
        singleEdges.Add(new Edge(u, v));
    }

    public Vertex Split(Edge e, Vector3 position)
    {
        var n = AddVertex(position);
        AddEdge(e.Start, n);
        AddEdge(e.End, n);
        Triangle t1 = e.GetRight(e.Start), t2 = e.GetRight(e.End);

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
        foreach (var v in e.vertices)
            v?.edges.Remove(e);

        if(singleEdges.Contains(e))
            singleEdges.Remove(e);
        return n;
    }

    public void Split(Face f, Vector3 p1, Vector3 p2)
    {
        float d12 = Vector3.Distance(p1, p2);
        // find triangles intersected by line
        var intersected_ts = f.triangles.Where(t => t.Edges.Count(e => e.IntersectedBy(p1, p2)) == 2).ToArray();
        // find affected Edges
        var intersected_es = intersected_ts.SelectMany(t => t.Edges).Distinct()
            .Where(e => e.IntersectedBy(p1, p2))
            .OrderBy(e=> { 
                var i = e.Intersection(p1, p2);
                var d1 = Vector3.Distance(i, p1);
                var d2 = Vector3.Distance(i, p2);
                // when closer to p1 and further away to p2 than p1, go negative
                if (d1 < d2 && d2 > d12)
                    return -d1;
                return d1;
                }).ToArray();
        var point_outside = f.Normal + f.Center();
        Debug.Log("[Split]");
        foreach (var t in intersected_ts)
        {
            f.triangles.Remove(t);
            foreach (var v in t.Vertecies)
                v.triangles.Remove(t);
            foreach (Edge e in t.Edges)
            {
                e.Remove(t);                
                if(e.NoTriangles)
                {
                    foreach (var v in e.vertices)
                        v.edges.Remove(e);
                }

            }
        }
        // List of vs created by splitting Edges
        List<Vertex> new_vs = new();
        // Split Edges
        foreach(var e in intersected_es)
        {
            if(!edges.Contains(e) && e != null)
                singleEdges.Add(e); 
            new_vs.Add(Split(e, e.Intersection(p1, p2)));
        }
        void AddTriangleFace(Vertex v1,  Vertex v2, Vertex v3, Vector3 po)
        {
            bool flip = OrientationHelper.PointOnInside(v1, v2, v3, po);
            var t = !flip ? new Triangle(f, v1, v2, v3) : new Triangle(f, v1, v3, v2);
            f.triangles.Add(t);
            foreach (Edge e in t.Edges)
                if (singleEdges.Contains(e))
                    singleEdges.Remove(e);
        }
        // Readd triangles
        for (int i = 0; i < new_vs.Count - 1; i++)
        {
            /**
             *              p1
             * inter       /
             * sected     /<-new v2 
             *     -> x--/-x<- oldv1
             *         \/  |
             *  newv2->/\  | <-not split
             *       p2  \ |
             *            \|
             *             x <- old v2
             */
            Edge e1 = intersected_es[i];
            Edge e2 = intersected_es[i+1];
            Vertex new_v1 = new_vs[i];
            Vertex new_v2 = new_vs[i+1];
            Vertex intersected = e1.vertices.Intersect(e2.vertices).FirstOrDefault();
            if (intersected != null) { 
                //vertecies null
            };
            Vertex old_v1 = e1.vertices.Where(v => intersected != v).First();
            Vertex old_v2 = e2.vertices.Where(v => intersected != v).First();
            AddTriangleFace(intersected, new_v1, new_v2, point_outside);
            AddTriangleFace(old_v1, new_v1, new_v2, point_outside);
            AddTriangleFace(old_v1, new_v2, old_v2, point_outside);
        }
    }
    public void Split(Triangle t, Vector3 p1, Vector3 p2)
    {
        /**
         *       p1
         * c1 x--/--c2
         *     \/\  |
         *     /\ \ | -not split
         *   p2  \ \|
         *         c3
         */
        List<Edge> split = new(), notSplit = new();
        foreach (Edge e in t.Edges)
        {
           if(e.IntersectedBy(p1, p2))
                split.Add(e);
            else
                notSplit.Add(e);
        }
        if (split.Count == 0) return;
        Assert.IsTrue(split.Count == 2, "[Split]Split count not 2, instead: " + split.Count);
        Assert.IsTrue(notSplit.Count == 1, "[Split]Not Split count not 1, instead: " + split.Count);

        Vertex[] notSplitvs = notSplit[0].vertices;
        // Vertex cut of from others
        Vertex c1 = split[0].vertices.Intersect(split[1].vertices).First();

        var point_outside = t.Center + t.Normal;
        RemoveTriangle(t);

        List<Vertex> new_vertices = new();
        foreach (Edge e in split)
        {
            new_vertices.Add(Split(e, e.Intersection(p1,p2)));
        }
        AddEdge(new_vertices[0], new_vertices[1]);
        // connect new vs to corner v
        AddTriangle(new_vertices.Append(c1).ToArray(), point_outside);
        // Connect one new v to old vs (c2 c3) 
        AddTriangle(notSplitvs.Append(new_vertices[0]).ToArray(), point_outside);
        // find old v neighbor of other new v
        var v1_n = notSplitvs.Intersect(new_vertices[1].GetNeighbors()).First();
        // connect old v with new vs
        AddTriangle(new_vertices.Append(v1_n).ToArray(), point_outside);
    }
}
