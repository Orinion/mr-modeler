using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveModelTool : ToolInterface
{
    public override string ToolName => "Move Object";

    private Model model;
    [SerializeField]
    GameObject controllerPos;

    bool isMoving = false;
    Vector3 lastPos = Vector3.zero;
    // Called when the Tool is selected
    public override void OnSelect()
    {
        model = FindFirstObjectByType<ModelController>().SelectedModel;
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
            lastPos = controllerPos.transform.position;
            isMoving = true;
        }
        if(isMoving)
        {
            var diff = controllerPos.transform.position - lastPos;
            if (diff != Vector3.zero)
                Debug.Log(diff);
            model.transform.position += diff;
            lastPos = controllerPos.transform.position;
        }
        if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger))
        {
            isMoving = false;
        }
    }

    public override string GetInfoText()
    {
        return "Moving: " + isMoving.ToString() + " M:" + (model != null ? model.ModelName : "");
    }
}
