using UnityEngine;

public class TutorialStepGrab : TextTutorialStep
{
    Model model => ModelController.Instance.SelectedModel;
    Vector3 last_pos;
    float DistanceMoved = 0;
    public override Vector3 GetPosition() => new Vector2(-0.1368f, 0.156f);
    public override string GetText()
    {
        return "You can always move the entire model using the GRIP buttons. " +
            "The button is located on the side of the controler facing inwards near your middle ring finger. " +
            "Move the model to a comfortable position.";
    }

    new void OnEnable()
    {
        base.OnEnable();
        if (model == null) return;
        last_pos = model.transform.position;
        DistanceMoved = 0;
    }

    public override float CompletedPercentage()
    {
        if (model == null) return 0f;
        DistanceMoved += Vector3.Distance(model.transform.position, last_pos);
        last_pos = model.transform.position;
        return DistanceMoved / 0.5f;
    }

}
