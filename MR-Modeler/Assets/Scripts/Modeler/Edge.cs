using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class AlreadySetException : Exception
{
    public AlreadySetException(string message) : base(message)
    {
    }
}

public class Edge
{
    public Vertex Start;
    public Vertex End;

    private Triangle leftT = null;// has directional-edge End->Start
    private Triangle rightT = null;// has directional-edge Start->End

    public Edge(Vertex start, Vertex end)
    {
        Debug.Assert(start != null);
        Debug.Assert(end != null);

        this.Start = start;
        this.End = end;

        Start.edges.Add(this);
        End.edges.Add(this);
    }

    public Triangle GetRight(Vertex start)
    {
        if (start == Start)
            return rightT; 
        else 
            return leftT;
    }

    public void SetDirEdge(Vertex Start, Vertex End, Triangle t)
    {
        Remove(t);
        if (this.Start == Start && this.End == End)
        {
            if(rightT != null) new AlreadySetException("rightT already set ");
            rightT = t;
        }
        else if (this.Start == End && this.End == Start)
        {
            if (leftT != null) new AlreadySetException("leftT already set ");
            leftT = t;
        }
        else
            Debug.LogWarning("Vertex not found " + this.Start.index + this.End.index + Start.index + End.index);
    }

    public void Remove(Triangle t)
    {
        if (leftT == t) leftT = null;
        if (rightT == t) rightT = null;
    }
    public Vertex Other(Vertex v) => v == End ? Start : End;
    public bool Connects(Vertex vertex) => Start == vertex || End == vertex;
    public bool NoTriangles => leftT == null && rightT == null;
    public bool OnlyTriangle(Triangle t) => (leftT == t || rightT == t) && (leftT == null || rightT == null);
    public bool Connects(Edge e) => Connects(e.Start) || Connects(e.End);
    public Vector3 Center => (Start.position + End.position) / 2;
    public Vector3 Direction => End.position - Start.position;
    public int[] Indecies => new int[] { Start.index, End.index };
    public Vertex[] vertices => new Vertex[] {Start, End};
    public Triangle[] triangles => new Triangle[] { leftT, rightT };

    public float Distance(Vector3 position) => (OrientationHelper.PlaceOnEdge(this, position) - position).magnitude;
    public Vector3 Intersection(Vector3 p1, Vector3 p2)
    {
        return OrientationHelper.EdgeIntersection(this, p1, p2);
    }
    public bool IntersectedBy(Vector3 p1,  Vector3 p2)
    {
        if (Math3d.LineLineIntersection(out Vector3 i, Start.position, Direction.normalized, p1, (p2 - p1).normalized))
            return Distance(i) <= 0.0001f;
        return false;
    }
   
}
