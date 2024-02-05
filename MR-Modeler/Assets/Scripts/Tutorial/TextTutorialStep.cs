public abstract class TextTutorialStep : TutorialButtonStep
{
    private bool nextButtonPressed = false;
    public override string GetButtonText() => "Next";
    public override void OnButtonPressed()
    {
        if(CompletedPercentage() >= 1f)
            nextButtonPressed = true;
    }

    public override bool IsCompleted()
    {
        return nextButtonPressed;
    }

    public void OnEnable()
    {
        nextButtonPressed = false;
    }
}
