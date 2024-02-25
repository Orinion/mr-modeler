using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Vertex
{
    // (local) position of the vertex
    public Vector3 position;
    public Vector3 GlobalPosition(Model m) => m.transform.TransformPoint(position);
    public int index = -1; // Vertex index
    // Edges connected to this Vertex
    public HashSet<Edge> edges = new();
    // Triangles this vertex is part of
    public List<Triangle> triangles = new List<Triangle>();

    public List<Vertex> GetNeighbors()
    {
        return edges.Select(e => e.Start != this ? e.Start : e.End).ToList();
    }

    public Vertex(Vector3 position, int index) { this.position = position; this.index = index; }
    public void setIndex(int index) { this.index = index;}
    public Edge GetEdge(Vertex n)
    {
        return edges.FirstOrDefault(e => e.Start == n || e.End == n);
    }

    public Face[] Faces()
    {
        return triangles.Select(t => t.face).ToArray();
    }

    public float Distance(Vertex v) => Distance(v.position);
    public float Distance(Vector3 position) => Vector3.Distance(this.position, position);
}
