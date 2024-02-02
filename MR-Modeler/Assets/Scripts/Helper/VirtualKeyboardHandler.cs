using System;
using TMPro;
using UnityEngine;

// Based on OVRVirtualKeyboardInputFieldTextHandler
public class VirtualKeyboardHandler : OVRVirtualKeyboard.AbstractTextHandler
{
    [SerializeField]
    private OVRVirtualKeyboard virtualKeyboard;

    /// <summary>
    /// Set an input field to connect to the Virtual Keyboard with the Unity Inspector
    /// </summary>
    [SerializeField]
    private TMP_InputField inputField;
    public bool wasFocused = false;
    //public static VirtualKeyboardHandler instance = null;
    //public VirtualKeyboardHandler() { instance = this; }

    /// <summary>
    /// Set/Get an input field to connect to the Virtual Keyboard at runtime
    /// </summary>
    public TMP_InputField InputField
    {
        get => inputField;
        set
        {
            if (value == inputField)
            {
                return;
            }
            if (inputField)
            {
                inputField.onValueChanged.RemoveListener(ProxyOnValueChanged);
            }
            inputField = value;
            if (inputField)
            {
                inputField.onValueChanged.AddListener(ProxyOnValueChanged);
            }
            OnTextChanged?.Invoke(Text);
        }
    }

    public override Action<string> OnTextChanged { get; set; }

    public override string Text => inputField ? inputField.text : string.Empty;

    public override bool SubmitOnEnter => inputField && inputField.lineType != TMP_InputField.LineType.MultiLineNewline;

    public override bool IsFocused => inputField && inputField.isFocused;

    public override void Submit()
    {
        if (!inputField)
        {
            return;
        }
        inputField.onEndEdit.Invoke(inputField.text);
    }

    public override void AppendText(string s)
    {
        if (!inputField)
        {
            return;
        }
        inputField.text += s;
    }

    public override void ApplyBackspace()
    {
        if (!inputField || string.IsNullOrEmpty(inputField.text))
        {
            return;
        }
        inputField.text = Text.Substring(0, Text.Length - 1);
    }

    public override void MoveTextEnd()
    {
        if (!inputField)
        {
            return;
        }
        inputField.MoveTextEnd(false);
    }

    protected void Start()
    {
        virtualKeyboard.CommitTextEvent.AddListener(OnCommitText);
        //virtualKeyboard.KeyboardHiddenEvent.AddListener(OnKeyboardHidden);
    }

    protected void Update()
    {
        if (IsFocused != wasFocused) { 
            wasFocused = IsFocused;
            OnInputFieldFocus(IsFocused);
        }
    }


    protected void OnInputFieldFocus(bool focused)
    {
        Debug.Log("Show: " + focused);
        virtualKeyboard.gameObject.SetActive(focused);
    }

    private void OnCommitText(string arg0)
    {
        if (!inputField.isFocused)
        {
            return;
        }
        inputField.DeactivateInputField();
    }

    protected void ProxyOnValueChanged(string arg0)
    {
        OnTextChanged?.Invoke(arg0);
    }

    private void OnKeyboardHidden()
    {
        if (!inputField.isFocused)
        {
            return;
        }
        // if the user hides the keyboard
        inputField.DeactivateInputField();
    }
}
