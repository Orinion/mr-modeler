using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MoveSelectionTool : ToolInterface
{
    public override string ToolName => "Move Select";

    SelectionController controller;

    [SerializeField]
    GameObject controllerPos;
    MoveController moveController;

    // Called when the Tool is selected
    public override void OnSelect()
    {
        controller = FindObjectOfType<SelectionController>();
        moveController = FindObjectOfType<MoveController>();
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
            moveController.StartTracking(controllerPos.transform);
        }
        if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger))
        {
            moveController.StopTracking();
        }
    }

    public override string GetInfoText()
    {
        return "Moving: " + controller.SelectionCount + " T:" + moveController.isTracking;
    }
}
