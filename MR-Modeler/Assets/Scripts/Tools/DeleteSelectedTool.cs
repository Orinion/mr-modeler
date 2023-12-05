using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteSelectedTool : ToolInterface
{
    public override string ToolName => "Delete Selected";

    private ModelController controller => FindObjectOfType<ModelController>();
    // Called when the Tool is selected
    public override void OnSelect()
    {
        if (controller.SelectedModel == null) return;
        var selectionC = FindObjectOfType<SelectionController>();
        foreach (var v in selectionC.SelectedVertecies)
            controller.SelectedModel.RemoveVertex(v);
        foreach (var t in selectionC.SelectedTriangles)
            controller.SelectedModel.RemoveTriangle(t);
        foreach (var f in selectionC.SelectedFaces)
            controller.SelectedModel.faces.Remove(f);

        controller.SendModelToFilter();
        selectionC.Clear();
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {

    }

    // Update is called once per frame
    public override void OnUpdate()
    {

    }

    public override string GetInfoText()
    {
        return "Deleted Selection.";
    }

}
