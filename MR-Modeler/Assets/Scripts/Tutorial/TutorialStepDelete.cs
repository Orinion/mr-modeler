using UnityEngine;

public class TutorialStepDelete : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.12f, 0.12f, -0.01f);

    public override string GetText()
    {
        return "Now Delete atleast 4 Edges.";
    }

    public override bool IsCompleted()
    {
        if (ModelController.Instance.SelectedModel == null) return false;
        return ModelController.Instance.SelectedModel.edges.Length <= 14;
    }
}
