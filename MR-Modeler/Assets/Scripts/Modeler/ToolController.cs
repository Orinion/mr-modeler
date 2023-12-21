using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToolController : MonoBehaviour
{
    [SerializeField]
    ToolInterface[] tools;

    public ToolInterface currentTool = null;
    [SerializeField]
    GameObject togglePrefab;
    [SerializeField]
    ToggleGroup toolsToggleGroup;
    [SerializeField]
    Button AbortButton;
    [SerializeField]
    Button SelectButton;


    [SerializeField]
    TMP_Text ToolInfo;
    [SerializeField]
    TMP_Text ButtonInfo;

    private int selectedToolIndex = -1;

    // Update is called once per frame
    void Update()
    {
        if (currentTool != null)
        {
            currentTool.OnUpdate();
            ToolInfo.text = currentTool.GetInfoText();
            ButtonInfo.text = "Buttons: " + currentTool.GetButtonText();
        }
        else
            ToolInfo.text = "No Tool selected";
    }

    public void UnSelect()
    {
        if (currentTool == null)
            return;
        currentTool.OnUnSelect();
        currentTool = null; 
    }

    public void Select(string toolName)
    {
        UnSelect();
        currentTool = tools.First(t => t.ToolName.Equals(toolName));
        currentTool.OnSelect();
    }
    public void Select()
    {
        UnSelect();
        currentTool = tools[selectedToolIndex];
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
            var g = Instantiate(togglePrefab, toolsToggleGroup.transform);
            var m = tools[i];
            g.GetComponentInChildren<TMP_Text>().text = m.ToolName;
            var index = i;
            g.GetComponent<Toggle>().group = toolsToggleGroup;
            g.GetComponent<Toggle>().onValueChanged.AddListener((bool value) =>
            {
                if (value)
                    selectedToolIndex = index;
                else
                    selectedToolIndex = -1;
            });
        }
    }

    public void Awake()
    {
        UpdateTools();
        AbortButton.onClick.AddListener(UnSelect);
        SelectButton.onClick.AddListener(Select);
    }
}
