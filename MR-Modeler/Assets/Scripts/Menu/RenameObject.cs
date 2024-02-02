using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RenameObject : MonoBehaviour
{
    ModelController controller;
    ObjectSelectionMenu objectMenu;
    Model model => controller.SelectedModel;
    [SerializeField]
    TMP_InputField NameField;
   
    [SerializeField]
    Button Abort;
    [SerializeField]
    Button Confirm;

    private void Awake()
    {
        controller = ModelController.Instance;
        objectMenu = FindAnyObjectByType<ObjectSelectionMenu>();
        Confirm.onClick.AddListener(ApplyName);
        Abort.onClick.AddListener(() => gameObject.SetActive(false));
    }

    void ApplyName()
    {
        var name = NameField.text;
        model.ModelName = name;
        objectMenu.UpdateObjects();
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (model == null)
        {
            gameObject.SetActive(false);
            return;
        }
        //VirtualKeyboardHandler.instance.InputField = NameField;        
        NameField.text = model.ModelName;
    }

    private void OnDisable()
    {
        //VirtualKeyboardHandler.instance.InputField = null;
    }
}
