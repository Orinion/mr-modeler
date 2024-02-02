using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSelectionMenu : MonoBehaviour
{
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

    private Mesh selectedMesh = null;
    private float prefabM = 0.2f;
    public void UpdateObjects()
    {
        // Destroy old
        foreach (Transform child in objectToggleGroup.transform)
            Destroy(child.gameObject);
        // Add new with listener
        if (controller.models.Count == 0) return;
        for (int i = 0; i < controller.models.Count; i++)
        {
            var g = Instantiate(PrefabHelper.prefabs.toggle_prefab, objectToggleGroup.transform);
            g.GetComponentInChildren<TMP_Text>().text = controller.models[i].ModelName;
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
        objectsStats.text = string.Format("Selected: {0}, {1}V {2}F {3}T {4}SE", m.ModelName, m.vertices.Count, m.faces.Count, m.TriangleCount, m.singleEdges.Count);
    }

    void AddObject()
    {
        controller.AddModel();
        var m = model;
        if (selectedMesh)
            m.meshFilter.sharedMesh = new Mesh()
            {
                vertices = selectedMesh.vertices.Select(v=> v* prefabM).ToArray(),
                triangles = selectedMesh.triangles
            };
        // Spawn at hand that didnt press the Button
        if (Vector3.Distance(AddConfirmButton.transform.position, HandPosition.Instance.lPos) > Vector3.Distance(AddConfirmButton.transform.position, HandPosition.Instance.rPos))
            m.transform.position = HandPosition.Instance.lPos;
        else
            m.transform.position = HandPosition.Instance.rPos;

        controller.LoadModelFromFilter();
        controller.SendModelToFilter();
        UpdateObjects();
    }
    void ChangeVisibility(bool value)
    {
        model.isVisible = value;
        UpdateSelected();
        controller.SendModelToFilter();
    }
    void ChangeLocked(bool value)
    {
        model.isLocked = value;
        UpdateSelected();
        controller.SendModelToFilter();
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
