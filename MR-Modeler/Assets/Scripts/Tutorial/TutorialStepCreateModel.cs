using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepCreateModel : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f,0.09f);
    public override string GetText()
    {
        return "Your first step is to create a model. " +
            "Select the \"Models\" menu (at the bottom). " +
            "Then click \"New\" and make sure the \"Cube\" preset is selected. "
          + "When you click \"Add\", the model will apear at the other hand.";
    }

    public override bool IsCompleted()
    {
        return ModelController.Instance.SelectedModel != null && 
            ModelController.Instance.SelectedModel.vertices.Count == 8;
    }
}
