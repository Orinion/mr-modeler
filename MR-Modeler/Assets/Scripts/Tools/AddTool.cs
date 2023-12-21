using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AddTool : ToolInterface
{
    public override string ToolName => "Add Tool";

    private ModelController controller => FindObjectOfType<ModelController>();
    private SelectionController selectionC => FindObjectOfType<SelectionController>();
    private Model model => controller.SelectedModel;
    private Vector3 handR => OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand);

    private GameObject closestPreview;
    private LineRenderer lineRenderer;
    [SerializeField]
    Material lineMaterial;

    // Called when the Tool is selected
    public override void OnSelect()
    {
        var lr = new GameObject("LineRenderer - AddTool");
        lr.transform.parent = transform;
        lineRenderer = lr.AddComponent<LineRenderer>();
        lineRenderer.widthMultiplier = 0.01f;
        lineRenderer.material = lineMaterial;
        lineRenderer.enabled = false;
        lineRenderer.loop = true;
        lineRenderer.positionCount = 3;
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if (closestPreview)
        {
            Destroy(closestPreview);
            closestPreview = null;
        }
        Destroy(lineRenderer.gameObject);
    }

    private Vertex[] FindVsForTriangle()
    {
        var localP = model.transform.InverseTransformPoint(handR);
        // Get 3 closest vertecies to position
        return model.vertices.OrderBy(v => (v.position-localP).magnitude).Take(3).ToArray();
        // TODO: Check order
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
           // Add based on selection
        }

       
        if(closestPreview != null)
        {
            // Update preview position
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Vertecies:
                    closestPreview.transform.position = handR;
                    break;
                case SelectionMode.Triangles:
                    var vs = FindVsForTriangle();
                    var ps = vs.Select(v => model.transform.TransformPoint(v.position)).ToArray();
                    Debug.Log(vs.Length);
                    lineRenderer.SetPositions(vs.Select(v => model.transform.TransformPoint(v.position)).ToArray());
                    Debug.Log(lineRenderer.positionCount);
                    var p = (vs[0].position + vs[1].position + vs[2].position) / 3;
                    closestPreview.transform.position = model.transform.TransformPoint(p);
                    break;
                case SelectionMode.Faces:
                    break;
            }

            if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
            {
                // Add to model
                switch (selectionC.selectionMode)
                {
                    case SelectionMode.Vertecies:
                        var localP = model.transform.InverseTransformPoint(handR);
                        model.AddVertex(localP);
                        break;
                    case SelectionMode.Triangles:
                        var vs = FindVsForTriangle();
                        controller.SelectedModel.AddTriangle(vs);
                        break;
                    case SelectionMode.Faces:
                        break;
                }
                // Cleanup
                lineRenderer.enabled = false;
                Destroy(closestPreview);
                closestPreview = null;
                controller.SendModelToFilter();
            }
        }
        else if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            //Start preview
            closestPreview = Instantiate(selectionC.VertexHighlightPrefab, transform);
            closestPreview.transform.localScale *= 0.3f;
            lineRenderer.enabled = true;
        }

    }

    public override string GetInfoText()
    {
        if (selectionC.selectionMode != SelectionMode.Triangles && selectionC.selectionMode != SelectionMode.Vertecies)
            return "Only Vertex or Triangle supported";
        return "Add Vertex or Triangle";
    }
    public override string GetButtonText()
    {
        return "Add Closest: (Grip)";
    }
}
