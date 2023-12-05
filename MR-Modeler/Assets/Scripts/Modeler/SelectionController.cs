using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum SelectionMode
{
    All,
    Vertecies,
    Edges,
    Triangles,
    Faces,
    NONE
}

public class SelectionController : MonoBehaviour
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

    public int SelectionCount => SelectedFaces.Count + SelectedTriangles.Count 
        + SelectedEdges.Count + SelectedVertecies.Count;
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

        Gizmos.color = Color.red;
        foreach(Vertex v in SelectedVertecies)
            Gizmos.DrawWireSphere(transform.TransformPoint(v.position), 0.01f);

        foreach (Edge e in SelectedEdges)
            Gizmos.DrawLine(transform.TransformPoint(e.Start.position), transform.TransformPoint(e.End.position));

        Gizmos.color = Color.yellow;
        foreach (Face f in SelectedFaces)
            Gizmos.DrawWireSphere(transform.TransformPoint(f.Center()), 0.01f);

    }
    public void Clear()
    {
        SelectedVertecies.Clear();
        SelectedEdges.Clear();
        SelectedTriangles.Clear();
        SelectedFaces.Clear();
        UpdateSelectionMesh();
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
            case SelectionMode.Edges:
                // TODO
                
                return 0;
            case SelectionMode.Triangles:
                return m.triangles.Min(t => (t.Center - position).magnitude);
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
                var vert = selectedtModel.vertices.First(v => (v.position - pos).magnitude == dist);
                SelectedVertecies.Add(vert);
                break;
            case SelectionMode.Triangles:
                var triangle = selectedtModel.triangles.First(t => (t.Center - pos).magnitude == dist);
                SelectedTriangles.Add(triangle);
                break;
            case SelectionMode.Faces:
                var face = selectedtModel.faces.First(f => (f.Center() - pos).magnitude == dist);
                SelectedFaces.Add(face);
                break;
            default:
                break;
        }
        UpdateSelectionMesh();
    }


    public void SelectBox(Vector3 position1, Vector3 position2)
    {
        var m = selectedtModel;
        var posMin = Vector3.Min(position1, position2);
        var posMax = Vector3.Max(position1, position2);
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                var vertecies = selectedtModel.vertices.FindAll(v => Vector3.Min(posMin, v.GlobalPosition(m)) == posMin
                && Vector3.Max(posMax, v.GlobalPosition(m)) == posMax);
                vertecies.All(v => SelectedVertecies.Add(v));
                break;
            case SelectionMode.Triangles:
                var triangles = selectedtModel.triangles.ToList().FindAll(t => Vector3.Min(posMin, m.transform.TransformPoint(t.Center)) == posMin
                && Vector3.Max(posMax, m.transform.TransformPoint(t.Center)) == posMax);
                triangles.All(t => SelectedTriangles.Add(t));
                break;
            case SelectionMode.Faces:
                var faces = selectedtModel.faces.FindAll(f => Vector3.Min(posMin, m.transform.TransformPoint(f.Center())) == posMin
                && Vector3.Max(posMax, m.transform.TransformPoint(f.Center())) == posMax);
                faces.All(f => SelectedFaces.Add(f));
                break;
            default:
                break;
        }
        UpdateSelectionMesh();
    }

    void Awake()
    {
        GetComponent<MeshFilter>().sharedMesh = new Mesh();
    }
}
