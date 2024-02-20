using Oculus.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialController : MonoBehaviour
{
    [SerializeField]
    public TutorialStep[] steps;

    [SerializeField]
    Button StartTutorialButton;

    [SerializeField]
    public GameObject TutorialStepCanvas;
    [SerializeField]
    TMP_Text TutorialStepDescription;
    [SerializeField]
    Button TutorialStepButton;
    [SerializeField]
    Image TutorialStepButtonBackground;

    [SerializeField]
    AudioTrigger NextReadyAudio;

    public int step_index = 0;
    public TutorialStep step => !isFinished ? steps[step_index] : null;
    public TutorialButtonStep btn_step => step as TutorialButtonStep;
    public bool isStepDone => step && step.IsCompleted();
    public bool isFinished => steps.Length <= step_index;
    bool isRunning => TutorialStepCanvas.activeSelf;
    // used for inspector
    public bool skip = false;

    // Start is called before the first frame update
    void Start()
    {
        StartTutorialButton.onClick.AddListener(OnTutorialButton);
        TutorialStepButton.onClick.AddListener(OnStepButton);
        foreach (var step in steps)        
            step.enabled = false;
        TutorialStepCanvas.SetActive(false);
    }

    private void OnStepButton()
    {
        if (btn_step)
            btn_step.OnButtonPressed();
    }

    private void OnTutorialButton()
    {
        if(isRunning)
        {
            EndTutorial();
        }
        else
        {
            StartTutorial();
        }
    }
    public void EndTutorial()
    {
        TutorialStepCanvas.SetActive(false);
        step_index = 99999;
        StartTutorialButton.GetComponentInChildren<TMP_Text>().text = "Start";
    }

    public void StartTutorial()
    {
        step_index = 0;
        UpdateStepMenu();
        TutorialStepCanvas.SetActive(true);
        step.gameObject.SetActive(true);
        StartTutorialButton.GetComponentInChildren<TMP_Text>().text = "End";
    }

    void UpdateStepMenu()
    {
        step.enabled = true;
        TutorialStepDescription.text = step.GetText();
        TutorialStepCanvas.transform.localPosition = step.GetPosition();

        if(btn_step)
        {
            TutorialStepButton.gameObject.SetActive(true);
            TutorialStepButton.GetComponentInChildren<TMP_Text>().text = btn_step.GetButtonText();
            TutorialStepButtonBackground.fillAmount = System.Math.Clamp(btn_step.CompletedPercentage(), 0f, 1f);
        }
        else
            TutorialStepButton.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (step == null)
            return;
        TutorialStepDescription.text = step.GetText();
        if (btn_step)
        {
            var prev = TutorialStepButtonBackground.fillAmount;
            var next = System.Math.Clamp(btn_step.CompletedPercentage(), 0f, 1f);
            TutorialStepButtonBackground.fillAmount = next;
            if (prev < 1 && next == 1f)
                NextReadyAudio.PlayAudio();
        }

        if (skip || isStepDone)
        {
            step.enabled = false;
            step_index++;
            if (step)
                UpdateStepMenu();
            else
                EndTutorial();
            skip = false;
        }
    }
}
