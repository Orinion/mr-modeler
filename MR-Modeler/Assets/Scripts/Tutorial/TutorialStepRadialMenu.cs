using UnityEngine;

public class TutorialStepRadialMenu : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.09f, 0.1163f);
    public override string GetText()
    {
        return "Next lets select the Delete Tool. Instead of using the list, " +
            "you can use the radial menu to quickly switch to a tool. " +
            "Use the left thumb stick to select the \"Delete\" tool.";
    }

    public override bool IsCompleted()
    {
        var t = ToolController.instance.currentTool as DeleteSelectedTool;
        return t != null;
    }
}
