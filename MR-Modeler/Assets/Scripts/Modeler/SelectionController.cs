using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.PlayerLoop;

public enum SelectionMode
{
    All,
    Vertecies,
    Edges,
    Triangles,
    Faces,
}

public class SelectionController : Singleton
{
    public SelectionMode selectionMode = SelectionMode.Vertecies;
    private Mesh mesh => GetComponent<MeshFilter>().sharedMesh;
    private ModelController controller => GetComponentInParent<ModelController>();
    private Model selectedtModel => controller?.SelectedModel;
    private int modelIndex = -1;
    public HashSet<Vertex> SelectedVertecies = new();
    public HashSet<Edge> SelectedEdges = new();
    public HashSet<Triangle> SelectedTriangles = new();
    public HashSet<Face> SelectedFaces = new();

    public bool drawDebugLines = false;

    public Vertex[] GetAllSelectedVertices()
    {
       return SelectedVertecies.Concat(SelectedEdges.SelectMany(e => new Vertex[] { e.Start, e.End }))
            .Concat(SelectedTriangles.SelectMany(t => t.Vertecies))
            .Concat(SelectedFaces.SelectMany(f => f.Vertices())).Distinct().ToArray();
    }

    void FixedUpdate() {
        var m = selectedtModel;
        if (m == null) return;
        // Reset Selection if model changed
        if(modelIndex != controller.selected)
        {
            Clear();
            modelIndex = controller.selected;
        }
        // Copy transform settings of current model for easy math
        transform.localScale = selectedtModel.transform.localScale;
        transform.SetPositionAndRotation(selectedtModel.transform.position, selectedtModel.transform.rotation);
    }

    void OnDrawGizmosSelected()
    {
        if (!drawDebugLines)
            return;
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.red;
        foreach(Vertex v in GetAllSelectedVertices())
            Gizmos.DrawWireSphere(transform.TransformPoint(v.position), 0.01f);
    }
    public void Clear()
    {
        SelectedVertecies.Clear();
        SelectedEdges.Clear();
        SelectedTriangles.Clear();
        SelectedFaces.Clear();
    }

    public void UpdateSelectionMesh()
    {
        var m = mesh;
        m.Clear();
        //Find all selected vertecies in selected triangles and faces
        HashSet<Vector3> verts = new();
        foreach(Triangle tri in SelectedTriangles)
            foreach(Vertex v in tri.Vertecies)
                verts.Add(v.position);
        foreach (Face f in SelectedFaces)
            foreach (Vertex v in f.Vertices())
                verts.Add(v.position);
        var vertecies = verts.ToList();
        m.vertices = vertecies.ToArray();

        //Find all selected triangles in selected triangles and faces
        HashSet<Vector3[]> tris = new();
        foreach (Triangle tri in SelectedTriangles)
            tris.Add(new Vector3[]{ tri.v1.position, tri.v2.position, tri.v3.position});
        foreach (Face f in SelectedFaces)
            foreach (Triangle tri in f.triangles)
                tris.Add(new Vector3[] { tri.v1.position, tri.v2.position, tri.v3.position });
        var triangles = tris.SelectMany(vs => vs.Select(v => vertecies.IndexOf(v))); // convert to index
        m.triangles = triangles.ToArray();
    }

    public float getDistance(Model m, Vector3 localPosition, Vector3 position)
    {
        return (localPosition+m.transform.position - position).magnitude;
    }

    public float getClosestDistance(Vector3 position)
    {
        var m = selectedtModel;
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                return m.vertices.Min(v => (v.position - position).magnitude);
            case SelectionMode.Triangles:
                return m.trinagles.Min(t => (t.Center - position).magnitude);
            case SelectionMode.Faces:
                return m.faces.Min(f => (f.Center() - position).magnitude);
            default:
                return 0;
        }
    }

    public void SelectClosest(Vector3 pos)
    {
        var dist = getClosestDistance(pos);
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                SelectClosestVertecy(pos, dist);
                break;
            case SelectionMode.Triangles:
                SelectClosestTriangle(pos, dist);
                break;
            case SelectionMode.Faces:
                SelectClosestFace(pos, dist);
                break;
            default:
                break;
        }
        UpdateSelectionMesh();
    }

    public void SelectClosestFace(Vector3 position, float dist)
    {
        var face = selectedtModel.faces.First(f => (f.Center() - position).magnitude == dist);
        SelectedFaces.Add(face);
    }

    public void SelectClosestTriangle(Vector3 position, float dist)
    {
        var triangle = selectedtModel.trinagles.First(t => (t.Center - position).magnitude == dist);
        SelectedTriangles.Add(triangle);
    }


    public void SelectClosestVertecy(Vector3 position, float dist)
    {
        var vert = selectedtModel.vertices.First(v => (v.position - position).magnitude == dist);
        SelectedVertecies.Add(vert);
    }
    void Awake()
    {
        GetComponent<MeshFilter>().sharedMesh = new Mesh();
    }
}
