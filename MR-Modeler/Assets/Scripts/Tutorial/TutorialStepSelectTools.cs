using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepSelectTools : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f,0.09f);
    public override string GetText()
    {
        return "Now lets start on modifying the model! " +
            "Different tools for this are available in the \"Tools\" menu. " +
            "Select it to see them.";
    }

    public override bool IsCompleted()
    {
        return HeaderController.instance.ToolMenuCanvas.activeSelf;
    }
}
