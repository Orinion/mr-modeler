using UnityEngine;

public class TutorialStepMR2 : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1348f, 0.0956f);

    public override string GetText()
    {
        return "By default, only Edges on the border of Faces are shown. " +
            "Click on the \"Show All Edges\" Button " +
            "to visualize the inner Triangles that make up the Faces";
    }

    public override bool IsCompleted()
    {
        return !ModelController.Instance.DrawOnlyBorder;
    }
}
