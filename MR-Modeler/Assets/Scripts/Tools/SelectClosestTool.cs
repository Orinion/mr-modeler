using UnityEngine;

public class SelectClosestTool : ToolInterface
{

    public override string ToolName => "Select Tool";

    SelectionController controller;

    Vector3 rhand => OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand);
    private GameObject closestPreview;

    private bool boxSelect = false;

    [SerializeField]
    GameObject boxSelectPrefab;
    Vector3 box_start = Vector3.zero;
    GameObject box_preview;
    // Called when the Tool is selected
    public override void OnSelect()
    {
        controller = FindObjectOfType<SelectionController>();
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if (closestPreview)
        {
            Destroy(closestPreview);
            closestPreview = null;
        }
        if (box_preview)
        {
            Destroy(box_preview);
            box_preview = null;
        }
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if(boxSelect) {
            // Box Select
            if (box_preview)
            {
                var hand = rhand;
                var posMin = Vector3.Min(box_start, hand);
                var posMax = Vector3.Max(box_start, hand);
                box_preview.transform.position = posMin;
                box_preview.transform.localScale = posMax - posMin;
                if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
                {
                    controller.SelectBox(posMin, posMax);
                    Destroy(box_preview);
                    box_preview = null;
                }
            }
            else
            {
                if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
                {
                    box_start = rhand;
                    box_preview = Instantiate(boxSelectPrefab, transform);
                }
            }
        }
        else
        { 
            // Select Closest
            
            if(closestPreview != null)
            {
                closestPreview.transform.position = controller.GetClosestGlobalVector(rhand); 
                if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
                {
                    controller.SelectClosest(closestPreview.transform.position);
                    Destroy(closestPreview);
                    closestPreview = null;
                }
            }
            else
            {
                if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
                {
                    closestPreview = Instantiate(controller.VertexHighlightPrefab, transform);
                }
            }
        }
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            boxSelect = !boxSelect;
        }
        if (OVRInput.GetDown(OVRInput.Button.Two))
        {
            controller.Clear();
        }
    }

    public override string GetInfoText()
    {
        if(boxSelect)
            return "Select Box :" + controller.SelectionCount;
        return "Select Closest :" + controller.SelectionCount;
    }
    public override string GetButtonText()
    {
        return "Clear: (B), Select: (Trigger), Switch Mode: (A)" ;
    }
}