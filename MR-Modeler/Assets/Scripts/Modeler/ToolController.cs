using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToolController : MonoBehaviour
{
    [SerializeField]
    public ToolInterface[] tools;

    [HideInInspector]
    public ToolInterface currentTool = null;

    [SerializeField]
    ToggleGroup toolsToggleGroup;
    [SerializeField]
    Button AbortButton;

    [SerializeField]
    GameObject ToolCanvas;
    public bool isSelected => ToolCanvas.activeSelf;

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
        if (!isSelected)
        {
            UnSelect();
            return;
        }
        currentTool.OnUpdate();
        ToolInfo.text = currentTool.GetInfoText();
        ButtonInfo.text = "Buttons: " + currentTool.GetButtonText();        
    }

    public void UnSelect()
    {
        if (currentTool == null)
            return;
        currentTool.OnUnSelect();
        currentTool = null;
        UpdateTools();
        ToolInfo.text = "No Tool selected";
        ButtonInfo.text = "";
    }

    public void Select(int index)
    {
        if (currentTool == tools[index]) return;
        UnSelect();
        currentTool = tools[index];
        SelectionModeController.Instance.UpdateToggles(currentTool.SupportedModes);
        currentTool.OnSelect();
    }

    private void UpdateTools()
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
                    UnSelect();
            });
        }
    }

    public void Awake()
    {
        UpdateTools();
        AbortButton.onClick.AddListener(UnSelect);
    }
}
