using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepSelectTools : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f,0.09f);
    public override string GetText()
    {
        return "Different tools to modify the selected model are available in the \"Tools\" menu. " +
            "Open it.";
    }

    public override bool IsCompleted()
    {
        return HeaderController.instance.ToolMenuCanvas.activeSelf;
    }
}
