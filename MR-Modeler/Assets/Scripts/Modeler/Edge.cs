using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Edge
{
    public Vertex Start;
    public Vertex End;

    public Face leftFace;
    public Face rightFace;

    public Edge(Vertex start, Vertex end)
    {
        this.Start = start;
        this.End = end;
    }

    public bool Connects(Vertex vertex) { return Start == vertex || End == vertex; }
    public Vector3 Center() { return (Start.position + End.position) / 2; }
}
