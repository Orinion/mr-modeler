using UnityEngine;
using UnityEngine.UI;
/**
* Abstract class for each tool to have a streamlined interface 
**/
public abstract class ToolInterface : MonoBehaviour
{
    [SerializeField]
    public Sprite icon;
    protected ModelController modelC => ModelController.Instance;
    protected SelectionController selectionC => SelectionController.Instance;
    protected Model model => modelC.SelectedModel;
    public abstract string ToolName { get; }
    public abstract SelectionMode[] SupportedModes { get; }
    public virtual TargetMode[] SupportedTargets => new[] { TargetMode.Single };

    protected HandPosition hand => HandPosition.Instance;
    protected Vector3 handR => hand.rPos;
    protected Vector3 handL => hand.lPos;



    // Called when the Tool is selected
    public virtual void OnSelect() { }

    // Called when the Tool is unselected
    public virtual void OnUnSelect() { }

    // Update is called once per frame
    public virtual void OnUpdate() { }

    // Returns info abut the current state of the tool
    public virtual string GetInfoText() { 
        return "No Info";
    }

    // Returns general description of the tools functionality
    public abstract string GetDescription();

    // Returns buttons currently used by tool and their functionality
    public virtual string GetButtonText()
    {
        return "No Buttons";
    }

    public virtual bool RequiresModel() => true;
    public virtual bool BlockGrab() => false;

    public bool CanSelect() => !RequiresModel() || (model != null && model.CanBeModified);
}
