using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteSelectedTool : ToolInterface
{
    public override string ToolName => "Delete";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces};

    private ModelController controller => FindObjectOfType<ModelController>();
    private SelectionController selectionC => FindObjectOfType<SelectionController>();
   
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

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            // Delete all selected
            if (controller.SelectedModel == null) return;
            foreach (var v in selectionC.SelectedVertecies)
                controller.SelectedModel.RemoveVertex(v);
            foreach (var t in selectionC.SelectedTriangles)
                controller.SelectedModel.RemoveTriangle(t);
            foreach (var f in selectionC.SelectedFaces)
                controller.SelectedModel.faces.Remove(f);

            controller.SendModelToFilter();
            selectionC.Clear();
        }

        if (hand.TriggerDown)
        {
            //Start preview
            closestPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
        }
        var pos = hand.triggerPos;
        if(closestPreview != null)
        {
            // update preview
            closestPreview.transform.position = selectionC.GetClosestGlobalVector(pos);
        }
        if (hand.TriggerUp)
        {
            // Apply to previewed closest object
            switch(selectionC.selectionMode)
            {
                case SelectionMode.Vertecies:
                    controller.SelectedModel.RemoveVertex(selectionC.GetClosestVertex(pos));
                    break;
                case SelectionMode.Edges:
                    var edge = selectionC.GetClosestEdge(pos);
                    controller.SelectedModel.RemoveTriangle(edge.GetRight(edge.Start));
                    controller.SelectedModel.RemoveTriangle(edge.GetRight(edge.End));
                    break;
                case SelectionMode.Triangles:
                    controller.SelectedModel.RemoveTriangle(selectionC.GetClosestTriangle(pos));
                    break;
                case SelectionMode.Faces:
                    controller.SelectedModel.faces.Remove(selectionC.GetClosestFace(pos));
                    break;
            }

            // clean up
            Destroy(closestPreview);
            closestPreview = null;
            controller.SendModelToFilter();
        }
    }

    public override string GetInfoText()
    {
        return "Delete Selection or closest";
    }
    public override string GetButtonText()
    {
        return "Delete Selected: A, Delete Closest: (Trigger)";
    }
}
