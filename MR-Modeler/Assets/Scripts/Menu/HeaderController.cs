using System.Collections;
using System.Collections.Generic;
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
    ToggleGroup menuSelector;

    private void Start()
    {
        var toggles = menuSelector.GetComponentsInChildren<Toggle>();
        toggles[0].onValueChanged.AddListener((value)=>{ ObjectMenuCanvas.SetActive(value); });
        toggles[1].onValueChanged.AddListener((value) => { ToolMenuCanvas.SetActive(value); });
        toggles[2].onValueChanged.AddListener((value) => { MrMenuCanvas.SetActive(value); });
    }

    void UpdateMenus()
    {
        var toggles = menuSelector.GetComponentsInChildren<Toggle>();
        ObjectMenuCanvas.SetActive(toggles[0].isOn);
        ToolMenuCanvas.SetActive(toggles[1].isOn);
        MrMenuCanvas.SetActive(toggles[2].isOn);
    }
  
    void FixedUpdate()
    {
        //UpdateMenus();
    }
}
