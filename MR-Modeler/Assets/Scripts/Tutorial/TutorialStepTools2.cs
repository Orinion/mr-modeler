using UnityEngine;

public class TutorialStepTools2 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1368f, 0.156f);
    public override string GetText()
    {
        return "Some Tools, like the Add-, Remove- and Move Tool also use the second selection setting. " +
            "It determins how and how many Points/Edges/Triangles get selected, when holding Trigger.";
    }
}
