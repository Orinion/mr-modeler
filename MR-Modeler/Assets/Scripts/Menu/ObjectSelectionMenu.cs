using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSelectionMenu : MonoBehaviour
{
    [SerializeField]
    ToggleGroup objectToggleGroup;
    [SerializeField]
    ToggleGroup prefabToggleGroup;
    [SerializeField]
    GameObject TogglePrefab;

    [SerializeField]
    ModelController controller;

    [SerializeField]
    Toggle VisibilityButton;
    [SerializeField]
    Toggle LockButton;
    [SerializeField]
    Button DeleteButton;
    [SerializeField]
    Button AddButton;
    [SerializeField]
    TMP_Text objectsStats;

    private Mesh selectedMesh = null;
    private void UpdateObjects()
    {
        // Destroy old
        foreach (Transform child in objectToggleGroup.transform)
            Destroy(child.gameObject);
        // Add new with listener
        if (controller.models.Count == 0) return;
        for (int i = 0; i < controller.models.Count; i++)
        {
            var g = Instantiate(TogglePrefab, objectToggleGroup.transform);
            var m = controller.models[i];
            g.GetComponentInChildren<TMP_Text>().text = m.name;
            var index = i;
            g.GetComponent<Toggle>().group = objectToggleGroup;
            g.GetComponent<Toggle>().onValueChanged.AddListener((bool value) =>
            {
                if (!value) return;
                controller.selected = index;
                UpdateSelected();
            });
        }
        var t = objectToggleGroup.GetComponentsInChildren<Toggle>()[controller.selected];
        t.Select();
        UpdateSelected();
    }

    private void UpdateSelected()
    {
        var m = controller.SelectedModel;
        VisibilityButton.GetComponentInChildren<TMP_Text>().text = m.isVisible ? "Hide" : "Show";
        VisibilityButton.isOn = m.isVisible;
        LockButton.GetComponentInChildren<TMP_Text>().text = m.isLocked ? "Unlock" : "Lock";
        LockButton.isOn = m.isLocked;
        objectsStats.text = string.Format("Selected: {0}, {1}V {2}F {3}T {4}SE", m.name, m.vertices.Count, m.faces.Count, m.TriangleCount, m.singleEdges.Count);
    }

    void DeleteSelected()
    {
        controller.RemoveSelectedModel();
        UpdateObjects();
    }
    void AddObject()
    {
        controller.AddModel();
        if (selectedMesh)
            controller.SelectedModel.GetComponent<MeshFilter>().sharedMesh = new Mesh()
            {
                vertices = selectedMesh.vertices,
                triangles = selectedMesh.triangles
            };
        controller.LoadModelFromFilter();
        controller.SendModelToFilter();
        UpdateObjects();
    }
    void ChangeVisibility(bool value)
    {
        controller.SelectedModel.isVisible = value;
        UpdateSelected();
    }
    void ChangeLocked(bool value)
    {
        controller.SelectedModel.isLocked = value;
        UpdateSelected();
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
            var g = Instantiate(TogglePrefab, prefabToggleGroup.transform);
            var m = controller.MeshPrefabs[i];
            g.GetComponentInChildren<TMP_Text>().text = m?.name;
            var index = i;
            g.GetComponent<Toggle>().group = prefabToggleGroup;
            g.GetComponent<Toggle>().onValueChanged.AddListener((bool value) =>
            {
                if (value)
                    selectedMesh = m;
            });
        }
        selectedMesh = controller.MeshPrefabs[0];
    }

    public void Awake()
    {
        UpdatePrefabs();
        DeleteButton.onClick.AddListener(DeleteSelected);
        AddButton.onClick.AddListener(AddObject);
        VisibilityButton.onValueChanged.AddListener(ChangeVisibility);
        LockButton.onValueChanged.AddListener(ChangeLocked);
    }

}
