using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SubdivideTool : ToolInterface
{
    public override string ToolName => "Divide";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Edges, SelectionMode.Triangles};

    private ModelController controller => FindObjectOfType<ModelController>();
    private SelectionController selectionC => FindObjectOfType<SelectionController>();
    private Model model => model;
 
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
        if (t == null) return;
        var n = model.AddVertex(t.Center);

        model.AddTriangle(new Vertex[] { t.v1, t.v2, n });
        model.AddTriangle(new Vertex[] { t.v2, t.v3, n });
        model.AddTriangle(new Vertex[] { t.v3, t.v1, n });

        model.RemoveTriangle(t);
    }

    public void Subdivide(Edge e)
    {
        if(e== null) return;
        var n = model.AddVertex(e.Center);
        Triangle t1 = e.GetRight(e.Start), t2 = e.GetRight(e.Start);

        if(t1 != null)
        {
            var r = t1.Vertecies.First(v => v != e.Start && v != e.End);
            model.RemoveTriangle(t1);
            model.AddTriangle(new Vertex[] {e.Start, n, r});
            model.AddTriangle(new Vertex[] {n, e.End, r });
        }
        if(t2!= null)
        {
            var l = t2.Vertecies.First(v => v != e.Start && v != e.End);
            model.RemoveTriangle(t2);
            model.AddTriangle(new Vertex[] { e.Start, l, n });
            model.AddTriangle(new Vertex[] { n, l,  e.End});
        }
    }

    // Update is called once per frame
    public override void OnUpdate()
    {

        if (hand.TriggerDown)
        {
            //Start preview
            closestPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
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
                    closestPreview.transform.position = selectionC.GetClosestGlobalVector(hand.triggerPos);
                    break;
                case SelectionMode.Faces:
                    break;
            }
        }
        if (hand.TriggerUp)
        {

            // Add to model
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Vertecies:
                    break;
                case SelectionMode.Edges:
                    Subdivide(selectionC.GetClosestEdge(hand.triggerPos));
                    break;
                case SelectionMode.Triangles:
                    Subdivide(selectionC.GetClosestTriangle(hand.triggerPos));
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
        return "Closest: (Trigger)";
    }
}
