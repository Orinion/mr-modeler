/**
 * Abstract class for each tool to have a streamlined interface 
 **/
public abstract class ToolInterface
{
    public string name;

    // Called when the Tool is selected
    public void OnSelect()
    {
        
    }

    // Called when the Tool is unselected
    public void OnUnSelect()
    {

    }

    // Update is called once per frame
    public void OnUpdate()
    {
        
    }

    public string GetInfoText() { 
        return "No Info";
    }
}
