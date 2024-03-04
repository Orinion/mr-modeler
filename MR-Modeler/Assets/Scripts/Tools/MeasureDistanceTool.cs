using UnityEngine;

public class MeasureDistanceTool : ToolInterface
{
    public override string ToolName => "Distance";
    public override bool BlockGrab() => attatchToClosest && startPreview != null;
    public override SelectionMode[] SupportedModes => new SelectionMode[]{ SelectionMode.Vertecies, SelectionMode.Edges};

    private Vector3 pos => attatchToClosest ? selectionC.GetClosestGlobalVector(hand.triggerPos) : hand.triggerPos;
    private float zoom => ModelController.Instance.Zoom;
    private bool attatchToClosest = false;
    private GameObject startPreview;
    private GameObject endPreview;

    private float last_distance = 0;

    [SerializeField]
    private Material lineMaterial;
    private LineRenderer lineRenderer;
    // Called when the Tool is selected
    public override void OnSelect()
    {
        lineRenderer = PrefabHelper.CreateLineRenderer(transform, lineMaterial,
            positionCount: 2, enabled: false, widthMultiplier: 0.005f);
        last_distance = 0;
    }


    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if (startPreview)
            Destroy(startPreview);
        if (endPreview)
            Destroy(endPreview);
        
        Destroy(lineRenderer.gameObject);
        lineRenderer = null;
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (model == null || model.vertices.Count < 2)
            attatchToClosest = false;
        else if (OVRInput.GetDown(OVRInput.Button.One))
        {
            AudioHelper.PlayPoke();
            attatchToClosest = !attatchToClosest;
        }

        if (startPreview != null)
        {
            var p = pos;
            // Update preview position
            last_distance = Vector3.Distance(startPreview.transform.position, p) / zoom;
            lineRenderer.SetPosition(1, p);

            endPreview.transform.position = p;            

            if (hand.TriggerUp)
            {               
                // Cleanup
                Destroy(startPreview);
                startPreview = null;
                Destroy(endPreview);
                endPreview = null;
                lineRenderer.enabled = false;
                AudioHelper.PlayPress();
            }
        }
        else if (hand.TriggerDown)
        {
            //Start preview
            startPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            startPreview.transform.position = pos;
            lineRenderer.SetPosition(0, pos);
            lineRenderer.enabled = true;
            endPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
            AudioHelper.PlayPoke();
        }
    }

    public override string GetInfoText()
    {
        var distance = last_distance * 100;
        var format = distance >= 10f ? "{0:N1}" : distance >= 1.5f ? "{0:N2}" : "{0:N3}";
        return $"Distance: {string.Format(format, distance)}cm\n" +
            (attatchToClosest ? "Attatch " : "");
    }

    public override string GetButtonText()
    {
        return "Toggle Attatch: (A), Measure: (Trigger)";
    }

    public override bool RequiresModel() => false;

    public override string GetDescription()
    {
        return "This Tool can measure the size of parts of the object or the environment. " +
            "When attach is selected, the tool snaps to the closest part of the model.";
    }
}
