using System.Linq;

public class FlipTriangleTool : SelectToolInterface
{
    public override string ToolName => "Flip Triangle";

    public override SelectionMode[] SupportedModes => new SelectionMode[] { SelectionMode.Triangles };
       
    public override string GetButtonText()
    {
        return "Select: (Trigger)";
    }

    public override string GetDescription()
    {
        return "This tool can flip the orientation of a triangle. " +
            "This is needed when the surface is on the wrong side. " +
            "Select via \"Single\" or \"Box\" mode. " +
            "Hold to select release to flip.";
    }

    protected override void OnSelected()
    {
        if (selectionC.SelectedTriangles.Count == 0) return;

        UndoController.instance.SaveCopy();
        foreach (Triangle t in selectionC.SelectedTriangles)
            t.Flip();
        selectionC.Clear();
        modelC.SendModelToFilter();
    }
}
