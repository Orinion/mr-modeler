using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum SelectionMode
{
    Vertecies,
    Edges,
    Triangles,
    Faces,
}

public enum TargetMode
{
    Single,
    Multiple,
    Box,
}

public class SelectionController : MonoBehaviour
{
    public SelectionMode selectionMode = SelectionMode.Vertecies;
    public TargetMode targetMode = TargetMode.Single;
    private MeshFilter meshFilter;
    private Mesh mesh => meshFilter.sharedMesh;
    private ModelController controller => ModelController.Instance;
    private Model model => controller?.SelectedModel;
    private Model lastModel = null;

    public HashSet<Vertex> SelectedVertecies = new();
    public HashSet<Edge> SelectedEdges = new();
    public HashSet<Triangle> SelectedTriangles = new();
    public HashSet<Face> SelectedFaces = new();

    public List<GameObject> VertecyHighlighters = new();
    public List<LineRenderer> EdgeHighlighters = new();

    public int SelectionCount => SelectedFaces.Count + SelectedTriangles.Count 
        + SelectedEdges.Count + SelectedVertecies.Count;
    public bool drawDebugLines = false;

    [SerializeField]
    private Material lineMaterial;

    public static SelectionController Instance;

    SelectionController() { Instance = this; }
    public Vertex[] GetAllSelectedVertices()
    {
       return SelectedVertecies.Concat(SelectedEdges.SelectMany(e => new Vertex[] { e.Start, e.End }))
            .Concat(SelectedTriangles.SelectMany(t => t.Vertecies))
            .Concat(SelectedFaces.SelectMany(f => f.Vertices())).Distinct().ToArray();
    }

    void FixedUpdate() {
        if (model == null) return;
        // Reset Selection if model changed
        if(model != lastModel)
        {
            Clear();
            lastModel = model;
        }
        // Copy transform settings of current model for easy math
        transform.localScale = model.transform.localScale;
        // update position for highlighted Vs and Ts
        if(transform.position != model.transform.position)
        {
            transform.SetPositionAndRotation(model.transform.position, model.transform.rotation);
            UpdateSelectionMesh();
        }
        // update edges
        var edges = SelectedEdges.ToArray();
        for(int i = 0; i < EdgeHighlighters.Count; i++) {
            EdgeHighlighters[i].SetPositions(
                edges[i].vertices.Select(v => v.GlobalPosition(model)).ToArray());
        }
        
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

    public void ClearDeleted()
    {
        foreach(Vertex v in SelectedVertecies.ToArray())
            if(model.FindVertex(v.position) == null)
                SelectedVertecies.Remove(v);
        foreach (Edge e in SelectedEdges.ToArray())
            if (model.FindEdge(e.Start, e.End) == null)
                SelectedEdges.Remove(e);
        foreach (Triangle t in SelectedTriangles.ToArray())
            if (model.FindTriangle(t.Vertecies) == null)
                SelectedTriangles.Remove(t);
        foreach (Face f in SelectedFaces.ToArray())
            if (!model.faces.Contains(f))
                SelectedFaces.Remove(f);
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

        // Create Highlighted Edges
        foreach (var e in EdgeHighlighters)
            Destroy(e.gameObject);
        EdgeHighlighters.Clear();
        foreach(var e in SelectedEdges)
        {

            var lr = new GameObject("LineRenderer - AddTool");
            lr.transform.parent = transform;
            var lineRenderer = PrefabHelper.CreateLineRenderer(transform, lineMaterial, positionCount: 2,
                widthMultiplier: 0.003f);
            lineRenderer.SetPositions(e.vertices.Select(v=>v.GlobalPosition(model)).ToArray());
            EdgeHighlighters.Add(lineRenderer);
        }

        // Create Highlighted Vertecies
        foreach (var v in VertecyHighlighters)
            Destroy(v);
        VertecyHighlighters.Clear();
        foreach (var v in SelectedVertecies)
        {
            var h = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            h.transform.localPosition = v.position;
            VertecyHighlighters.Add(h);
        }
    }

    public float getDistance(Model m, Vector3 localPosition, Vector3 position)
    {
        return (localPosition+m.transform.position - position).magnitude;
    }

    public float getClosestDistanceGlobal(Vector3 position)
    {
        var pL = model.transform.InverseTransformPoint(position);        
        return getClosestDistance(pL, selectionMode) / model.transform.localScale.x; ;
    }

    private float getClosestDistance(Vector3 position, SelectionMode selectionMode)
    {
        var m = model;
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:

                if (ModelController.Instance.DrawOnlyBorder)
                    return model.BorderVertices.Min(v => v.Distance(position));
                else
                    return model.vertices.Min(v => v.Distance(position));
            case SelectionMode.Edges:
                if(ModelController.Instance.DrawOnlyBorder)
                    return m.BorderEdges.Min(e => e.Distance(position));
                else
                    return m.edges.Min(e => e.Distance(position));
            case SelectionMode.Triangles:
                return m.triangles.Min(t => t.Distance(position));
            case SelectionMode.Faces:
                return m.faces.Min(f => f.Distance(position));
            default:
                return 0;
        }
    }

