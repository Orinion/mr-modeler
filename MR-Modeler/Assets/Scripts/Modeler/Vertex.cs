using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Vertex
{
   public Vector3 position;
   public List<Edge> edges = new List<Edge>();
   public List<Face> faces = new List<Face>();

    public List<Vertex> GetNeighbors()
    {
        return edges.Select(e => e.Start == this ? e.End : e.Start).ToList();
    }

    public Vertex(Vector3 position) { this.position = position; }
}
