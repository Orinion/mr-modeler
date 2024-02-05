using UnityEngine;

public class TutorialStepScan1 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(0.1483f, 0.095f, -0.01f);

    public override string GetText()
    {
        return "One benefit of MR is seeing your model in the real world. " +
            "But you can also bring real objects into the virtual world by using the \"Scan\" tool. " +
            "Select the tool in the \"Tools\" menu (also don't forget the radial menu)";
    }

    public override bool IsCompleted()
    {
        var toolC = HeaderController.instance.ToolMenuCanvas;
        return toolC.activeSelf && ToolController.instance.currentTool is ScanTool;
    }
}
