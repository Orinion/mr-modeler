using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

    public SelectionController controller => SelectionController.Instance;
    Dictionary<SelectionMode, Toggle> SelectionToggles = new();

    public static SelectionModeController Instance;
    SelectionModeController() { Instance = this; }

    [SerializeField]
    Color enabledColor = Color.blue;
    [SerializeField]
    Color disabledColor = Color.white;

    void InitListeners()
    {
        controller.selectionMode = SelectionMode.Vertecies;
        var toggles = selectionModeToggleGroup.GetComponentsInChildren<Toggle>();
        foreach(SelectionMode mode in System.Enum.GetValues(typeof(SelectionMode)))
        {
            if(mode == SelectionMode.NONE) continue;
            SelectionToggles[mode] = toggles[(int)mode];
            toggles[(int)mode].onValueChanged.AddListener((bool value) =>
            {
                if (value)
                {
                    //controller.Clear();
                    controller.selectionMode = mode;
                }
            });
        }
        ClearButton.onClick.AddListener(ClearSelection);
    }

    public void UpdateToggles(SelectionMode[] modes)
    {
        foreach(KeyValuePair<SelectionMode, Toggle> pair in SelectionToggles)
        {
            var compatible = modes.Contains(pair.Key);
            pair.Value.interactable = compatible;

            pair.Value.GetComponentInChildren<Image>().color = compatible ? enabledColor : disabledColor;
        }
        if (!modes.Contains(controller.selectionMode) && modes.Length>0)
        {
            // Select first compatible
            SelectionToggles[modes[0]].Select();
        }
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
        SelectionText.text = GetCounts();
    }

    public void Awake()
    {
        InitListeners();
    }
}
