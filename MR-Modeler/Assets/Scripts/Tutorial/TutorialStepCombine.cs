using System.Linq;
using UnityEngine;

public class TutorialStepCombine : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f, 0.09f);
    int count => ModelController.Instance.models.Where(m => m.ModelName.Contains("Scan")).Count();
    int startCount;
    public override string GetText()
    {
        if (!HeaderController.instance.ObjectMenuCanvas.activeSelf)
            return " \"Select the \\\"Models\\\" menu (at the bottom). \" ";
        return "First click \"Combine\", then select the other scan model. Finaly click \"Confirm\".";
    }

    void OnEnbale()
    {
        startCount = count;
    }

    public override bool IsCompleted()
    {
        return count < startCount;
    }
}
