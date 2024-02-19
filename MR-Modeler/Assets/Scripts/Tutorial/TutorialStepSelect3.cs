using UnityEngine;

public class TutorialStepSelect3 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.08f, 0.238f, 0.09f);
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
