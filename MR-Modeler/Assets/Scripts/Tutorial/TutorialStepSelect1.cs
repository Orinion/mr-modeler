using UnityEngine;

public class TutorialStepSelect1 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.224f, 0.1163f);
    public override string GetText()
    {
        return "The most versataile tool is the \"Select\" Tool. " +
            "With this tool, you can select the parts of the model you want to modify. " +
            "Then using a different tool modify specifically these parts. " +
            "Select the \"Select\" Tool";
    }

    public override float CompletedPercentage()
    {
        var t = ToolController.instance.currentTool;
        return t && t.ToolName.Equals("Select") ? 1f : 0f;
    }

}
