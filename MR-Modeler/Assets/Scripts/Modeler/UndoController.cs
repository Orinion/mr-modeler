using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class UndoController : MonoBehaviour
{
    public struct MeshCopy
    {
        public Vector3[] vertices;
        public int[] indicies;
        public int[] singleEdges;
        public Vector3 position;
        public Quaternion rotation;

        public MeshCopy(Vector3[] vertices, int[] indicies, int[] singleEdges, Vector3 position, Quaternion rotation)
        {
            this.vertices = vertices;
            this.indicies = indicies;
            this.singleEdges = singleEdges;
            this.position = position;
            this.rotation = rotation;
        }

        public bool Equals(MeshCopy other)
        {
            return position == other.position && rotation == other.rotation
            && Enumerable.SequenceEqual(vertices, other.vertices)
            && Enumerable.SequenceEqual(singleEdges, other.singleEdges)
            && Enumerable.SequenceEqual(indicies, other.indicies);
        }
    }

    [SerializeField]
    Button UndoButton;

    TMP_Text UndoButtonText;

    public static UndoController instance;
    public UndoController() { instance = this; }

    Dictionary<Model, Stack<MeshCopy>> copy_history = new();
    Stack<MeshCopy> current => model != null && copy_history.TryGetValue(model, out var value) ? value : null;

    ModelController modelC => ModelController.Instance;
    Model model => modelC.SelectedModel;
    ToolInterface tool => ToolController.instance.currentTool;
    public bool CanUndo => model != null && copy_history.ContainsKey(model);

    void Start()
    {
        UndoButton.onClick.AddListener(LoadCopy);
        UndoButtonText = UndoButton.GetComponentInChildren<TMP_Text>();
    }

    private void FixedUpdate()
    {
        UpdateButton();
    }

    private void UpdateButton()
    {
        PrefabHelper.prefabs.UpdateInteractable(UndoButton, CanUndo);
        if (current != null)
            UndoButtonText.text = "Undo " + current.Count;
        else
            UndoButtonText.text = "Undo 0";
    }

    private void OnEnable()
    {
        // Forget deleted models
        foreach(var model in copy_history.Keys.ToArray())
            if(!modelC.models.Contains(model))
                copy_history.Remove(model);
    }

    public void SaveCopy()
    {
        if (model == null) return;
        var meshCopy = new MeshCopy(
            model.vertices.Select(v => v.position * 1).ToArray(),
            model.triangles.SelectMany(t => t.Indecies).ToArray(),
            model.singleEdges.SelectMany(e => e.Indecies).ToArray(),
            model.transform.position, model.transform.rotation);

        if (current == null)
            copy_history[model] = new();
        else
            if (current.Count > 0 && current.Peek().Equals(meshCopy))
                return;
        current.Push(meshCopy);
    }

    public void LoadCopy()
    {
        if (model == null) return;
        if (tool && tool.BlockGrab())
        {
            ToolController.instance.UnSelect();
        };
        var stack = current;
        if (stack == null || stack.Count == 0)
        {
            copy_history.Remove(model);
            modelC.RemoveSelectedModel();
            return;
        }
        var meshCopy = stack.Pop();
        var m = model.meshFilter.sharedMesh;
        m.Clear();
        m.vertices = meshCopy.vertices;
        m.triangles = meshCopy.indicies;

        model.transform.SetPositionAndRotation(meshCopy.position, meshCopy.rotation);
        modelC.LoadModelFromFilter();
        for (int i = 0; i < meshCopy.singleEdges.Length - 1; i += 2)
        {
            var v1 = model.vertices[meshCopy.singleEdges[i]];
            var v2 = model.vertices[meshCopy.singleEdges[i+1]];
            model.AddEdge(v1, v2);
        }
        modelC.UpdateMesh();
    }
}
