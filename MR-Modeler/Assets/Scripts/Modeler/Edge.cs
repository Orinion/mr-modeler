using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Edge
{
    public Vertex Start;
    public Vertex End;

    public Triangle leftT;
    public Triangle rightT;

    public Edge(Vertex start, Vertex end)
    {
        this.Start = start;
        this.End = end;

        Start.edges.Add(this);
        End.edges.Add(this);
    }

    public bool Connects(Vertex vertex) => Start == vertex || End == vertex;
    public Vector3 Center => (Start.position + End.position) / 2;
    public Vector3 Direction => End.position - Start.position;
    public int[] Indecies => new int[] { Start.index, End.index };
}
