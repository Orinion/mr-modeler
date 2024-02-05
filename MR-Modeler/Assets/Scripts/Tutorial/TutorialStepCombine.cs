using System.Linq;
using UnityEngine;

public class TutorialStepCombine : TutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1904f, 0.09f);

    public override string GetText()
    {
        return "First click \"Combine\", then select the other scan model. Finaly click \"Confirm\".";
    }

    public override bool IsCompleted()
    {
        var c = ModelController.Instance.models.Where(m => m.ModelName.Contains("Scan")).Count();
        return c < 2;
    }
}
