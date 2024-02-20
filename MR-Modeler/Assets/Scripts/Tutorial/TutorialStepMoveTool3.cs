using UnityEngine;

public class TutorialStepMoveTool3 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1368f, 0.156f);
    public override string GetText()
    {
        if (ToolController.instance.currentTool is not MoveSelectionTool)
            return "Select the Move Tool.";

        return "The Tool also has more settings like the movement type and alignment. " +
            "Change the movement to \"Relative\" and \"Aligned\" by pressing the correct buttons on your controller.";
    }

    public override bool IsCompleted()
    {
        var t = ToolController.instance.currentTool as MoveSelectionTool;
        if (t == null) return false;
        return t.GetInfoText().Contains("Relative") && t.GetInfoText().Contains("Aligned");
    }
}
