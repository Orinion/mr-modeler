using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipTriangleTool : ToolInterface
{
    public override string ToolName => "Flip Triangle";

    public override SelectionMode[] SupportedModes => new SelectionMode[] { SelectionMode.Triangles };

    public override void OnUpdate()
    {
        if (hand.TriggerDown)
        {
            //Start preview
            var t = SelectionController.Instance.GetClosestTriangle(hand.triggerPos);
            if (t != null)
            {
                t.Flip();
            }
        }
    }
    public override string GetButtonText()
    {
        return "Flip: (Trigger)";
    }
}
