using UnityEngine;
/**
* Abstract class for each tool to have a streamlined interface 
**/
public abstract class ToolInterface : MonoBehaviour
{
    public abstract string ToolName { get; }

    // Called when the Tool is selected
    public virtual void OnSelect()
    {
        
    }

    // Called when the Tool is unselected
    public virtual void OnUnSelect()
    {

    }

    // Update is called once per frame
    public virtual void OnUpdate()
    {
        
    }

    public virtual string GetInfoText() { 
        return "No Info";
    }

    public virtual string GetButtonText()
    {
        return "No Buttons";
    }
}
