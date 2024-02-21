using TMPro;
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
    public bool isSelected => ToolCanvas.activeSelf;

    [SerializeField]
    TMP_Text ToolDescription;
    [SerializeField]
    TMP_Text ToolInfo;
    [SerializeField]
    TMP_Text ButtonInfo;

    // Update is called once per frame
    void Update()
    {
        if (currentTool == null)
        {
            return;
        }
        if (!isSelected || currentTool.RequiresModel() && ModelController.Instance.SelectedModel == null)
        {
            UnSelect();
            return;
        }

        currentTool.OnUpdate();
        ToolInfo.text = "Settings: " + currentTool.GetInfoText();
        ButtonInfo.text = "Buttons: " + currentTool.GetButtonText();        
    }

    public void UnSelect()
    {
        if (currentTool == null)
            return;
        currentTool.OnUnSelect();
        currentTool = null;
        ToolInfo.text = "No Tool selected";
        ButtonInfo.text = "";
        ToolDescription.text = "Select a Tool using the left menu, or the radial menu by moving the left joystick.";
        UpdateTools();
    }

    public void Select(int index)
    {
        if (currentTool == tools[index]) return;
        if(currentTool != null)
            currentTool.OnUnSelect();
        if (tools[index].RequiresModel() && ModelController.Instance.SelectedModel == null)
        {
            currentTool = null;
            ToolInfo.text = "Add Object first";
            ButtonInfo.text = "";
            return;
        }
        currentTool = tools[index];
        ToolDescription.text = currentTool.GetDescription();
        UpdateTools();
        SelectionModeController.Instance.UpdateToggles(currentTool.SupportedModes, currentTool is SelectToolInterface);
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
            var g = Instantiate(PrefabHelper.prefabs.toggle_prefab, toolsToggleGroup.transform);
            var tool = tools[i];
            g.GetComponentInChildren<TMP_Text>().text = tool.ToolName;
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
                    if(currentTool == tool)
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
