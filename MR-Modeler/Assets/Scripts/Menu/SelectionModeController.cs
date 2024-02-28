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
    Dictionary<TargetMode, Toggle> TargetToggles = new();

    public static SelectionModeController Instance;
    SelectionModeController() { Instance = this; }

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
                    controller.selectionMode = mode;                
            });
        }
        ClearButton.onClick.AddListener(ClearSelection);

        toggles = targetModeToggleGroup.GetComponentsInChildren<Toggle>();
        foreach (TargetMode mode in System.Enum.GetValues(typeof(TargetMode)))
        {
            TargetToggles[mode] = toggles[(int)mode];
            toggles[(int)mode].onValueChanged.AddListener((bool value) =>
            {
                if (value)
                    controller.targetMode = mode;                
            });
        }
    }

    public void SelectMode(SelectionMode mode)
    {
        SelectionToggles[mode].isOn = true;
    }

    public void SelectMode(TargetMode mode)
    {
        TargetToggles[mode].isOn = true;
    }

    public void UpdateToggles(SelectionMode[] modes, TargetMode[] targets)
    {
        var oldMode = controller.selectionMode;
        var oldTaget = controller.targetMode;
        foreach (KeyValuePair<SelectionMode, Toggle> pair in SelectionToggles)
        {
            pair.Value.gameObject.SetActive(modes.Contains(pair.Key));
            PrefabHelper.prefabs.UpdateInteractable(pair.Value, true);
        }

        if (!modes.Contains(controller.selectionMode) && modes.Length > 0)
            SelectionToggles[modes[0]].isOn = true;
        else
            SelectionToggles[oldMode].isOn = true;

        foreach (KeyValuePair<TargetMode, Toggle> pair in TargetToggles)
        {
            pair.Value.gameObject.SetActive(targets.Contains(pair.Key));
            PrefabHelper.prefabs.UpdateInteractable(pair.Value, true);
        }

        if (!modes.Contains(controller.selectionMode) && modes.Length > 0)
            TargetToggles[targets[0]].isOn = true;
        else
            TargetToggles[oldTaget].isOn = true;
    }

    public void UpdateInteractable(SelectionMode[] modes)
    {
        var oldMode = controller.selectionMode;
        foreach (KeyValuePair<SelectionMode, Toggle> pair in SelectionToggles)
            PrefabHelper.prefabs.UpdateInteractable(pair.Value, modes.Contains(pair.Key));

        if (!modes.Contains(controller.selectionMode) && modes.Length > 0)
            SelectionToggles[modes[0]].isOn = true;
        else
            SelectionToggles[oldMode].isOn = true;
    }

    public void UpdateInteractable(TargetMode[] targets)
    {
        var oldMode = controller.targetMode;
        foreach (KeyValuePair<TargetMode, Toggle> pair in TargetToggles)
            PrefabHelper.prefabs.UpdateInteractable(pair.Value, targets.Contains(pair.Key));

        if (!targets.Contains(oldMode) && targets.Length > 0)
            TargetToggles[targets[0]].isOn = true;
        else
            TargetToggles[oldMode].isOn = true;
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
