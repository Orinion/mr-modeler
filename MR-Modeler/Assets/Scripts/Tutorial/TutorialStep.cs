using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TutorialStep : MonoBehaviour
{
    public abstract string GetText();
    public abstract Vector3 GetPosition();
    public abstract bool IsCompleted();
}
