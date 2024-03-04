using Oculus.Interaction;
using UnityEngine;
using UnityEngine.UI;

public class PrefabHelper : MonoBehaviour
{
    public static PrefabHelper prefabs;
    PrefabHelper() { prefabs = this; }

    [SerializeField] 
    public GameObject box_prefab;

    [SerializeField]
    public GameObject vertex_prefab;

    [SerializeField]
    public GameObject highlight_prefab;

    [SerializeField]
    public GameObject toggle_prefab;

    [SerializeField]
    public GameObject model_toggle_prefab;

    [SerializeField]
    public GameObject image_toggle_prefab;

    [SerializeField]
    public GameObject model_prefab;

    [SerializeField]
    public GameObject scan_prefab;

    [SerializeField]
    private Material lineMaterial;


    [SerializeField]
    public Color enabledColor = Color.blue;
    [SerializeField]
    public Color disabledColor = Color.white;

    public void UpdateInteractable(Selectable t, bool interactable)
    {

        t.interactable = interactable;
        t.GetComponent<Image>().color = interactable ? Color.white : disabledColor;
        t.GetComponentInChildren<Image>().color = interactable ? enabledColor : disabledColor;
    }

    public LineRenderer CreateLineRenderer(Transform parent, bool loop = false,
        int positionCount = 0, bool enabled = true, float widthMultiplier = 0.001f)
    {
        return CreateLineRenderer(parent, lineMaterial, loop, positionCount, enabled, widthMultiplier);
    }

    public static LineRenderer CreateLineRenderer(Transform parent, Material lineMaterial, bool loop = false, 
        int positionCount = 0, bool enabled = true, float widthMultiplier = 0.01f)
    {
        var lineRenderer = new GameObject("LineRenderer - "+ parent.name).AddComponent<LineRenderer>();
        lineRenderer.transform.parent = parent;
        lineRenderer.material = lineMaterial;
        lineRenderer.widthMultiplier = widthMultiplier;
        lineRenderer.loop = loop;
        lineRenderer.positionCount = positionCount;
        lineRenderer.enabled = enabled;
        return lineRenderer;
    }
}
