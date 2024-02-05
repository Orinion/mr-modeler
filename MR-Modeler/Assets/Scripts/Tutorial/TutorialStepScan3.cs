using UnityEngine;

public class TutorialStepScan3 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(0.014f, 0.0956f, - 0.01f);

    public override string GetText()
    {
        return "Finally, lets combine the two scans into one model. " +
            "Open the \"Models\" menu.";
    }

    public override bool IsCompleted()
    {
        var modelC = HeaderController.instance.ObjectMenuCanvas;
        return modelC.activeSelf;
    }
}
