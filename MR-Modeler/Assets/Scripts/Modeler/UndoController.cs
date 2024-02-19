using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UndoController : MonoBehaviour
{
    public struct MeshCopy
    {
        public Vector3[] vertecies;
        public int[] indicies;
        public Vector3 position;
        public Quaternion rotation;

        public MeshCopy(Vector3[] vertecies, int[] indicies, Vector3 position, Quaternion rotation)
        {
            this.vertecies = vertecies;
            this.indicies = indicies;
            this.position = position;
            this.rotation = rotation;
        }

        public bool Equals(MeshCopy other)
        {
            return position == other.position && rotation == other.rotation
            && Enumerable.SequenceEqual(vertecies, other.vertecies) 
            && Enumerable.SequenceEqual(indicies, other.indicies);
        }
    }

    [SerializeField]
    Button UndoButton;

    [SerializeField]
    GameObject UndoButtonBG;
    TMP_Text UndoButtonText;

    public static UndoController instance;
    public UndoController() { instance = this; }

    Dictionary<Model, Stack<MeshCopy>> copy_history = new();
    Stack<MeshCopy> current => model != null && copy_history.TryGetValue(model, out var value) ? value : null;

    ModelController modelC => ModelController.Instance;
    Model model => modelC.SelectedModel;
    public bool CanUndo => model != null && copy_history.ContainsKey(model)
        && copy_history[modelC.SelectedModel].Count > 0;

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
        var isInteractable = CanUndo;
        UndoButton.interactable =  isInteractable;
        UndoButtonBG.SetActive(isInteractable);
        if (current != null)
            UndoButtonText.text = "Undo " + current.Count;
        else
            UndoButtonText.text = "Undo 0";

    }

    public void SaveCopy()
    {
        if (model == null) return;

        var meshCopy = new MeshCopy(
            model.vertices.Select(v => v.position).ToArray(),
            model.triangles.SelectMany(t => t.Indecies).ToArray(),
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
        var stack = current;
        if (stack == null || stack.Count == 0)
        {
            modelC.RemoveSelectedModel();
            return;
        }
        var meshCopy = stack.Pop();
        var m = model.meshFilter.sharedMesh;
        m.Clear();
        m.vertices = meshCopy.vertecies;
        m.triangles = meshCopy.indicies;

        model.transform.SetPositionAndRotation(meshCopy.position, meshCopy.rotation);
        modelC.LoadModelFromFilter();
        modelC.SendModelToFilter();
    }
}
