using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Transform))]
public class Model : MonoBehaviour
{
    // if true, the model gets drawn
    public bool isVisible = true;
    // if true, the model can not be modified
    public bool isLocked = false;
    public Material color;
    public string ModelName = "Objekt 1";


    public List<Vertex> vertices;
    public List<Edge> edges;
    public List<Face> faces;


    public void AddVertex(Vector3 position)
    {
        Vertex v = new(position);
        vertices.Add(v);
    }

    public void RemoveVertex(Vertex v)
    {
        vertices.Remove(v);
        edges.RemoveAll(e => e.Connects(v));
        faces.RemoveAll(f => f.Connects(v));
    }

    private List<Vertex> FindCommonNeighbours(Vertex a, Vertex b)
    {
        return a.GetNeighbors().Intersect(b.GetNeighbors()).ToList();
    }

    private Edge FindEdge(Vertex a, Vertex b) { return edges.First(e => e.Connects(a) && e.Connects(b)); }

    public void AddEdge(Vertex u, Vertex v) {
        var e = new Edge(u, v);
        edges.Add(e);
        u.edges.Add(e);
        v.edges.Add(e);
        foreach(Vertex n in FindCommonNeighbours(u,v))
        {
            var f = new Face(u, v, n);
            f.edges.Add(e);
            f.edges.Add(FindEdge(u,n));
            f.edges.Add(FindEdge(v, n));
            faces.Add(f);
        }
    }
}
