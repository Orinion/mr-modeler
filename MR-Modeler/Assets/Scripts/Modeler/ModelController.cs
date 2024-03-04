using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModelController : MonoBehaviour
{
    public List<Model> models = new();
    private int selected = 0;

    [SerializeField]
    public GameObject modelPrefab;

    [SerializeField]
    public Mesh[] MeshPrefabs;
    public Model SelectedModel
    {
        get => models.Count > selected && selected >= 0 ? models [selected] : null;
        set
        {
            if (value == null) { selected = 0; }
            for (int i = 0; i < models.Count; i++)            
                if (models[i] == value)
                {
                    var prev = models[selected];
                    selected = i;
                    UpdateMesh(prev);
                    UpdateMesh(models[selected]);
                    return;
                }
            selected = 0;
        }
    } 

    public int Selected
    {
        get => selected;
        set
        {
            if(selected == value) return;
            if (value >= models.Count) return;
            var previous = selected;
            selected = value;
            if (previous < models.Count)
                UpdateMesh(models[previous]);

            if (selected < models.Count)
                UpdateMesh(models[selected]);
        }
    }

    [SerializeField]
    Material SelectedModelMaterial;

    [SerializeField]
    Material unselectedModelMaterial;

    [SerializeField]
    Material lockedMaterial;

    [SerializeField]
    Color lineColor;

    public static ModelController Instance;
    ModelController() { Instance = this; }
    private float zoom = 1f;

    public float Zoom { 
        get => zoom;
        set {
            if(zoom == value) return;
            zoom = value;
            foreach(var model in models)
            {
                model.transform.localScale = Vector3.one * zoom;
                UpdateMesh(model);
            }
        } 
    }
    private bool drawOnlyBorder = true;
    public bool DrawOnlyBorder
    {
        get => drawOnlyBorder;
        set
        {
            if (drawOnlyBorder == value) return;
            drawOnlyBorder = value;
            UpdateAllMeshes();
        }
    }

    public void UpdateAllMeshes() {
        foreach (var model in models)
            UpdateMesh(model);        
    }

    public void LoadModelFromFilter()
    {
        LoadModelFromFilter(SelectedModel);
    }

    public void LoadModelFromFilter(Model model)
    {
        var m = model.meshFilter.sharedMesh;

        model.vertices.Clear();
        foreach (var v in m.vertices)
        {
            if (model.FindVertex(v) == null)
                model.AddVertex(v);
        }
        model.faces.Clear();
        // Convert single array to array of arrays for easier processing
        var triangles = m.triangles.Select(i => model.FindVertex(m.vertices[i])).Select((elem, index) => new { elem, index })
            .GroupBy(x => x.index / 3) // create groups of 3
            .Select(x => new Vertex[] {
                          x.ElementAt(0).elem,
                          x.ElementAt(1).elem,
                          x.ElementAt(2).elem
            }).ToList();

        foreach (var t in triangles)
            model.AddTriangle(t);
        model.singleEdges.Clear();
    }

    private Material GetMaterial(Model model)
    {
        if (model.isLocked) return lockedMaterial;
        if (model.isSelected) return SelectedModelMaterial;
        return unselectedModelMaterial;
    }

    private void SetupLines(Transform t, Edge[] edges)
    {
        LineRenderer[] lrs = t.GetComponentsInChildren<LineRenderer>();
        int index = 0;
        foreach (Edge e in edges)
        {
            if(e == null)
            {
                Debug.LogWarning("Edge null");
                continue;
            }
            if (e.Start == null || e.End == null)
            {
                Debug.LogWarning("Edge not connected");
                continue;
            }
            if (index < lrs.Length)
            {
                var lr = lrs[index];
                lr.SetPosition(0, t.TransformPoint(e.Start.position));
                lr.SetPosition(1, t.TransformPoint(e.End.position));
            }
            else
            {
                var lineRenderer = PrefabHelper.prefabs.CreateLineRenderer(t, positionCount: 2, widthMultiplier: 0.001f);
                Gradient gradient = new();
                gradient.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(lineColor, 0.0f), new GradientColorKey(lineColor, 1.0f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(1f, 0.0f), new GradientAlphaKey(1f, 1.0f) }
                );
                lineRenderer.colorGradient = gradient;
                lineRenderer.SetPosition(0, t.TransformPoint(e.Start.position));
                lineRenderer.SetPosition(1, t.TransformPoint(e.End.position));
            }
            index++;
        }
        while(index<lrs.Length)
        {
            Destroy(lrs[index].gameObject);
            index++;
        }

    }

    public void UpdateMesh(Model model)
    {
        if(model == null) return;
        if(!models.Contains(model)) return;

        var m = model.meshFilter.sharedMesh;
        m.Clear();
        foreach (Transform child in model.transform)
            if(child.GetComponent<MeshRenderer>())
                Destroy(child.gameObject);
        if (!model.isVisible) {
            SetupLines(model.transform, new Edge[0]);
            return;
        };
        m.vertices = model.vertices.Select(v => v.position).ToArray();
        m.triangles = model.triangles.SelectMany(t => t.Indecies).ToArray();
        m.RecalculateBounds();
        m.RecalculateNormals();
                
        foreach (Vertex v in model.vertices)
            if (v.triangles.Count == 0)
            {
                var marker = Instantiate(PrefabHelper.prefabs.vertex_prefab, model.transform);
                marker.transform.localPosition = v.position;
            }

        model.meshRenderer.material = GetMaterial(model);

        if (!model.isLocked)
        {
            if(drawOnlyBorder)
                SetupLines(model.transform, model.BorderEdges);
            else
                SetupLines(model.transform, model.edges);

        }
        else
            SetupLines(model.transform, new Edge[0]);

    }

    public void UpdateMesh()
    {
        UpdateMesh(SelectedModel);
    }

    public Model AddModel()
    {
        var g = Instantiate(modelPrefab, transform); 
        g.transform.localScale = Vector3.one * zoom;
        int i = 1;
        while (models.Any(m => m.ModelName.Equals("Model " + i))) i++;
        g.name = "Model " + i;
        var model = g.GetComponent<Model>();
        model.ModelName = g.name;
        var mf = g.GetComponent<MeshFilter>();
        var mesh = mf.sharedMesh;
        // Create Deep copy of Mesh to no override it
        mf.sharedMesh = new Mesh()
        {
            vertices = mesh.vertices,
            triangles = mesh.triangles
        };
        models.Add(model);
        Selected = models.Count - 1;
        return model;
    }

    public void RemoveSelectedModel()
    {
        var old = SelectedModel;
        models.RemoveAt(selected);
        Destroy(old.gameObject);
        selected = System.Math.Max(selected - 1, 0);
        UpdateMesh(SelectedModel);
    }

    public void ApplyZoom()
    {
        foreach (var v in SelectedModel.vertices)
            v.position *= zoom;
        Zoom = 1;
    }
}
