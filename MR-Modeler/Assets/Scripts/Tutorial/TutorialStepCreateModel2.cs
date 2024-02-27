using UnityEngine;

public class TutorialStepCreateModel2 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f,0.09f);
    public override string GetText()
    {
        if (!HeaderController.instance.ObjectMenuCanvas.activeSelf)
            return "Select the \"Models\" menu (at the bottom).";
        return "Models are separate virtual objects. " +
            "They can be saved, loaded and combined. " +
            "You can lock them to prevent modifications, or hide them.";
    }

    public override float CompletedPercentage() => HeaderController.instance.ObjectMenuCanvas.activeSelf ? 1f : 0f;
}
