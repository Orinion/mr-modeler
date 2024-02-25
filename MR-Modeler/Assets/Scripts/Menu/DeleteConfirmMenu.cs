using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeleteConfirmMenu : MonoBehaviour
{
    ModelController controller => ModelController.Instance;
    ObjectSelectionMenu objectMenu;
    Model model => controller.SelectedModel;
    [SerializeField]
    TMP_Text NameField;

    [SerializeField]
    Button Abort;
    [SerializeField]
    Button Confirm;

    private void Awake()
    {
        objectMenu = FindAnyObjectByType<ObjectSelectionMenu>();
        Confirm.onClick.AddListener(Delete);
        Abort.onClick.AddListener(() => gameObject.SetActive(false));
    }

    void Delete()
    {
        controller.RemoveSelectedModel();
        objectMenu.UpdateObjects();
    }

    private void OnEnable()
    {
        if (model != null)
            NameField.text = model.ModelName;
        else
            gameObject.SetActive(false);
    }
}
