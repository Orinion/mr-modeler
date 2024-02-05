using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepSelectTools : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f,0.09f);
    public override string GetText()
    {
        return "Now lets start on creating the actual 3D model! " +
            "Different tools are available in the \"Tools\" menu. " +
            "Select it to see the available tools!";
    }

    public override bool IsCompleted()
    {
        return HeaderController.instance.ToolMenuCanvas.activeSelf;
    }
}
