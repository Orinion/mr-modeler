using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombineMenu : MonoBehaviour
{
    [SerializeField]
    Button confirm;
    [SerializeField]
    ToggleGroup CombineMethods;
    [SerializeField]
    TMP_Text FirstSelected;

    ModelController modelC => ModelController.Instance;
    Model selectedModel => modelC.SelectedModel;
    Model firstModel;
    ObjectSelectionMenu object_menu => FindAnyObjectByType<ObjectSelectionMenu>();
    CombineOperations selectedOperation = CombineOperations.Merge;
    public enum CombineOperations
    {
        Merge,
        //Cut
    }

    private void Awake()
    {
        confirm.onClick.AddListener(Combine);
        foreach (Transform c in CombineMethods.transform) Destroy(c.gameObject);
        foreach (CombineOperations operation in Enum.GetValues(typeof(CombineOperations)))
        {
            var t = Instantiate(PrefabHelper.prefabs.toggle_prefab, 
                CombineMethods.transform).GetComponent<Toggle>();
            t.GetComponentInChildren<TMP_Text>().text = operation.ToString();
            t.group = CombineMethods;
            t.isOn = false;
            t.onValueChanged.AddListener(t => { if(t) selectedOperation = operation; });
        }

    }

    private void OnEnable()
    {
        firstModel = selectedModel;
        if (firstModel == null)
        {
            gameObject.SetActive(false);
            return;
        }
        FirstSelected.text = firstModel.ModelName;
    }

    private void FixedUpdate()
    {
        confirm.interactable = (firstModel != selectedModel && selectedModel != null);
    }

    void Combine()
    {
        var m1 = firstModel;
        var m2 = selectedModel;
        if (m1 == m2 || m2 == null || m1 == null) return;

        switch(selectedOperation)
        {
            case CombineOperations.Merge:
                foreach (Vertex v in m2.vertices)
                    v.position = m1.transform.InverseTransformPoint(v.GlobalPosition(m2));
                var nv = m2.vertices.Select(v => m1.AddVertex(v.position)).ToArray();
                foreach (Triangle t in m2.triangles)
                    m1.AddTriangle(t.Vertecies.Select(v => nv[v.index]).ToArray());
                break;
        }

        modelC.RemoveSelectedModel();
        modelC.SelectedModel = firstModel;
        modelC.SendModelToFilter();
        object_menu.UpdateObjects();
        gameObject.SetActive(false);
    }


}
