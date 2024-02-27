using UnityEngine;

public class TutorialStepDelete : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.08f, 0.238f, 0.09f);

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
