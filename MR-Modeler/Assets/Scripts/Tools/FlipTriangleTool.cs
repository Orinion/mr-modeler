using System.Linq;
using UnityEditor;

public class FlipTriangleTool : SelectToolInterface
{
    public override string ToolName => "Flip";

    public override SelectionMode[] SupportedModes => new SelectionMode[] { SelectionMode.Triangles, SelectionMode.Faces};

    public override TargetMode[] SupportedTargets => new[] { TargetMode.Single, TargetMode.Multiple };

    public override string GetButtonText()
    {
        if(isSelecting)
            return "Select: (Trigger), Cancel: (A)";

        return "Select: (Trigger)";
    }
    public override string GetInfoText()
    {
        return "Flip " + selectionC.selectionMode.ToString();
    }

    public override string GetDescription()
    {
        return "This tool can flip the orientation of a triangle or face. " +
            "This is needed when the surface is on the wrong side. " +
            "Hold to select release to flip.";
    }

    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.One) && isSelecting)
        {
            isSelecting = false;

            PopupMenu.SetMessege("Canceled", PopupMenu.MessageType.Info);
            AudioHelper.PlayStop();
            ClearPreview();
            return;
        }
        base.OnUpdate();
    }

    bool tryFlipTs(Triangle[] ts)
    {
        foreach(Triangle t in ts)
            model.RemoveTriangle(t);
        foreach (Triangle t in ts)
            if (model.AddTriangle(t.v1, t.v3, t.v2) == null)
                return false;
        return true;
    }

    protected override void OnSelected()
    {
        if(selectionC.SelectionCount == 0)
        {
            PopupMenu.SetMessege("No Triangles selected");
            return;
        }
        UndoController.instance.SaveCopy();        
        var TsToFlip = selectionC.SelectedTriangles.Concat(selectionC.SelectedFaces.SelectMany(f => f.triangles)).Distinct().ToArray();
        if(!tryFlipTs(TsToFlip))
        {
            PopupMenu.SetMessege("Flip not possible: conflicting Triangles");
            UndoController.instance.LoadCopy();
            return;
        }
        AudioHelper.PlayPress();
        selectionC.Clear();
        modelC.UpdateMesh();
    }
}
