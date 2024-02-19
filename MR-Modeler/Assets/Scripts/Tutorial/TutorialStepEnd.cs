using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepEnd : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.08f, 0.238f, 0.09f);
    public override string GetText()
    {
        return "Congratulations! You have sucesfully finished the Tutorial. " +
            "We hope this was helpful in learning the software!";
    }
    public override string GetButtonText() => "End";
}
