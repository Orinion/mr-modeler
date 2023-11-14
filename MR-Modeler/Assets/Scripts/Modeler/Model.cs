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
    public Color32 color;
    public string ModelName = "";

    // List of all vertecies
    public List<Vertex> vertices = new List<Vertex>();
    // List of "unconnected" Edges
    public List<Edge> singleEdges = new List<Edge>();
    // List of faces, that create the mesh
    public List<Face> faces = new List<Face>();
    public Triangle[] trinagles => faces.SelectMany(f => f.triangles).ToArray();
    public int TriangleCount => faces.Select(f => f.triangles.Count).Sum();

    void Awake()
    {
        ModelName = transform.name;
    }
    public void AddVertex(Vector3 position)
    {
        Vertex v = new(position, vertices.Count);
        vertices.Add(v);
    }

    public void RemoveVertex(Vertex v)
    {
        vertices.Remove(v);
        singleEdges.RemoveAll(e => e.Connects(v));
        faces.RemoveAll(f => f.Connects(v));

        for(int i = v.index; i < vertices.Count; i++)
        {
            vertices[i].index = i;
        }
    }

    public void CheckTriangleFace(Triangle t)
    {
        if (t.face.Compatible(t))
            return;
        // Remove from triangle
        t.face.triangles.Remove(t);
        // Remove from vertecies
        foreach (var v in t.Vertecies)
            v.triangles.Remove(t);
        // Readd to Model
         AddTriangle(t.Vertecies);        
    }

    /**
     * Add trinagle using vertecy indicies
     */
    public void AddTriangle(Vertex[] t)
    {
        Assert.IsTrue(t.Length == 3, "Triangle Length is " + t.Length);
        if (FindTriangle(t[0], t[1], t[2]) != null) return;
        var triangle = new Triangle(t[0], t[1], t[2]);

        // Check if triangle is part of existing face
        var f = faces.Where(f => f.Compatible(triangle)).ToArray();
        var fc = f.Length;
        if(fc == 0)
        {
            faces.Add(new Face(triangle));
        }
        else if (fc == 1)
        {
            f.First().AddTriangle(triangle);
        }
        else
        {
            // combine the mutiple Faces into a single one
            var first = f.First();
            first.AddTriangle(triangle);
            for (int index = 1; index < fc; index++)
            {
                var face = f[index];
                foreach (var tri in face.triangles)
                    first.AddTriangle(tri);
                faces.Remove(face);
            }
                
        }
    }

    private List<Vertex> FindCommonNeighbours(Vertex a, Vertex b)
    {
        return a.GetNeighbors().Intersect(b.GetNeighbors()).ToList();
    }

    private Edge FindEdge(Vertex a, Vertex b) { return singleEdges.First(e => e.Connects(a) && e.Connects(b)); }
    public Vertex FindVertex(Vector3 position) => vertices.Find(v => v.position == position);
    public Triangle FindTriangle(Vertex a, Vertex b, Vertex c) => faces.SelectMany(f => f.triangles).FirstOrDefault(t => t.Connected(a) && t.Connected(b) && t.Connected(c));

    public void AddEdge(Vertex u, Vertex v) {
        var e = new Edge(u, v);
        singleEdges.Add(e);
        u.edges.Add(e);
        v.edges.Add(e);
        /*foreach(Vertex n in FindCommonNeighbours(u,v))
        {
            var f = new Face(u, v, n);
            f.edges.Add(e);
            f.edges.Add(FindEdge(u,n));
            f.edges.Add(FindEdge(v, n));
            faces.Add(f);
        }*/
    }



    public bool drawFaceNomals = false;

    private void OnDrawGizmosSelected()
    {
        if (drawFaceNomals)
            foreach (var f in faces)
            {               
                var c = transform.TransformPoint(f.Center());
                Gizmos.DrawLine(c, c + f.Normal()*0.1f);
            }
    }

}
