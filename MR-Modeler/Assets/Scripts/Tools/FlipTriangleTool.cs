using System.Linq;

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

    protected override void OnSelected()
    {
        if(selectionC.SelectionCount == 0)
        {
            PopupMenu.SetMessege("No Triangles selected");
            return;
        }

        UndoController.instance.SaveCopy();
        if (selectionC.SelectedTriangles.Count > 0) {
            UndoController.instance.SaveCopy();
            foreach (Triangle t in selectionC.SelectedTriangles)
                t.Flip();

            // fix faces
            foreach (Triangle t in selectionC.SelectedTriangles)
                foreach (var tn in t.face.triangles.ToArray())
                    model.CheckTriangleFace(tn);
        }

        if (selectionC.SelectedFaces.Count > 0)
        {
            UndoController.instance.SaveCopy();
            foreach (Face f in selectionC.SelectedFaces)
                foreach (Triangle t in f.triangles)
                    t.Flip();
        }
        AudioHelper.PlayPress();
        selectionC.Clear();
        modelC.UpdateMesh();
    }
}
