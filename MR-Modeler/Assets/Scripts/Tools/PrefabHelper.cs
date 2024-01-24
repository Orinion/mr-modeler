using UnityEngine;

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
    public GameObject model_prefab;

    [SerializeField]
    public GameObject scan_prefab;
}
