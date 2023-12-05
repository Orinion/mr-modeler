using UnityEngine;

public class BoxSelectionTool : ToolInterface
{
    public override string ToolName => "Box Select";

    SelectionController controller;

    Vector3 start;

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
            start = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand);
        }
        if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger))
        {
            var end = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand);
            controller.SelectBox(start, end);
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
        return "BoxSelect Mode(A):" + controller.selectionMode.ToString() + " Clear(B), Selected:" + controller.SelectionCount;
    }

}