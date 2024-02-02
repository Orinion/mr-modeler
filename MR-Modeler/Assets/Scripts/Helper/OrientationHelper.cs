using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OrientationHelper
{
    public static Vector3 AlignToEdge(Model m,Edge e, Vector3 position)
    {
        var linePoint = e.Start.GlobalPosition(m);
        var lineVector = (e.End.GlobalPosition(m) - linePoint).normalized;
        return Math3d.ProjectPointOnLine(linePoint, lineVector, position);
    }

    public static Vector3 AlignToFace(Model m, Face f, Vector3 position)
    {
        return AlignToTriangle(m, f.triangles.First(), position);
    }

    public static Vector3 AlignToTriangle(Model m, Triangle t, Vector3 position)
    {
        var planeNormal = m.transform.TransformVector(t.Normal);
        return Math3d.ProjectPointOnPlane(planeNormal.normalized, t.v1.GlobalPosition(m), position);
    }


    public static Vector3 PlaceOnTriangle(Model m, Triangle t, Vector3 position)
    {
        Vector3 v1 = t.v1.GlobalPosition(m), v2 = t.v2.GlobalPosition(m), v3 = t.v3.GlobalPosition(m);
        Math3d.ClosestPointOnTriangleToPoint(v1, v2, v3, position, out Vector3 result);
        return result;
    }

    public static Vector3 AlignToVertex(Model m, Vertex v, Vector3 position)
    { 
        // if has edges, align to best fit
        var edgePositions = v.edges.Select(e => AlignToEdge(m, e, position));
        var linePoint = v.GlobalPosition(m);
        // Align to forward, right, up vector
        var axisPositions = new List<Vector3>() { m.transform.forward, m.transform.right, m.transform.up }
            .Select(v => Math3d.ProjectPointOnLine(linePoint, v, position));
        // Find best fit
        return edgePositions.Concat(axisPositions).OrderBy(p => Vector3.Distance(p, position)).First();
    }

    public static Vector3 PlaceOnEdge(Model m, Edge e, Vector3 position)
    {
        var linePoint = e.Start.GlobalPosition(m);
        var linePoint2 = e.End.GlobalPosition(m);
        return Math3d.ProjectPointOnLineSegment(linePoint, linePoint2, position);
    }

    public static Vector3 EdgeIntersection(Edge e, Edge e2)
    {
        if (!EdgesIntersect(e, e2)) return Vector3.zero;
        Vector3 lp1 = e.Start.position, lp2 = e2.Start.position;
        Vector3 lv1 = e.End.position - lp1, lv2 = e2.End.position - lp2;
        Math3d.LineLineIntersection(out Vector3 intersection, lp1, lv1.normalized, lp2, lv2.normalized);
        return intersection;
    }

    public static Vector3 EdgeIntersection(Edge e, Vector3 p1, Vector3 p2)
    {
        Vector3 lp1 = e.Start.position, lp2 = p1;
        Vector3 lv1 = e.End.position - lp1, lv2 = p2 - lp2;
        Math3d.LineLineIntersection(out Vector3 intersection, lp1, lv1.normalized, lp2, lv2.normalized);
        return intersection;
    }

    public static bool EdgesIntersect(Edge e, Edge e2)
    {
        return Math3d.AreLineSegmentsCrossing(e.Start.position, e.End.position, e2.Start.position, e2.End.position);
    }

}
