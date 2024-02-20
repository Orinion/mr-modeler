using UnityEngine;

public class TutorialStepMoveTool1 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.223f, 0.0965f);
    public override string GetText()
    {
        return "Let's start modifying the shape of the cube. " +
            "Select the \"Move\" Tool on the left side of the Tool menu";
    }


    public override bool IsCompleted()
    {
        var t = ToolController.instance.currentTool;
        return t != null && t is MoveSelectionTool;
    }
}
