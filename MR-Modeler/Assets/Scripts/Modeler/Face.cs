using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;

/**
 * A Face is a group of Triangles that are connected by an Edge and have the same normal plane
 */
public class Face
{
    public List<Triangle> triangles = new();
    public Face(Vertex v1, Vertex v2, Vertex v3)
    {
        triangles.Add(new Triangle(this, v1,v2,v3));
    }
    public Face(Triangle t)
    {
        t.face = this;
        triangles.Add(t);
    }

    public Vertex[] Vertices() => triangles.SelectMany(t => t.Vertecies).Distinct().ToArray();
    public Edge[] Edges() => Vertices().SelectMany(t => t.edges).Distinct().ToArray();
    /**
     * Get Vertecies that are part of exactly one Triangle
     */
    public Vertex[] BorderVertices() => triangles.SelectMany(t => t.Vertecies).GroupBy(v => v).
        Where(g => g.Count() == 1).Select(g => g.First()).ToArray();
    /**
     * Get Edges that are part of exactly one Triangle
     */
    public Edge[] BorderEdges() => triangles.SelectMany(t => t.Edges).GroupBy(e => e).
       Where(g => g.Count() == 1).Select(g => g.First()).ToArray();


    public bool Connects(Vertex vertex) => triangles.Any(t => t.Connected(vertex));

    public Vector3 Center()
    {
        var vs = Vertices();
        Vector3 sum = Vector3.zero;
        foreach (var v in vs) { sum += v.position; }
        return sum / vs.Length;
    }

    public Vector3 Normal()
    {
        return triangles.First().Normal;
    }

    public void AddTriangle(Triangle t)
    {
        Assert.IsTrue(Compatible(t));
        triangles.Add(t);
        t.face = this;
    }

    public void Remove(Vertex v)
    {
        triangles.RemoveAll(t => t.Connected(v));
    }

    public bool Compatible(Triangle t)
    {
        // Always compatible with first triangle
        if(triangles.First().Equals(t))
            return true;
        // Check if it shares edge with triangle
        if (!triangles.Any(t2 => t.Connected(t2)))
            return false;
        // Check if Normal close enough
        if (Vector3.Angle(t.Normal, Normal()) > 1f)
            return false;
        return true;
    }
}
