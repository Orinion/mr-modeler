using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectionModeController : MonoBehaviour
{
    [SerializeField]
    ToggleGroup selectionModeToggleGroup;

    [SerializeField]
    Button ClearButton;

    [SerializeField]
    TMP_Text SelectionText;

    public SelectionController controller => FindAnyObjectByType<SelectionController>();

    void InitListeners()
    {
        var toggles = selectionModeToggleGroup.GetComponentsInChildren<Toggle>();
        foreach(SelectionMode mode in System.Enum.GetValues(typeof(SelectionMode)))
        {
            if(mode == SelectionMode.NONE) continue;

            toggles[(int)mode].onValueChanged.AddListener((bool value) =>
            {
                var my_mode = mode;
                if (value)
                {
                    controller.Clear();
                    controller.selectionMode = mode;
                }
            });
        }

        ClearButton.onClick.AddListener(ClearSelection);
    }

    void ClearSelection()
    {
        controller.Clear();
    }

    string GetCounts()
    {
        string t = "";
        if (controller.selectionMode == SelectionMode.Vertecies)
            t += controller.SelectedVertecies.Count + " Vertecies";
        if (controller.selectionMode == SelectionMode.Edges)
            t += controller.SelectedEdges.Count + " Edges";
        if (controller.selectionMode == SelectionMode.Triangles)
            t += controller.SelectedTriangles.Count + " Triangles";
        if (controller.selectionMode == SelectionMode.Faces)
            t += controller.SelectedFaces.Count + " Faces";
        return t;
    }
    private void FixedUpdate()
    {
        SelectionText.text = controller.SelectionCount.ToString();
    }

    public void Awake()
    {
        InitListeners();
    }
}
