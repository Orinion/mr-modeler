using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ExtrudeTool : ToolInterface
{
    public override string ToolName => "Extrude Tool";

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
        if (closestPreview)
        {
            Destroy(closestPreview);
            closestPreview = null;
        }
    }

    public void Extrude(Triangle t)
    {
        float factor = 0.3f;
        var n = t.Normal * factor;
        // Duplicate Vs
        var v1 = model.AddVertex(t.v1.position + n);
        var v2 = model.AddVertex(t.v2.position + n);
        var v3 = model.AddVertex(t.v3.position + n);

        model.AddTriangle(new Vertex[] {v1,v2,v3});

        model.AddTriangle(new Vertex[] { t.v1, t.v2, v1 });
        model.AddTriangle(new Vertex[] { t.v2, v2, v1 });

        model.AddTriangle(new Vertex[] { t.v2, t.v3, v2 });
        model.AddTriangle(new Vertex[] { t.v3, v3, v2 });

        model.AddTriangle(new Vertex[] { t.v3, t.v1, v3 });
        model.AddTriangle(new Vertex[] { t.v1, v1, v3 });

        model.RemoveTriangle(t);

        controller.SendModelToFilter();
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
                case SelectionMode.Triangles:
                case SelectionMode.Faces:
                    closestPreview.transform.position = selectionC.GetClosestGlobalVector(handR);
                    break;
            }
        }
        if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
        {
            // Add to model
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Triangles:
                    Extrude(selectionC.GetClosestTriangle(handR));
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
        if (selectionC.selectionMode != SelectionMode.Triangles)
            return "Only Triangles supported";
        return "Extrude Closest Triangle";
    }
    public override string GetButtonText()
    {
        return "Closest: (Grip)";
    }
}
