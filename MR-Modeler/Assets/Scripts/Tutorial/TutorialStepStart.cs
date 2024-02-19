using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepStart : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector3(0f, 0.156f, -0.01f);
    public override string GetText()
    {
        return "Welcome to the tutorial! " +
            "In the following, you will learn how to use the software. " +
            "If you ever wish to end the tutorial or look up the controlls, " +
            "open the \"Tutorial\" menu.";
    }
}
