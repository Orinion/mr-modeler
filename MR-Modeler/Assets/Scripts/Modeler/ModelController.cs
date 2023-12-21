using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModelController : MonoBehaviour
{
    public List<Model> models = new List<Model>();
    public int selected = 0;

    [SerializeField]
    public GameObject modelPrefab;

    [SerializeField]
    public Mesh[] MeshPrefabs;
    public Model SelectedModel => models.Count > selected && selected >= 0 ? models[selected] : null;

    [SerializeField]
    GameObject vertexPrefab;

    [SerializeField]
    Material lineMaterial;

    [SerializeField]
    Material WireFrameMRTK;
    public bool useMRTKwireframe = false;

    [SerializeField]
    Color lineColor;
    public void LoadModelFromFilter()
    {
        var model = SelectedModel;
        var m = model.GetComponent<MeshFilter>().sharedMesh;

        foreach(var v in m.vertices)
        {
            if (model.FindVertex(v) == null)
                model.AddVertex(v);
        }
        // Convert single array to array of arrays for easier processing
        var triangles = m.triangles.Select(i => model.FindVertex(m.vertices[i])).Select((elem, index) => new { elem, index })
            .GroupBy(x => x.index / 3) // create groups of 3
            .Select(x => new Vertex[] {
                          x.ElementAt(0).elem,
                          x.ElementAt(1).elem,
                          x.ElementAt(2).elem}
            ).ToList();

        foreach (var t in triangles)
            model.AddTriangle(t);
    }

    public void SendModelToFilter()
    {
        var model = SelectedModel;
        var m = model.GetComponent<MeshFilter>().sharedMesh;
        m.Clear();
        m.vertices = model.vertices.Select(v => v.position).ToArray();
        m.triangles = model.faces.SelectMany(v => v.triangles).SelectMany(t => t.Indecies).ToArray();

        foreach (Transform child in model.transform)
            Destroy(child.gameObject);
        foreach (Vertex v in model.vertices)
            if (v.triangles.Count < 3)
                Instantiate(vertexPrefab, model.transform).transform.position = model.transform.TransformPoint(v.position);
        if (useMRTKwireframe) /// CHANGE FOR TESTING
            model.GetComponent<MeshRenderer>().material = WireFrameMRTK;
        else
            foreach (Edge e in model.edges)
            {
                var lr = new GameObject("LineRenderer - AddTool");
                lr.transform.parent = model.transform;
                var lineRenderer = lr.AddComponent<LineRenderer>();
                lineRenderer.widthMultiplier = 0.002f;
                lineRenderer.material = lineMaterial;
                Gradient gradient = new Gradient();
                gradient.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(lineColor, 0.0f), new GradientColorKey(lineColor, 1.0f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(1f, 0.0f), new GradientAlphaKey(1f, 1.0f) }
                );
                lineRenderer.colorGradient = gradient;
                lineRenderer.loop = false;
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, model.transform.TransformPoint(e.Start.position));
                lineRenderer.SetPosition(1, model.transform.TransformPoint(e.End.position));
            }
    }

    public void AddModel()
    {
        var g = Instantiate(modelPrefab, transform);
        g.name = "Model " + (models.Count + 1);
        var mf = g.GetComponent<MeshFilter>();
        var mesh = mf.sharedMesh;
        // Create Deep copy of Mesh to no override it
        mf.sharedMesh = new Mesh()
        {
            vertices = mesh.vertices,
            triangles = mesh.triangles
        };
        models.Add(g.GetComponent<Model>());
        selected = models.Count - 1;
    }

    public void RemoveSelectedModel()
    {
        var old = SelectedModel;
        models.RemoveAt(selected);
        Destroy(old.gameObject);
        selected = 0;
    }

}
