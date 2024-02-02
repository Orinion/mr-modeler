using UnityEngine;

public class SelectClosestTool : ToolInterface
{

    public override string ToolName => "Select";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces, SelectionMode.All};

    SelectionController controller;

    private GameObject closestPreview;

    private bool boxSelect = false;

    BoxPreviewHeper box_preview;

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
                box_preview.UpdatePreview(hand.triggerPos);

                if (hand.TriggerUp)
                {
                    controller.SelectBox(box_preview.pos1, box_preview.pos2);
                    Destroy(box_preview);
                    box_preview = null;
                }
            }
            else
            {
                if (hand.TriggerDown)
                {
                    box_preview = Instantiate(PrefabHelper.prefabs.box_prefab, transform).GetComponent<BoxPreviewHeper>();
                    box_preview.StartPreview(hand.triggerPos);
                }
            }
        }
        else
        { 
            // Select Closest            
            if(closestPreview != null)
            {
                closestPreview.transform.position = controller.GetClosestGlobalVector(hand.triggerPos); 
                if (hand.TriggerUp)
                {
                    controller.SelectClosest(closestPreview.transform.position);
                    Destroy(closestPreview);
                    closestPreview = null;
                }
            }
            else
            {
                if (hand.TriggerDown)
                {
                    closestPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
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
            return "Box Select";
        return "Select Closest ";
    }

    public override string GetButtonText()
    {
        var b = boxSelect ? "Closest" : "Box";
        return "Clear: (B), Select: (Trigger), "+b+": (A)" ;
    }

    public override string GetDescription()
    {
        return "This tool is used to select parts of the object. " +
            "This can be done by drawing a box, or selecting the closest based on the selection mode.";
    }
}