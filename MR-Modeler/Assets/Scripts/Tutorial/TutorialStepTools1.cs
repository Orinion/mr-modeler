using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialStepTools1 : TextTutorialStep
{
    public override Vector3 GetPosition() => new Vector2(-0.1368f, 0.156f);
    public override string GetText()
    {
        return "3D models consists of Points, Edges, " +
            "and Triangles. " +
            "A \"Face\" is a surface consisting of multiple Triangles. " +
            "Tools target different parts depending on which type is selected at the top.";
    }
}
