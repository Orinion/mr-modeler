using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSelectionMenu : MonoBehaviour
{
    public static ObjectSelectionMenu instance;
    public ObjectSelectionMenu() { instance = this; }

    [SerializeField]
    ToggleGroup objectToggleGroup;
    [SerializeField]
    ToggleGroup prefabToggleGroup;

    [SerializeField]
    ModelController controller;
    Model model => controller.SelectedModel;

    [SerializeField]
    Toggle VisibilityButton;
    [SerializeField]
    Toggle LockButton;
    [SerializeField]
    Button DeleteButton;
    [SerializeField]
    Button AddButton;
    [SerializeField]
    Button CombineButton;
    [SerializeField]
    Button RenameButton;
    [SerializeField]
    Button AddConfirmButton;
    [SerializeField]
    TMP_Text objectsStats;

    [SerializeField]
    GameObject DeleteMenu;
    [SerializeField]
    GameObject AddObjectMenu;
    [SerializeField]
    GameObject CombineMenu;
    [SerializeField]
    GameObject RenameMenu;
    Camera cam => MrMenu.instance.center_camera;

    private Mesh selectedMesh = null;
    private float prefabMultiplier = 0.2f;

    public void UpdateObjects()
    {
        // Destroy old
        foreach (Transform child in objectToggleGroup.transform)
            Destroy(child.gameObject);
        // Add new with listener
        if (controller.models.Count == 0) return;
        for (int i = 0; i < controller.models.Count; i++)
        {
            var g = Instantiate(PrefabHelper.prefabs.model_toggle_prefab, objectToggleGroup.transform);
            g.GetComponentInChildren<TMP_Text>().text = controller.models[i].ModelName;
            g.transform.GetChild(2).GetComponent<Image>().enabled = !controller.models[i].isVisible;
            g.transform.GetChild(3).GetComponent<Image>().enabled = controller.models[i].isLocked;
            var t = g.GetComponent<Toggle>();
            t.group = objectToggleGroup;
            t.isOn = i == controller.Selected;
            var index = i;
            t.onValueChanged.AddListener((bool value) =>
            {
                if (value) SelectModel(index);
            });
        }
        UpdateSelected();
    }
    void SelectModel(int index)
    {
        controller.Selected = index;
        UpdateSelected();
    }

    private void UpdateSelected()
    {
        var m = model;
        VisibilityButton.GetComponentInChildren<TMP_Text>().text = m.isVisible ? "Hide" : "Show";
        VisibilityButton.isOn = m.isVisible;
        LockButton.GetComponentInChildren<TMP_Text>().text = m.isLocked ? "Unlock" : "Lock";
        LockButton.isOn = m.isLocked;
        objectsStats.text = string.Format("{0}V {1}F {2}T {3}SE", m.vertices.Count, m.faces.Count, m.TriangleCount, m.singleEdges.Count);
    }

    void AddObject()
    {
        var m = controller.AddModel();
        if (selectedMesh)
            m.meshFilter.sharedMesh = new Mesh()
            {
                vertices = selectedMesh.vertices.Select(v=> v * prefabMultiplier).ToArray(),
                triangles = selectedMesh.triangles
            };
        // Spawn infront of user
        m.transform.position = cam.transform.position + cam.transform.forward * 0.4f;

        controller.LoadModelFromFilter();
        controller.UpdateMesh();
        UpdateObjects();
    }

    void ChangeVisibility(bool value)
    {
        model.isVisible = value;
        UpdateObjects();
        controller.UpdateMesh();
    }

    void ChangeLocked(bool value)
    {
        model.isLocked = value;
        UpdateObjects();
        controller.UpdateMesh();
    }

    public void OnEnable()
    {
        UpdateObjects();
    }

    private void UpdatePrefabs()
    {
        foreach (Transform child in prefabToggleGroup.transform)
            Destroy(child.gameObject);

        for (int i = 0; i < controller.MeshPrefabs.Length; i++)
        {
            var g = Instantiate(PrefabHelper.prefabs.toggle_prefab, prefabToggleGroup.transform);
            var m = controller.MeshPrefabs[i];
            g.GetComponentInChildren<TMP_Text>().text = m?.name;
            g.GetComponent<Toggle>().group = prefabToggleGroup;
            g.GetComponent<Toggle>().onValueChanged.AddListener((bool value) =>
            {
                if (value)
                    selectedMesh = m;
            });
        }
        selectedMesh = controller.MeshPrefabs[0];
    }

    public void SelectSubMenu(GameObject menu)
    {
        var menus = new GameObject[]{ DeleteMenu, AddObjectMenu, CombineMenu, RenameMenu };
        foreach(var m in menus)
            if(m == menu)
                m.SetActive(!m.activeSelf);
            else
                m.SetActive(false);
    }

    public void Awake()
    {
        UpdatePrefabs();
        AddConfirmButton.onClick.AddListener(AddObject);
        VisibilityButton.onValueChanged.AddListener(ChangeVisibility);
        LockButton.onValueChanged.AddListener(ChangeLocked);

        DeleteButton.onClick.AddListener(()=>SelectSubMenu(DeleteMenu));
        AddButton.onClick.AddListener(() => SelectSubMenu(AddObjectMenu));
        CombineButton.onClick.AddListener(() => SelectSubMenu(CombineMenu));
        RenameButton.onClick.AddListener(() => SelectSubMenu(RenameMenu));
    }

}
