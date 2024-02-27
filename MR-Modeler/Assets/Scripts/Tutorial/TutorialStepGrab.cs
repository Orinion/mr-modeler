using UnityEngine;

public class TutorialStepGrab : TextTutorialStep
{
    Model model => ModelController.Instance.SelectedModel;
    Vector3 last_pos;
    float DistanceMoved = 0;
    public override Vector3 GetPosition() => new Vector3(-0.08f, 0.238f, 0.09f);
    public override string GetText()
    {
        return "You can move the entire model using the GRIP buttons. " +
            "They are located near your middle finger (See Tutorial Menu). " +
            "Move the model a bit.";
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
