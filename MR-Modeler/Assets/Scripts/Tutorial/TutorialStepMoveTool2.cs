using UnityEngine;

public class TutorialStepMoveTool2 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.08f, 0.238f, 0.09f);
    bool hadSelected;
    public override string GetText()
    {
        if (ToolController.instance.currentTool is not MoveSelectionTool)
            return "Select the Move Tool.";

        return "Select the \"Edge\" selection mode at the top, to change the target of the Tool. " +
            "Next Press Trigger to select an Edge and a second time to end the movement.";
    }
    private void OnEnable()
    {
        hadSelected = false;
    }

    public override bool IsCompleted()
    {
        var t = ToolController.instance.currentTool as MoveSelectionTool;
        if (t == null) return false;
        hadSelected |= SelectionController.Instance.SelectedEdges.Count > 0;
        return hadSelected && SelectionController.Instance.SelectedEdges.Count == 0;
    }
}
