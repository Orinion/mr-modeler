using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TutorialButtonStep : TutorialStep
{
    public abstract string GetButtonText();
    public abstract void OnButtonPressed();
    public virtual float CompletedPercentage() => 1f;
}
