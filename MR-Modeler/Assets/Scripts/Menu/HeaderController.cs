using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

    ToggleGroup menuSelector;

    public void Start()
    {
        menuSelector = GetComponentInChildren<ToggleGroup>();
        var toggles = menuSelector.GetComponentsInChildren<Toggle>();
        for(int i = 0; i < toggles.Length; i++)
        {
            var index = i; // Remember index in local var for listener
            toggles[index].onValueChanged.AddListener((value) => { SetMenuActive(index, value); });
            SetMenuActive(i, toggles[i].isOn);
        }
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

        }
    }
 
}
