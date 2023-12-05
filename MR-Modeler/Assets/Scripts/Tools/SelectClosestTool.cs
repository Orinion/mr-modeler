public class SelectClosestTool : ToolInterface
{

    public override string ToolName => "Select Closest";

    SelectionController controller;

    // Called when the Tool is selected
    public override void OnSelect()
    {
        controller = FindObjectOfType<SelectionController>();
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            controller.SelectClosest(OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand));
        }
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            controller.selectionMode = (SelectionMode)(((int)controller.selectionMode + 1) % (int)SelectionMode.NONE);
        }
        if (OVRInput.GetDown(OVRInput.Button.Two))
        {
            controller.Clear();
        }
    }

    public override string GetInfoText()
    {
        return "Select Mode(A):" + controller.selectionMode.ToString() + " Clear(B), Selected:" + controller.SelectionCount;
    }

}