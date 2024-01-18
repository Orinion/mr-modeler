using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MrMenu : MonoBehaviour
{
    [SerializeField]
    Button MR_Toggle;
    [SerializeField]
    Button Walls_Toggle;

    [SerializeField]
    Slider Zoom;
    [SerializeField]
    TMP_Text ZoomValueText;

    [SerializeField]
    GameObject VR_Background;
    [SerializeField]
    OVRSceneManager VR_SceneManager;

    public bool isMREnabled = false;

    [SerializeField]
    Material[] RoomMaterials;
    private int currentMaterialIndedx = 0;

    public static MrMenu instance;
    MrMenu() { instance = this; }
    // Start is called before the first frame update
    public void Start()
    {
        MR_Toggle.onClick.AddListener(() => { isMREnabled = !isMREnabled; UpdateMR(); });
        if(VR_SceneManager.LoadSceneModel())
            UpdateMR();
        Walls_Toggle.onClick.AddListener(() => { TogggleWalls(); });
        Zoom.onValueChanged.AddListener(UpdateZoom);
    }

    void UpdateZoom(float zoom)
    {
        float zoomValue = (float)Math.Pow(2f, zoom - 1f) - 1f; 
        if (!isMREnabled)
        {
            ModelController.Instance.Zoom = zoomValue;
            ZoomValueText.text = string.Format(zoomValue >= 1.5f  ? "{0:N2}" : "{0:N3}", zoomValue);
        }
        else
        {
            Zoom.value = 2f;
            ZoomValueText.text = "1.0f";
        }
    }

    public void UpdateMR()
    {
        VR_Background.SetActive(!isMREnabled);
        VR_SceneManager.GetComponent<OVRPassthroughLayer>().enabled = isMREnabled;
        RoomMeshHelper.Instance?.gameObject.SetActive(isMREnabled);
        Zoom.interactable = !isMREnabled;
        UpdateZoom(Zoom.value);
        ModelController.Instance.UpdateAllMeshes();
    }

    public void TogggleWalls()
    {
        var roomMesh = RoomMeshHelper.Instance;
        currentMaterialIndedx = (currentMaterialIndedx + 1) % RoomMaterials.Length;
        bool wireframe = RoomMaterials[currentMaterialIndedx].name.Contains("Wireframe");
        
        roomMesh.meshRenderer.enabled = !wireframe;
        roomMesh.wireframeRenderer.enabled = wireframe;
        if(!wireframe)
            roomMesh.meshRenderer.material = RoomMaterials[currentMaterialIndedx];
    }

}