    public Vertex GetClosestVertex(Vector3 pos)
    {
        pos = model.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos, SelectionMode.Vertecies);
        if (ModelController.Instance.DrawOnlyBorder)
            return model.BorderVertices.FirstOrDefault(v => v.Distance(pos) == dist);
        else
            return model.vertices.FirstOrDefault(v => v.Distance(pos) == dist);

    }

    public Edge GetClosestEdge(Vector3 pos)
    {
        pos = model.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos, SelectionMode.Edges);
        if(ModelController.Instance.DrawOnlyBorder)
            return model.BorderEdges.FirstOrDefault(e => e.Distance(pos) == dist);
        else
            return model.edges.FirstOrDefault(e => e.Distance(pos) == dist);
    }

    public Triangle GetClosestTriangle(Vector3 pos)
    {
        pos = model.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos, SelectionMode.Triangles);
        return model.triangles.FirstOrDefault(t => t.Distance(pos) == dist);
    }

    public Face GetClosestFace(Vector3 pos)
    {
        pos = model.transform.InverseTransformPoint(pos);
        var dist = getClosestDistance(pos, SelectionMode.Faces);
        return model.faces.FirstOrDefault(f => f.Distance(pos) == dist);
    }

    private Vector3 GetClosestVector(Vector3 pos)
    {
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                if (model.vertices.Count == 0) return pos;
                return GetClosestVertex(pos).position;
                case SelectionMode.Edges:
                if (model.edges.Length == 0) return pos;
                return GetClosestEdge(pos).Center;
            case SelectionMode.Triangles:
                if (model.triangles.Length == 0) return pos;
                return GetClosestTriangle(pos).Center;
            case SelectionMode.Faces:
                if (model.faces.Count == 0) return pos;
                return GetClosestFace(pos).Center();
            default:
                return Vector3.zero;
        }
    }

    public Vector3 GetClosestGlobalVector(Vector3 pos)
    {
        return model.transform.TransformPoint(GetClosestVector(pos));
    }

    private void SelectEdgeRec(Edge e)
    {
        SelectedEdges.Add(e);
        if (!ModelController.Instance.DrawOnlyBorder)
            return;
        foreach(var edge in e.vertices.SelectMany(v => v.edges).Where(edge => e != edge))
        {
            var a = Vector3.Angle(edge.Direction, e.Direction);

            if ((a == 0f || a== 180f) && !SelectedEdges.Contains(edge))
                SelectEdgeRec(edge);
        }
    }

    public void SelectClosest(Vector3 pos)
    {
        if (model.vertices.Count == 0) return;
        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                SelectedVertecies.Add(GetClosestVertex(pos));
                break;
            case SelectionMode.Edges:
                if (model.edges.Length > 0)
                    SelectEdgeRec(GetClosestEdge(pos));
                break;
            case SelectionMode.Triangles:
                if (model.triangles.Length > 0)
                    SelectedTriangles.Add(GetClosestTriangle(pos));
                break;
            case SelectionMode.Faces:
                if (model.faces.Count > 0)
                    SelectedFaces.Add(GetClosestFace(pos));
                break;
            default:
                break;
        }
        UpdateSelectionMesh();
    }

    public Vector3 AlignedPosition(Vector3 position)
    {
        if(SelectionCount == 0) return position;

        var localPos = model.transform.InverseTransformPoint(position);
        if (SelectedFaces.Any())
            return OrientationHelper.AlignToFaceGobal(model,
                SelectedFaces.OrderBy(f => f.Distance(localPos)).First(), position);

        if (SelectedTriangles.Any())
            return OrientationHelper.AlignToTriangleGlobal(model,
                SelectedTriangles.OrderBy(t => t.Distance(localPos)).First(), position);

        if (SelectedEdges.Any())
            return OrientationHelper.AlignToEdgeGlobal(model,
                SelectedEdges.OrderBy(e => e.Distance(localPos)).First(), position);

        return OrientationHelper.AlignToVertex(model,
            SelectedVertecies.OrderBy(v => v.Distance(localPos)).First(), position);
    }

    public void SelectBox(Vector3 position1, Vector3 position2)
    {
        var m = model;
        var posMin = Vector3.Min(position1, position2);
        var posMax = Vector3.Max(position1, position2);
        bool InBox(Vector3 position){
            return Vector3.Min(posMin, position) == posMin
                && Vector3.Max(posMax, position) == posMax;
        }

        switch (selectionMode)
        {
            case SelectionMode.Vertecies:
                var vertecies = model.vertices.FindAll(v => InBox(v.GlobalPosition(m)));
                vertecies.ForEach(v => SelectedVertecies.Add(v));
                break;
            case SelectionMode.Edges:
                var edges = model.edges.ToList().FindAll(e => InBox(m.transform.TransformPoint(e.Center)));
                edges.ForEach(e => SelectedEdges.Add(e));
                break;
            case SelectionMode.Triangles:
                var triangles = model.triangles.ToList().FindAll(t => InBox(m.transform.TransformPoint(t.Center)));
                triangles.ForEach(t => SelectedTriangles.Add(t));
                break;
            case SelectionMode.Faces:
                var faces = model.faces.FindAll(f => InBox(m.transform.TransformPoint(f.Center())));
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
