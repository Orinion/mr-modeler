using UnityEngine;

public class TutorialStepUndo : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.0856f, 0.127f, 0.01f);

    public override string GetText()
    {
        return "If you want to undo something, simply press the \"undo\" Button! " +
            "Press it until the cube is whole again.";
    }

    public override bool IsCompleted()
    {
        if (ModelController.Instance.SelectedModel == null) return false;
        return ModelController.Instance.SelectedModel.edges.Length == 18;
    }
}
