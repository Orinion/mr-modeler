using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ToolController : MonoBehaviour
{
    [SerializeField]
    ToolInterface[] tools;

    public ToolInterface currentTool;
      

    // Update is called once per frame
    void Update()
    {
        if(currentTool != null)
        {
            currentTool.OnUpdate();
        }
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
        currentTool = tools.First(t => t.name.Equals(toolName));
        currentTool.OnSelect();
    }
}
