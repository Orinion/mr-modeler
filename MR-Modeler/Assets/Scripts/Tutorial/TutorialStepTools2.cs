using UnityEngine;

public class TutorialStepTools2 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.145f, 0.156f);
    public override string GetText()
    {
        return "Some Tools, like Add, Remove and Move also use the second selection setting. " +
            "It determins how Points / Edges / Triangles get selected, when holding Trigger.";
    }
}
