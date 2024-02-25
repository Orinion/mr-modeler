using UnityEngine;

public class TutorialStepScan1 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.2211f, 0.0956f);

    public override string GetText()
    {
        if (!HeaderController.instance.ToolMenuCanvas.activeSelf)
            return "Select the \"Tools\" menu";
        return "You can scan real objects using the \"Scan\" tool. " +
            "Select it in the \"Tools\" menu. It is the last Tool in the list.";
    }

    public override bool IsCompleted()
    {
        var toolC = HeaderController.instance.ToolMenuCanvas;
        return toolC.activeSelf && ToolController.instance.currentTool is ScanTool;
    }
}
