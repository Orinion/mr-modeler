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
    public List<Edge> edges = new List<Edge>();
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
}
