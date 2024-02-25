using UnityEngine;

public class TutorialStepStart : TextTutorialStep
{
    public override Vector3 GetPosition() => new(0f, 0.08f, -0.025f);
    public override string GetText()
    {
        return "Welcome to the tutorial! " +
            "In the following, you will learn how to use this application. " +
            "If you ever wish to end the tutorial or look up the controlls, " +
            "open the \"Tutorial\" menu.";
    }
}
