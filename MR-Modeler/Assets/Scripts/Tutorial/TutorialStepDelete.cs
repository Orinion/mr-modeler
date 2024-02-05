using UnityEngine;

public class TutorialStepDelete : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.0856f, 0.1163f);

    public override string GetText()
    {
        return "Now Delete the selected Edges using the A Button.";
    }

    public override bool IsCompleted()
    {
        if (ModelController.Instance.SelectedModel == null) return false;
        return SelectionController.Instance.SelectionCount == 0 && ModelController.Instance.SelectedModel.edges.Length <= 14;
    }
}
