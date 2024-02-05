using UnityEngine;

public class DeleteSelectedTool : ToolInterface
{
    public override string ToolName => "Delete";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces};
   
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
            UndoController.instance.SaveCopy();
            // Delete all selected
            if (model == null) return;
            foreach (var v in selectionC.SelectedVertecies)
                model.RemoveVertex(v);
            foreach (var e in selectionC.SelectedEdges)
                model.RemoveEdge(e);
            foreach (var t in selectionC.SelectedTriangles)
                model.RemoveTriangle(t);
            foreach (var f in selectionC.SelectedFaces)
                model.faces.Remove(f);

            modelC.SendModelToFilter();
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
            UndoController.instance.SaveCopy();
            // Apply to previewed closest object
            switch (selectionC.selectionMode)
            {
                case SelectionMode.Vertecies:
                    model.RemoveVertex(selectionC.GetClosestVertex(pos));
                    break;
                case SelectionMode.Edges:
                    var edge = selectionC.GetClosestEdge(pos);
                    model.RemoveEdge(edge);
                    break;
                case SelectionMode.Triangles:
                    model.RemoveTriangle(selectionC.GetClosestTriangle(pos));
                    break;
                case SelectionMode.Faces:
                    var f = selectionC.GetClosestFace(pos);
                    model.RemoveFace(f);
                    break;
            }

            // clean up
            Destroy(closestPreview);
            closestPreview = null;
            modelC.SendModelToFilter();
            selectionC.ClearDeleted();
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

    public override string GetDescription()
    {
        return "This tool can remove parts of the object. The tool delete all parts choosen by the select tool, " +
            "or simply the closest Vertecy/Edge/Triangle/Face.";
    }
}
