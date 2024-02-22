using UnityEngine;

public class TutorialStepRadialMenu : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.12f, 0.12f, -0.01f);
    public override string GetText()
    {
        return "Use the left thumb stick to select the \"Delete\" tool using the radial menu.";
    }

    public override bool IsCompleted()
    {
        var t = ToolController.instance.currentTool as DeleteSelectedTool;
        return t != null;
    }
}
