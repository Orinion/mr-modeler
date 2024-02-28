using Parabox.Stl;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveMenu : MonoBehaviour
{
    [SerializeField]
    Button SaveButton; 
    [SerializeField]
    Button LoadButton;
    [SerializeField]
    Button DeleteButton;

    [SerializeField]
    TMP_InputField SaveName;
    [SerializeField]
    ToggleGroup SavesGroup;

    string path => Application.persistentDataPath;
    ModelController modelC => ModelController.Instance;
    Model model => modelC.SelectedModel;
    Transform cam => MrMenu.instance.center_camera.transform;
    public string selectedFile = "";
    readonly string ending = ".stl";
    public void SaveModel()
    {
        if (model == null) return;
        var modelName = SaveName.text.Length>0 ? SaveName.text : model.ModelName;
        var mesh = model.meshFilter;
        mesh.mesh.RecalculateNormals();
        var p = Path.Combine(path, modelName);
        if (File.Exists(p + ending))
        {
            // Find alternative name
            int i = 1;
            while (File.Exists(p + " " + i + ending))
                i++;
            p += " " + i;
        }
        p += ending;
        if (Exporter.WriteFile(p, mesh.mesh, FileType.Binary))
            Debug.Log("Saved: " + p);
        else
            Debug.Log("Saving Failed!");

        UpdatePrefabs();
    }


    public void LoadModel()
    {
        if (!File.Exists(selectedFile)) return;  
        var mesh = Importer.Import(selectedFile).First();
        modelC.AddModel();
        model.transform.position = cam.position + cam.forward * 0.4f;
        model.ModelName = Path.GetFileName(selectedFile);
        model.meshFilter.sharedMesh = mesh;
        modelC.LoadModelFromFilter();
        UpdateButtons();
    }

#if UNITY_EDITOR
    public void LoadModelLegacy()
    {
        if (!File.Exists(selectedFile)) return;
        var bytes = File.ReadAllBytes(selectedFile);
        MeshData data = new MeshData(bytes);
        var mesh = data.GetMesh();
        modelC.AddModel();
        model.transform.position = cam.position + cam.forward * 0.4f;
        model.ModelName = Path.GetFileName(selectedFile);
        model.meshFilter.sharedMesh = new Mesh()
        {
            vertices = mesh.vertices,
            triangles = mesh.triangles
        };
        modelC.LoadModelFromFilter();
        UpdateButtons();
    }
#endif

    public void DeleteFile()
    {
        if (!File.Exists(selectedFile)) return;
        File.Delete(selectedFile);
        UpdatePrefabs();
    }

    public void Awake()
    {
        selectedFile = "";
        UpdatePrefabs();
        SaveButton.onClick.AddListener(SaveModel);
        LoadButton.onClick.AddListener(LoadModel);
        DeleteButton.onClick.AddListener(DeleteFile);
    }

    private void UpdateButtons()
    {
        var helper = PrefabHelper.prefabs;
        bool fileSelected = File.Exists(selectedFile);
        helper.UpdateInteractable(LoadButton, fileSelected);
        helper.UpdateInteractable(DeleteButton, fileSelected);
        helper.UpdateInteractable(SaveButton, model != null);
    }
    
    private void UpdatePrefabs()
    {
        foreach (Transform child in SavesGroup.transform)
            Destroy(child.gameObject);

        foreach (var filePath in Directory.GetFiles(path, "*"+ending))
        {
            var g = Instantiate(PrefabHelper.prefabs.toggle_prefab, SavesGroup.transform);
            g.GetComponentInChildren<TMP_Text>().text = Path.GetFileNameWithoutExtension(filePath);
            var t = g.GetComponent<Toggle>();
            t.group = SavesGroup;
            t.isOn = filePath == selectedFile;
            t.onValueChanged.AddListener((bool value) =>
            {
                if (value)
                    selectedFile = filePath;
                UpdateButtons();
            });
        }
        UpdateButtons();
    }

    private void OnEnable()
    {
        UpdateButtons();
    }

}
