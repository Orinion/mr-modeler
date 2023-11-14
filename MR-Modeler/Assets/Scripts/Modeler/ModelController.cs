using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModelController : Singleton
{
    public List<Model> models = new List<Model>();
    public int selected = 0;

    [SerializeField]
    public GameObject modelPrefab;

    public Model SelectedModel => models.Count > selected && selected >= 0 ? models[selected] : null;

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
    }

    public void AddModel()
    {
        var g = Instantiate(modelPrefab, transform);
        g.name = "Model " + (models.Count + 1);
        models.Add(g.GetComponent<Model>());
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
