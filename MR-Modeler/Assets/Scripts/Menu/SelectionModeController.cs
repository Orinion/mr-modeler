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
    ToggleGroup targetModeToggleGroup;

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
            SelectionToggles[mode] = toggles[(int)mode];
            toggles[(int)mode].onValueChanged.AddListener((bool value) =>
            {
                if (value)
                {
                    controller.selectionMode = mode;
                }
            });
        }
        ClearButton.onClick.AddListener(ClearSelection);

        toggles = targetModeToggleGroup.GetComponentsInChildren<Toggle>();
        foreach (TargetMode mode in System.Enum.GetValues(typeof(TargetMode)))
        {
            toggles[(int)mode].onValueChanged.AddListener((bool value) =>
            {
                if (value)
                {
                    controller.targetMode = mode;
                }
            });
        }
    }

    public void SelectMode(SelectionMode mode)
    {
        SelectionToggles[mode].isOn = true;
    }

    public void UpdateToggles(SelectionMode[] modes, bool usesSelection)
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
            SelectionToggles[modes[0]].isOn = true;
        }

        foreach (Toggle t in targetModeToggleGroup.GetComponentsInChildren<Toggle>())
        {
            t.interactable = usesSelection;
            t.GetComponentInChildren<Image>().color = usesSelection ? enabledColor : disabledColor;
        }
    }
    void ClearSelection()
    {
        controller.Clear();
    }

    string GetCounts()
    {
        if (controller.selectionMode == SelectionMode.Vertecies)
            return controller.SelectedVertecies.Count + " Points";
        if (controller.selectionMode == SelectionMode.Edges)
            return controller.SelectedEdges.Count + " Edges";
        if (controller.selectionMode == SelectionMode.Triangles)
            return controller.SelectedTriangles.Count + " Triangles";
        if (controller.selectionMode == SelectionMode.Faces)
            return controller.SelectedFaces.Count + " Faces";
        return "";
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
