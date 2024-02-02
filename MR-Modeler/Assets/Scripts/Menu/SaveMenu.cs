using System.IO;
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
    Model model => ModelController.Instance.SelectedModel;
    public string selectedFile = "";
    public void SaveModel()
    {
        if (model == null) return;
        var modelName = SaveName.text.Length>0 ? SaveName.text : model.ModelName;
        var mesh = model.meshFilter;
        var meshData = new MeshData(mesh);
        var p = Path.Combine(path, modelName);
        if (File.Exists(p+ ".3D"))
        {
            // Find alternative name
            int i = 1;
            while (File.Exists(p +" "+ i+ ".3D") && i<10)
                i++;
            p += " " + i;
        }
        p += ".3D";
        if (!File.Exists(p))
        {
            File.WriteAllBytes(p, meshData.data);
        }

        UpdatePrefabs();
    }


    public void LoadModel()
    {
        if (!File.Exists(selectedFile)) return;
        var bytes = File.ReadAllBytes(selectedFile);
        MeshData data = new MeshData(bytes);
        var mesh = data.GetMesh();
        ModelController.Instance.AddModel();
        model.ModelName = Path.GetFileName(selectedFile);
        model.meshFilter.sharedMesh = new Mesh()
        {
            vertices = mesh.vertices,
            triangles = mesh.triangles
        };
        ModelController.Instance.LoadModelFromFilter();
        UpdateButtons();
    }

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

        bool fileSelected = File.Exists(selectedFile);
        LoadButton.interactable = fileSelected;
        DeleteButton.interactable = fileSelected;
        SaveButton.interactable = model != null;
    }
    private void UpdatePrefabs()
    {
        foreach (Transform child in SavesGroup.transform)
            Destroy(child.gameObject);

        foreach (var filePath in Directory.GetFiles(path, "*.3D"))
        {
            var g = Instantiate(PrefabHelper.prefabs.toggle_prefab, SavesGroup.transform);
            g.GetComponentInChildren<TMP_Text>().text = Path.GetFileName(filePath);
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
        //VirtualKeyboardHandler.instance.InputField = SaveName;
        //SaveName.ActivateInputField();
        UpdateButtons();
    }

    private void OnDisable()
    {
        //VirtualKeyboardHandler.instance.InputField = null;
    }
}
