using UnityEngine;

public class TutorialStepMoveTool3 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1368f, 0.156f);
    public override string GetText()
    {
        if (ToolController.instance.currentTool is not MoveSelectionTool)
            return "Select the Move Tool.";
        var t = ToolController.instance.currentTool as MoveSelectionTool;

        string settings = "";
        if(!t.GetInfoText().Contains("Relative"))
            settings = "\"Relative\" ";
        if(t.GetInfoText().Contains("Aligned"))
        {
            if (settings.Length > 0)
                settings += "and ";
            settings += "\"Aligned\" ";
        }
        return "Tools also have settings that can be changed with the controller buttons. " +
            "Change the movement to " + settings + "by pressing the correct buttons on your controller.";
    }

    public override bool IsCompleted()
    {
        var t = ToolController.instance.currentTool as MoveSelectionTool;
        if (t == null) return false;
        return t.GetInfoText().Contains("Relative") && t.GetInfoText().Contains("Aligned");
    }
}
