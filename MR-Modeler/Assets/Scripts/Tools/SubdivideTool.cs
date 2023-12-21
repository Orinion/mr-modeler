using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SubdivideTool : ToolInterface
{
    public override string ToolName => "Divide Tool";

    private ModelController controller => FindObjectOfType<ModelController>();
    private SelectionController selectionC => FindObjectOfType<SelectionController>();
    private Model model => controller.SelectedModel;
    private Vector3 handR => OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand);

    private GameObject closestPreview;

    // Called when the Tool is selected
    public override void OnSelect()
    {

    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        if(closestPreview)
        {
            Destroy(closestPreview);
            closestPreview = null;
        }
    }


    public void Subdivide(Triangle t)
    {
        var n = model.AddVertex(t.Center);

        model.AddTriangle(new Vertex[] { t.v1, t.v2, n });
        model.AddTriangle(new Vertex[] { t.v2, t.v3, n });
        model.AddTriangle(new Vertex[] { t.v3, t.v1, n });

        model.RemoveTriangle(t);
    }

    public void Subdivide(Edge e)
    {
        var n = model.AddVertex(e.Center);
        var r = e.GetRight(e.Start).Vertecies.First(v => v != e.Start && v != e.End);
        var l = e.GetRight(e.End).Vertecies.First(v => v != e.Start && v != e.End);

        model.RemoveTriangle(e.GetRight(e.Start));
        model.RemoveTriangle(e.GetRight(e.End));

        model.AddTriangle(new Vertex[] {e.Start, n, r});
        model.AddTriangle(new Vertex[] {n, e.End, r });

        model.AddTriangle(new Vertex[] { e.Start, l, n });
        model.AddTriangle(new Vertex[] { n, l,  e.End});
    }

    // Update is called once per frame
    public override void OnUpdate()
    {

        if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            //Start preview
            closestPreview = Instantiate(selectionC.VertexHighlightPrefab, transform);
        }
        if(closestPreview != null)
        {
            // Update preview position
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Vertecies:
                    break;
                case SelectionMode.Edges:
                case SelectionMode.Triangles:
                    closestPreview.transform.position = selectionC.GetClosestGlobalVector(handR);
                    break;
                case SelectionMode.Faces:
                    break;
            }
        }
        if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
        {
            // Add to model
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Vertecies:
                    break;
                case SelectionMode.Edges:
                    Subdivide(selectionC.GetClosestEdge(handR));
                    break;
                case SelectionMode.Triangles:
                    Subdivide(selectionC.GetClosestTriangle(handR));
                    break;
                case SelectionMode.Faces:
                    break;
            }
            // Cleanup
            Destroy(closestPreview);
            closestPreview = null;
            controller.SendModelToFilter();
        }
    }

    public override string GetInfoText()
    {
        if(selectionC.selectionMode != SelectionMode.Triangles && selectionC.selectionMode != SelectionMode.Edges)
            return "Only Edges/Triangles supported";
        return "Subdivide";
    }
    public override string GetButtonText()
    {
        return "Closest: (Grip)";
    }
}
