using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MrMenu : MonoBehaviour
{
    [SerializeField]
    Button MR_Toggle;

    [SerializeField]
    GameObject VR_Background;
    [SerializeField]
    OVRSceneManager VR_SceneManager;

    private bool isMREnabled = true;

    // Depth occlusion for scene objects
    OVRScenePrefabOverride override_prefab;
    OVRSceneAnchor PlanePrefab;
    OVRSceneAnchor VolumePrefab;

    // Start is called before the first frame update
    public void Start()
    {
        override_prefab = VR_SceneManager.PrefabOverrides[0];
        PlanePrefab = VR_SceneManager.PlanePrefab;
        VolumePrefab = VR_SceneManager.VolumePrefab;
        MR_Toggle.onClick.AddListener(() => { TogggleMR(); });
        TogggleMR();
    }

    public void TogggleMR()
    {
        isMREnabled = !isMREnabled;
        VR_Background.SetActive(!isMREnabled);
        VR_SceneManager.GetComponent<OVRPassthroughLayer>().enabled = isMREnabled;
        if (!isMREnabled)
        {
            VR_SceneManager.PlanePrefab = null;
            VR_SceneManager.VolumePrefab = null;
            VR_SceneManager.PrefabOverrides.RemoveAt(0);
        }
        else
        {
            VR_SceneManager.PlanePrefab = PlanePrefab;
            VR_SceneManager.VolumePrefab = VolumePrefab;
            VR_SceneManager.PrefabOverrides.Add(override_prefab);
        }
           
    }

}
