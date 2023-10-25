using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Face
{
    public List<Vertex> vertices = new();
    public List<Edge> edges = new();

    public Face(Vertex a, Vertex b, Vertex c)
    {
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
    }

    public bool Connects(Vertex vertex) { return vertices.Contains(vertex); }
    public Vector3 Center() { return (vertices[0].position + vertices[1].position + vertices[2].position)/ 3; }
}
