using UnityEngine;

public class TutorialStepSelect4 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.2191f, 0.1163f);
    public override string GetText()
    {
        return "Alternatively, we can use the Box selection " +
            "to quickly select multiple elements. " +
            "Select the Box mode with the A Button. " +
            "Next, by holding the trigger Button, use it to select atleast 4 edges";
    }

    public override float CompletedPercentage()
    {
        var t = ToolController.instance.currentTool as SelectClosestTool;
        if (t == null)
            return 0f;
        if (!t.GetInfoText().Contains("Box"))
            return 0f;
        var c = SelectionController.Instance.SelectedEdges.Count;
        if (c >= 4)
            return 1f;
        return 0.5f;
    }
}
