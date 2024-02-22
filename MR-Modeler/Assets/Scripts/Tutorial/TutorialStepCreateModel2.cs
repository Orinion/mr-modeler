using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepCreateModel2 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f,0.09f);
    public override string GetText()
    {
        return "Models are separate virutal objects. " +
            "They can be saved, loaded and combined. " +
            "You can lock them to prevent modifications, or hide them.";
    }

}
