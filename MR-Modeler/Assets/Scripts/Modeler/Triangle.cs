using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Triangle
{
    public Face face = null;
    public Vertex v1, v2, v3;
    public Vertex[] Vertecies => new Vertex[] { v1, v2, v3 };
    // Get neighboring faces by checking neighbor triangles
    public Face[] ConnectedFaces => Vertecies.SelectMany(v => 
        v.triangles.Where(t=>t.Connected(this) && t.face != face).Select(t=>t.face)
        ).Distinct().ToArray();
    public Edge[] Edges => new Edge[] {v1.GetEdge(v2), v2.GetEdge(v3), v3.GetEdge(v1) };

    public Triangle(Vertex v1, Vertex v2, Vertex v3)
    {
        this.v1 = v1;
        this.v2 = v2;
        this.v3 = v3;
        v1.triangles.Add(this);
        v2.triangles.Add(this);
        v3.triangles.Add(this);

        if (v1.GetEdge(v2) == null)
            new Edge(v1, v2);
        v1.GetEdge(v2).SetDirEdge(v1, v2, this);
        if (v2.GetEdge(v3) == null)
            new Edge(v2, v3);
        v2.GetEdge(v3).SetDirEdge(v2, v3, this);
        if (v3.GetEdge(v1) == null)
            new Edge(v3, v1);
        v3.GetEdge(v1).SetDirEdge(v3, v1, this);
    }

    public Triangle(Face face, Vertex v1, Vertex v2, Vertex v3)
    {
        this.face = face;
        this.v1 = v1;
        this.v2 = v2;
        this.v3 = v3;
        v1.triangles.Add(this);
        v2.triangles.Add(this);
        v3.triangles.Add(this);
        
        if(v1.GetEdge(v2) == null)
            new Edge(v1, v2);
        v1.GetEdge(v2).SetDirEdge(v1, v2, this);
        if (v2.GetEdge(v3) == null)
             new Edge(v2, v3);
        v2.GetEdge(v3).SetDirEdge(v2, v3, this);
        if (v3.GetEdge(v1) == null)
            new Edge(v3, v1);
        v3.GetEdge(v1).SetDirEdge(v3, v1, this);
    }
    public bool Connected(Vertex v) => v1 == v || v2 == v || v3 == v;
    public bool Connects(Vertex v1, Vertex v2, Vertex v3) => Connected(v1) && Connected(v2) && Connected(v3);
    public bool Connected(Triangle t) => (t.Connected(v1)?1:0) + (t.Connected(v2) ? 1 : 0) + (t.Connected(v3) ? 1 : 0) == 2;
    public bool Connected(Edge e) => Connected(e.Start) && Connected(e.End);

    public void Flip()
    {
        var temp = v2;
        v2 = v3;
        v3 = temp;
    }

    public Vector3 Center => (v1.position + v2.position + v3.position) / 3;
    public Vector3 Normal => Vector3.Cross(v2.position - v1.position, v3.position - v1.position).normalized;

    public int[] Indecies => new int[] { v1.index, v2.index, v3.index };
}
