using System.Linq;
using UnityEngine;

public class TutorialStepScan2 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.2211f, 0.0956f);

    public override string GetText()
    {
        if (ToolController.instance.currentTool is not ScanTool)
            return "Select the Scan Tool.";
        return "To create a better scan of the object, scan it from two sides. " +
            "The scan is performed when you release the trigger (index finger) button.";
    }

    public override bool IsCompleted()
    {
        var c = ModelController.Instance.models.Where(m => m.ModelName.Contains("Scan")).Count();
        return c >= 2;
    }
}
