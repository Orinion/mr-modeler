using UnityEngine;

public class TutorialStepSelect3 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(0.0393f, 0.1163f);
    public override string GetText()
    {
        return "Next clear the selection by pressing the \"Clear\" button on the right, " +
            "or pressing the B buton on the controller.";
    }

    public override bool IsCompleted()
    {
        return SelectionController.Instance.SelectedEdges.Count == 0;
    }
}
