using Meta.XR.Depth;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MrMenu : MonoBehaviour
{
    [SerializeField]
    Button MR_Toggle;
    [SerializeField]
    Button Lines_Toggle;

    [SerializeField]
    Slider Zoom;
    [SerializeField]
    TMP_Text ZoomValueText;

    [SerializeField]
    GameObject VR_Background;
    [SerializeField]
    OVRSceneManager VR_SceneManager;
    [SerializeField]
    EnvironmentDepthOcclusionController depthOcclusion;
    [SerializeField]
    OVRPassthroughLayer passthroughlayer;
    [SerializeField]
    public Camera center_camera;
    public bool isMREnabled = false;

    public static MrMenu instance;

    MrMenu() { instance = this; }

    // Start is called before the first frame update
    public void Start()
    {
        MR_Toggle.onClick.AddListener(() => { isMREnabled = !isMREnabled; UpdateMR(); });
        UpdateMR();
        Lines_Toggle.onClick.AddListener(() => { TogggleLines(); });
        Zoom.onValueChanged.AddListener(UpdateZoom);
    }

    void UpdateZoom(float zoom)
    {
        float zoomValue = (float)Math.Pow(2f, zoom - 1f) - 1f; 
        if (!isMREnabled)
        {
            Zoom.transform.parent.gameObject.SetActive(true);
            ModelController.Instance.Zoom = zoomValue;
            ZoomValueText.text = string.Format(zoomValue >= 1.5f  ? "{0:N2}" : "{0:N3}", zoomValue);
        }
        else
        {
            Zoom.value = 2f;
            ZoomValueText.text = "1.0f";
            Zoom.transform.parent.gameObject.SetActive(false);
        }
    }

    public void UpdateMR()
    {
        MR_Toggle.GetComponentInChildren<TMP_Text>().text =
            isMREnabled ? "VR Mode" : "MR Mode";
        if (!isMREnabled)
            depthOcclusion.EnableOcclusionType(OcclusionType.NoOcclusion);
        center_camera.clearFlags = isMREnabled ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
        VR_Background.SetActive(!isMREnabled);
        passthroughlayer.textureOpacity = isMREnabled ? 1f : 0f;
        UpdateZoom(Zoom.value);
        if (isMREnabled)
            depthOcclusion.EnableOcclusionType(OcclusionType.SoftOcclusion);
        ModelController.Instance.UpdateAllMeshes();
    }

    private void OnEnable()
    {
        Lines_Toggle.GetComponentInChildren<TMP_Text>().text =
            enabled ? "Show All Edges" : "Only Border Edges";
    }

    public void TogggleLines()
    {
        bool enabled = !ModelController.Instance.DrawOnlyBorder;
        Lines_Toggle.GetComponentInChildren<TMP_Text>().text =
            enabled ? "Show All Edges" : "Only Border Edges";
        ModelController.Instance.DrawOnlyBorder = enabled;
    }
}
