using UnityEngine;

public class FlipTriangleTool : ToolInterface
{
    public override string ToolName => "Flip Triangle";

    public override SelectionMode[] SupportedModes => new SelectionMode[] { SelectionMode.Triangles };

    GameObject preview;
    public override void OnUpdate()
    {
        if (hand.TriggerDown)
        {
            preview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
        }
        if (preview != null)
            preview.transform.position = model.transform.TransformPoint(selectionC.GetClosestTriangle(hand.triggerPos).Center);
        if (hand.TriggerUp)
        {
            //Start preview
            var t = selectionC.GetClosestTriangle(hand.triggerPos);
            if (t != null)
            {
                UndoController.instance.SaveCopy();
                t.Flip();
            }
            Destroy(preview);
            preview = null;
            modelC.SendModelToFilter();
        }
    }
    public override string GetButtonText()
    {
        return "Flip: (Trigger)";
    }

    public override string GetDescription()
    {
        return "This tool can flip the orientation of a triangle. Hold to preview release to flip.";
    }
}
