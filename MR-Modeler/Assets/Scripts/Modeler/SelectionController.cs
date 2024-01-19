using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum SelectionMode
{
    Vertecies,
    Edges,
    Triangles,
    Faces,
    All,
    NONE
}

public class SelectionController : MonoBehaviour
{
    public SelectionMode selectionMode = SelectionMode.Vertecies;
    private MeshFilter meshFilter;
    private Mesh mesh => meshFilter.sharedMesh;
    private ModelController controller => GetComponentInParent<ModelController>();
    private Model selectedtModel => controller?.SelectedModel;
    private Model lastModel = null;
    public HashSet<Vertex> SelectedVertecies = new();
    public HashSet<Edge> SelectedEdges = new();
    public HashSet<Triangle> SelectedTriangles = new();
    public HashSet<Face> SelectedFaces = new();

    [SerializeField]
    public GameObject VertexHighlightPrefab;
    public List<GameObject> VertecyHighlighters = new();

    public int SelectionCount => SelectedFaces.Count + SelectedTriangles.Count 
        + SelectedEdges.Count + SelectedVertecies.Count;
    public bool drawDebugLines = false;

    public static SelectionController Instance;

    SelectionController() { Instance = this; }
    public Vertex[] GetAllSelectedVertices()
    {
       return SelectedVertecies.Concat(SelectedEdges.SelectMany(e => new Vertex[] { e.Start, e.End }))
            .Concat(SelectedTriangles.SelectMany(t => t.Vertecies))
            .Concat(SelectedFaces.SelectMany(f => f.Vertices())).Distinct().ToArray();
    }

    void FixedUpdate() {
        if (selectedtModel == null) return;
        // Reset Selection if model changed
        if(selectedtModel != lastModel)
        {
            Clear();
            lastModel = selectedtModel;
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

        // Create Highlighted Vertecies
        foreach(var v in VertecyHighlighters)
            Destroy(v);
        VertecyHighlighters.Clear();
        foreach (var v in GetAllSelectedVertices())
        {
            var h = Instantiate(VertexHighlightPrefab, transform);
            h.transform.localPosition = v.position;
            VertecyHighlighters.Add(h);
        }
    }

    public float getDistance(Model m, Vector3 localPosition, Vector3 position)
    {
        return (localPosition+m.transform.position - position).magnitude;
    }

    /**
     * Get closest Distance object to local position
     */
    private float getClosestDistance(Vector3 position)
    {
        var m = selectedtModel;
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                return m.vertices.Min(v => (v.position - position).magnitude);
            case SelectionMode.Edges:
                return m.edges.Min(e => (e.Center - position).magnitude);
            case SelectionMode.Triangles:
                return m.triangles.Min(t => (t.Center - position).magnitude);
            case SelectionMode.Faces:
                return m.faces.Min(f => (f.Center() - position).magnitude);
            default:
                return 0;
        }
    }

    public Vertex GetClosestVertex(Vector3 pos)
    {
        Debug.Assert(selectionMode == SelectionMode.Vertecies);
        pos = selectedtModel.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos);
        return selectedtModel.vertices.First(v => (v.position - pos).magnitude == dist);
    }

    public Edge GetClosestEdge(Vector3 pos)
    {
        Debug.Assert(selectionMode == SelectionMode.Edges);
        pos = selectedtModel.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos);
        return selectedtModel.edges.First(v => (v.Center - pos).magnitude == dist);
    }

    public Triangle GetClosestTriangle(Vector3 pos)
    {
        Debug.Assert(selectionMode == SelectionMode.Triangles);
        pos = selectedtModel.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos);
        return selectedtModel.triangles.First(t => (t.Center - pos).magnitude == dist);
    }

    public Face GetClosestFace(Vector3 pos)
    {
        Debug.Assert(selectionMode == SelectionMode.Faces);
        pos = selectedtModel.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos);
        return selectedtModel.faces.First(f => (f.Center() - pos).magnitude == dist);
    }

    private Vector3 GetClosestVector(Vector3 pos)
    {
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                return GetClosestVertex(pos).position;
                case SelectionMode.Edges:
                return GetClosestEdge(pos).Center;
            case SelectionMode.Triangles:
                return GetClosestTriangle(pos).Center;
            case SelectionMode.Faces:
                return GetClosestFace(pos).Center();
            default:
                return Vector3.zero;
        }
    }
    public Vector3 GetClosestGlobalVector(Vector3 pos)
    {
        return selectedtModel.transform.TransformPoint(GetClosestVector(pos));
    }

    public void SelectClosest(Vector3 pos)
    {
        if (selectedtModel.vertices.Count == 0) return;
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                SelectedVertecies.Add(GetClosestVertex(pos));
                break;
            case SelectionMode.Edges:
                SelectedEdges.Add(GetClosestEdge(pos));
                break;
            case SelectionMode.Triangles:
                SelectedTriangles.Add(GetClosestTriangle(pos));
                break;
            case SelectionMode.Faces:
                SelectedFaces.Add(GetClosestFace(pos));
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
                vertecies.ForEach(v => SelectedVertecies.Add(v));
                break;
            case SelectionMode.Triangles:
                var triangles = selectedtModel.triangles.ToList().FindAll(t => Vector3.Min(posMin, m.transform.TransformPoint(t.Center)) == posMin
                && Vector3.Max(posMax, m.transform.TransformPoint(t.Center)) == posMax);
                triangles.ForEach(t => SelectedTriangles.Add(t));
                break;
            case SelectionMode.Faces:
                var faces = selectedtModel.faces.FindAll(f => Vector3.Min(posMin, m.transform.TransformPoint(f.Center())) == posMin
                && Vector3.Max(posMax, m.transform.TransformPoint(f.Center())) == posMax);
                faces.ForEach(f => SelectedFaces.Add(f));
                break;
            default:
                break;
        }
        UpdateSelectionMesh();
    }

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshFilter.sharedMesh = new Mesh();
    }
}
