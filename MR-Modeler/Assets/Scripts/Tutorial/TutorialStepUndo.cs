using UnityEngine;

public class TutorialStepUndo : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.0856f, 0.1163f);

    public override string GetText()
    {
        return "If you want to undo something, simply press the \"undo\" Button! " +
            "Press it until the cube is whole again.";
    }

    public override bool IsCompleted()
    {
        return ModelController.Instance.SelectedModel.edges.Length == 18;
    }
}
