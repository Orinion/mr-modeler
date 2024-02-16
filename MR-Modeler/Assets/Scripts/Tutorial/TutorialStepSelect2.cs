using UnityEngine;

public class TutorialStepSelect2 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.224f, 0.1163f);
    public override string GetText()
    {
        return "Lets try it out! " +
            "First select the \"Edge\" selection mode. " +
            "Then use the trigger button (at your index finger) to select an edge. " +
            "Mark 2 edges in total.";
    }

    public override float CompletedPercentage()
    {
        if (ToolController.instance.currentTool is not SelectClosestTool)
            return 0f;
        if (SelectionController.Instance.selectionMode != SelectionMode.Edges)
            return 0f;
        var c = SelectionController.Instance.SelectedEdges.Count;
        if (c < 2)
            return 0.34f;
        return 1f;
    }

}
