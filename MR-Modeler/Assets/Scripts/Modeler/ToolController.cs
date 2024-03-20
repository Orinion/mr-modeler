using System;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ToolController : MonoBehaviour
{
    public static ToolController instance;
    public ToolController() { instance = this; }

    [SerializeField]
    public ToolInterface[] tools;

    [HideInInspector]
    public ToolInterface currentTool = null;

    [SerializeField]
    ToggleGroup toolsToggleGroup;

    [SerializeField]
    GameObject ToolCanvas;
    bool wasSelected = false;
    public bool isSelected => ToolCanvas.activeSelf;

    // Remember tool if Menu becomes unselected
    ToolInterface lastTool = null;
    Model model => ModelController.Instance.SelectedModel;
    Model last = null;

    [SerializeField]
    TMP_Text ToolDescription;
    [SerializeField]
    TMP_Text ToolInfo;
    [SerializeField]
    TMP_Text ButtonInfo;

    // Update is called once per frame
    void Update()
    {
        if (last != model)
        {
            UpdateTools();
            last = model;
        }
        if (currentTool == null)
        {
            if(isSelected && !wasSelected)
            {
                foreach (ToolInterface tool in tools)
                    if (tool.CanSelect())
                    {
                        SnapTo(tool);
                        break;
                    }
                wasSelected = true;
                if (lastTool != null)
                {
                    if (lastTool.CanSelect())
                    {
                        Select(Array.IndexOf(tools, lastTool));
                        SnapTo(lastTool);
                    }
                    lastTool = null;
                }
                else 
                    UpdateTools();
            }
            if (!isSelected)
                wasSelected = false;
            return;
        }
        if (!currentTool.CanSelect())
        {
            UnSelect();
            UpdateTools();
            return;
        }
        if (!isSelected)
        {
            wasSelected = false;
            lastTool = currentTool;
            UnSelect();
            UpdateTools();
            return;
        }

        currentTool.OnUpdate();
        ToolInfo.text = "<u>Settings</u>: " + currentTool.GetInfoText();
        ButtonInfo.text = "<u>Buttons</u>: " + currentTool.GetButtonText();        
    }

    public void UnSelect()
    {
        if (currentTool == null)
            return;
        currentTool.OnUnSelect();
        currentTool = null;
        if(model != null) { 
            if(model.CanBeModified)
                ToolInfo.text = "No Tool selected";
            else
                ToolInfo.text = "Model locked";
        } else
            ToolInfo.text = "No Model available";
        ButtonInfo.text = "";
        ToolDescription.text = "Select a Tool using the left menu, or the radial menu by moving the left joystick.";
    }

    public void SnapTo(ToolInterface tool)
    {
        SnapTo(toolsToggleGroup.GetComponentsInChildren<Toggle>()[Array.IndexOf(tools, tool)]
            .GetComponent<RectTransform>());
    }

    public void SnapTo(RectTransform target)
    {
        var t = toolsToggleGroup.transform.parent.parent;
        var rect = toolsToggleGroup.GetComponent<RectTransform>();
        var y = (t.InverseTransformPoint(rect.position)
                - t.InverseTransformPoint(target.position)).y;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y - 20f);
    }

    public void Select(int index)
    {
        if (currentTool == tools[index]) return;
        if (currentTool != null)
            currentTool.OnUnSelect();
        currentTool = tools[index];
        ToolDescription.text = currentTool.GetDescription();
        UpdateTools();
        SelectionModeController.Instance.UpdateToggles(currentTool.SupportedModes, currentTool.SupportedTargets);
        currentTool.OnSelect();
    }

    private void UpdateTools()
    {
        var ts = toolsToggleGroup.GetComponentsInChildren<Toggle>();
        // Add new with listener
        for (int i = 0; i < tools.Length; i++)
        {
            var toggle = ts[i];
            toggle.isOn = currentTool == tools[i];
            toggle.interactable = tools[i].CanSelect();
        }
    }

    private void CreateTools()
    {
        // Destroy old
        foreach (Transform child in toolsToggleGroup.transform)
            Destroy(child.gameObject);
        // Add new with listener
        for (int i = 0; i < tools.Length; i++)
        {
            var g = Instantiate(PrefabHelper.prefabs.image_toggle_prefab, toolsToggleGroup.transform);
            var tool = tools[i];
            g.GetComponentInChildren<TMP_Text>().text = tool.ToolName;
            g.transform.GetChild(1).GetComponent<Image>().sprite = tool.icon;
            var index = i;
            var toggle = g.GetComponent<Toggle>();
            toggle.group = toolsToggleGroup;
            toggle.isOn = currentTool == tool;
            toggle.onValueChanged.AddListener((bool value) =>
            {
                if (value)
                    Select(index);
                else
                {
                    if (currentTool == tool)
                        UnSelect();
                }
            });
        }
    }

    public void Awake()
    {
        CreateTools();
        ToolInfo.text = "No Tool selected";
        ButtonInfo.text = "";
        ToolDescription.text = "Select a Tool using the left menu, or the radial menu by moving the left joystick.";
    }
}
