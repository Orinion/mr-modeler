public class DeleteSelectedTool : SelectToolInterface
{
    public override string ToolName => "Delete";
    public override SelectionMode[] SupportedModes => new SelectionMode[]{
        SelectionMode.Vertecies, SelectionMode.Edges, SelectionMode.Triangles, SelectionMode.Faces};
   
    public override string GetInfoText()
    {
        return "Delete selected " + selectionC.selectionMode.ToString();
    }
    
    public override string GetDescription()
    {
        return "This tool deletes all parts selected using the single, multiple or box selection.";
    }

    protected override void OnSelected()
    {
        if (selectionC.SelectionCount == 0)
        {
            PopupMenu.SetMessege("Nothing selected to delete", PopupMenu.MessageType.Info);
            return;
        }
        UndoController.instance.SaveCopy();
        // Apply to previewed closest object
        switch (selectionC.selectionMode)
        {
            case SelectionMode.Vertecies:
                foreach(Vertex v in selectionC.SelectedVertecies)
                    model.RemoveVertex(v);
                break;
            case SelectionMode.Edges:
                foreach (Edge edge in selectionC.SelectedEdges)
                    model.RemoveEdge(edge);
                break;
            case SelectionMode.Triangles:
                foreach (Triangle t in selectionC.SelectedTriangles)
                    model.RemoveTriangle(t);
                break;
            case SelectionMode.Faces:
                foreach (Face face in selectionC.SelectedFaces)
                    model.RemoveFace(face);
                break;
        }
        AudioHelper.PlayPress();
        // clean up
        modelC.UpdateMesh();
        selectionC.Clear();
    }
}
