using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MeasureDistanceTool : ToolInterface
{
    public override string ToolName => "Distance Tool";

    private SelectionController selectionC => FindObjectOfType<SelectionController>();
    private Vector3 handR => OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand);
    private Vector3 pos => attatchToClosest ? selectionC.GetClosestGlobalVector(handR) : handR;
    private bool attatchToClosest = false;
    private GameObject startPreview;

    private float last_distance = 0;
    // Called when the Tool is selected
    public override void OnSelect()
    {
       
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if (startPreview)
        {
            Destroy(startPreview);
            startPreview = null;
        }
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            attatchToClosest = !attatchToClosest;
        }
               
        if(startPreview != null)
        {
            // Update preview position
            last_distance = (startPreview.transform.position - pos).sqrMagnitude;
            if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
            {               
                // Cleanup
                Destroy(startPreview);
                startPreview = null;
            }
        }
        else if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            //Start preview
            startPreview = Instantiate(selectionC.VertexHighlightPrefab, transform);
            startPreview.transform.position = pos;
        }

    }

    public override string GetInfoText()
    {
        return "Measured Disntance: " + last_distance;
    }
    public override string GetButtonText()
    {
        return "Toggle Attatch: (A), Measure: (Grip)";
    }
}
