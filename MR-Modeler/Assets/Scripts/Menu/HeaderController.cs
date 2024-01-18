using UnityEngine;
using UnityEngine.UI;

public class HeaderController : MonoBehaviour
{
    [SerializeField]
    GameObject ObjectMenuCanvas;
    [SerializeField]
    GameObject ToolMenuCanvas;
    [SerializeField]
    GameObject MrMenuCanvas;
    [SerializeField]
    GameObject SaveCanvas;

    ToggleGroup menuSelector;

    public void Awake()
    {
        menuSelector = GetComponentInChildren<ToggleGroup>();
        var toggles = menuSelector.GetComponentsInChildren<Toggle>();
        for (int i = 0; i < toggles.Length; i++)
        {
            var index = i; // Remember index in local var for listener
            toggles[i].onValueChanged.AddListener((value) => { SetMenuActive(index, value); });
        }
    }

    public void Start()
    {
        var toggles = menuSelector.GetComponentsInChildren<Toggle>();
        for(int i = 0; i < toggles.Length; i++)
            SetMenuActive(i, toggles[i].isOn);
    }

    private void SetMenuActive(int index, bool active)
    {
        switch(index)
        {
            case 0:
                ObjectMenuCanvas.SetActive(active);
                break;
            case 1:
                ToolMenuCanvas.SetActive(active);
                break;
            case 2:
                MrMenuCanvas.SetActive(active);
                break;
            case 3:
                SaveCanvas.SetActive(active);
                break;
        }
    }
 
}
