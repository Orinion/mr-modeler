using UnityEngine;

public class TutorialStepMR : TutorialStep
{
    public override Vector3 GetPosition() => new Vector3(-0.128f, 0.0956f, -0.01f);

    public override string GetText()
    {
        return "At the moment, you are in a compleatly virtual reality. " +
            "However you can also bring your models into the real world! " +
            "Go to the \"MR\" menu and press \"Turn On\"";
    }

    public override bool IsCompleted()
    {
        var MRcanvas = HeaderController.instance.MrMenuCanvas;
        return MRcanvas.activeSelf && MRcanvas.GetComponent<MrMenu>().isMREnabled;
    }
}
