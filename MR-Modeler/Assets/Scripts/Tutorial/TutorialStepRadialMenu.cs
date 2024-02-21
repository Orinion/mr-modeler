using UnityEngine;

public class TutorialStepRadialMenu : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.12f, 0.12f, -0.01f);
    public override string GetText()
    {
        return "Next, let's select the \"Delete\" Tool. Instead of using the list, " +
            "you can use the radial menu to quickly switch to a tool. " +
            "Use the left thumb stick to select the \"Delete\" tool.";
    }

    public override bool IsCompleted()
    {
        var t = ToolController.instance.currentTool as DeleteSelectedTool;
        return t != null;
    }
}
