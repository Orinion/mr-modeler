using System.Collections.Generic;
using UnityEngine;

public class SelectionController : MonoBehaviour
{
    ISet<Vertex> SelectedVertecies = new HashSet<Vertex> ();
    ISet<Edge> SelectedEdges = new HashSet<Edge>();
    ISet<Face> SelectedFaces = new HashSet<Face>();

    enum SelectionMode
    {
        All,
        Vertecies,
        Edges,
        Faces,        
    }

    public void Clear()
    {
        SelectedVertecies.Clear();
        SelectedEdges.Clear();
        SelectedFaces.Clear();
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
