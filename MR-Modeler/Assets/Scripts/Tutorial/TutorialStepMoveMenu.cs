using UnityEngine;

public class TutorialStepMoveMenu : TextTutorialStep
{
    float StickPressed = 0;
    public override Vector3 GetPosition() => new Vector2(-0.1368f, 0.156f);
    public override string GetText()
    {
        return "You can also move the menu if it gets in the way! " +
            "To do this, simply move the thumb stick on the right controller.";
    }

    new void OnEnable()
    {
        base.OnEnable();
        StickPressed = 0;
    }

    public override float CompletedPercentage()
    {
        bool pressed = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick) != Vector2.zero;
        StickPressed += pressed ? Time.fixedDeltaTime : 0f;
        return StickPressed / 2;
    }

}
