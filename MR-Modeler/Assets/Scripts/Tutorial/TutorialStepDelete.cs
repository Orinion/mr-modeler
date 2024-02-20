using UnityEngine;

public class TutorialStepDelete : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.12f, 0.12f, -0.01f);

    public override string GetText()
    {
        if (ToolController.instance.currentTool is not DeleteSelectedTool)
            return "Select the \"Delete\" Tool.";
        return "Now Delete at least 4 Edges.";
    }

    public override bool IsCompleted()
    {
        if (ModelController.Instance.SelectedModel == null) return false;
        return ModelController.Instance.SelectedModel.edges.Length <= 14;
    }
}
