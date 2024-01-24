using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MeasureDistanceTool : ToolInterface
{
    public override string ToolName => "Distance";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{ SelectionMode.Vertecies, SelectionMode.Edges};

    private SelectionController selectionC => FindObjectOfType<SelectionController>();
    private Vector3 pos => attatchToClosest ? selectionC.GetClosestGlobalVector(hand.triggerPos) : hand.triggerPos;
    private float zoom => ModelController.Instance.Zoom;
    private bool attatchToClosest = false;
    private GameObject startPreview;

    private float last_distance = 0;

    [SerializeField]
    Material lineMaterial;
    private LineRenderer lineRenderer;
    // Called when the Tool is selected
    public override void OnSelect()
    {
        var lr = new GameObject("LineRenderer - AddTool");
        lr.transform.parent = transform;
        lineRenderer = lr.AddComponent<LineRenderer>();
        lineRenderer.widthMultiplier = 0.02f;
        lineRenderer.material = lineMaterial;
        lineRenderer.enabled = false;
        lineRenderer.loop = false;
        lineRenderer.positionCount = 2;
    }


    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if (startPreview)
        {
            Destroy(startPreview);
            startPreview = null;
        }
        Destroy(lineRenderer.gameObject);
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
            last_distance = Vector3.Distance(startPreview.transform.position, pos) * zoom;
            lineRenderer.SetPosition(1, pos);
            if (hand.TriggerUp)
            {               
                // Cleanup
                Destroy(startPreview);
                startPreview = null; 
                lineRenderer.enabled = false;
            }
        }
        else if (hand.TriggerDown)
        {
            //Start preview
            startPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            startPreview.transform.position = pos;
            lineRenderer.SetPosition(0, pos);
            lineRenderer.SetPosition(1, pos);
            lineRenderer.enabled = true;
        }
    }

    public override string GetInfoText()
    {

        bool cm = last_distance < 1f;
        var distance = cm ? last_distance * 100 : last_distance;
        var format = distance >= 10f ? "{0:N1}" : distance >= 1.5f ? "{0:N2}" : "{0:N3}";
        return "Distance: " + string.Format(format, distance) + (cm ? "cm" : "m") + "\n"
            + "Attatch: " + attatchToClosest;
    }

    public override string GetButtonText()
    {
        return "Toggle Attatch: (A), Measure: (Trigger)";
    }
}
