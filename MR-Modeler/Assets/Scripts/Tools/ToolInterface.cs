using Oculus.Interaction;
using UnityEngine;
/**
* Abstract class for each tool to have a streamlined interface 
**/
public abstract class ToolInterface : MonoBehaviour
{
    public abstract string ToolName { get; }
    public abstract SelectionMode[] SupportedModes { get; }
    protected HandPosition hand => HandPosition.Instance;
    protected Vector3 handR => hand.rPos;
    protected Vector3 handL => hand.lPos;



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
