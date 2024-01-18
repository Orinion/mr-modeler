using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class SaveMenu : MonoBehaviour
{
    [SerializeField]
    Button SaveButton; 
    [SerializeField]
    Button LoadButton;

    [SerializeField]
    TMP_InputField SaveName;
    [SerializeField]
    ToggleGroup SavesGroup;

    [SerializeField]
    GameObject TogglePrefab;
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
        if (File.Exists(p))
        {
            // Find alternative name
            int i = 1;
            while (File.Exists(p +" "+ i) && i<10)
                i++;
            p += " " + i;
        }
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
        model.name = Path.GetFileName(selectedFile);
        model.meshFilter.sharedMesh = new Mesh()
        {
            vertices = mesh.vertices,
            triangles = mesh.triangles
        };
        ModelController.Instance.LoadModelFromFilter();
        File.Delete(selectedFile);

        UpdatePrefabs();
    }

    public void Awake()
    {
        UpdatePrefabs();
        SaveButton.onClick.AddListener(SaveModel);
        LoadButton.onClick.AddListener(LoadModel);
    }

    private void UpdatePrefabs()
    {
        foreach (Transform child in SavesGroup.transform)
            Destroy(child.gameObject);

        foreach(var filePath in Directory.GetFiles(path))
        {
            var g = Instantiate(TogglePrefab, SavesGroup.transform);
            g.GetComponentInChildren<TMP_Text>().text = Path.GetFileName(filePath);
            g.GetComponent<Toggle>().group = SavesGroup;
            g.GetComponent<Toggle>().onValueChanged.AddListener((bool value) =>
            {
                if (value)
                    selectedFile = filePath;
            });
        }
    }

    private void OnEnable()
    {
        UpdatePrefabs();
    }
}
