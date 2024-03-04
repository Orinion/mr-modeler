using Parabox.CSG;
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
    Model model => modelC.SelectedModel;
    Model firstModel;
    ObjectSelectionMenu object_menu => ObjectSelectionMenu.instance;
    CombineOperations selectedOperation = CombineOperations.Merge;

    [SerializeField]
    Sprite[] CombineIcons;

    public enum CombineOperations
    {
        Merge,
        Union,
        Subtract,
        Intersect
    }

    private void Awake()
    {
        confirm.onClick.AddListener(Combine);
        foreach (Transform c in CombineMethods.transform) Destroy(c.gameObject);
        foreach (CombineOperations operation in Enum.GetValues(typeof(CombineOperations)))
        {
            var t = Instantiate(PrefabHelper.prefabs.image_toggle_prefab, 
                CombineMethods.transform).GetComponent<Toggle>();
            t.GetComponentInChildren<TMP_Text>().text = operation.ToString();
            t.transform.GetChild(1).GetComponent<Image>().sprite = CombineIcons[(int)operation];
            t.isOn = operation == selectedOperation;
            t.group = CombineMethods;
            t.onValueChanged.AddListener(value => { if(value) selectedOperation = operation; });
        }

    }

    private void OnEnable()
    {
        firstModel = model;
        if (firstModel == null)
        {
            gameObject.SetActive(false);
            PopupMenu.SetMessege("No Model selected");
            return;
        }
        FirstSelected.text = firstModel.ModelName;

    }

    private void FixedUpdate()
    {
        PrefabHelper.prefabs.UpdateInteractable(confirm, firstModel != model && model != null);
    }

    void Combine()
    {
        var m1 = firstModel;
        var m2 = model;
        Model m3 = null;
        if (m1 == m2 || m2 == null || m1 == null)
        {
            PopupMenu.SetMessege("Selected a different model than " + m1?.ModelName + " on the left");
            return;
        };

        switch(selectedOperation)
        {
            case CombineOperations.Merge:
                var nv = m2.vertices.Select(v => m1.AddVertexGlobal(v.GlobalPosition(m2))).ToArray();
                foreach (Triangle t in m2.triangles)
                    m1.AddTriangle(t.Vertecies.Select(v => nv[v.index]).ToArray());
                break;
            case CombineOperations.Union:
                var result_union = CSG.Union(m1.gameObject, m2.gameObject);
                m3 = modelC.AddModel();
                m3.meshFilter.sharedMesh = result_union.mesh;
                break;
            case CombineOperations.Intersect:
                var result_intersect = CSG.Intersect(m1.gameObject, m2.gameObject);
                m3 = modelC.AddModel();
                m3.meshFilter.sharedMesh = result_intersect.mesh;
                break;
            case CombineOperations.Subtract:
                var result_substract = CSG.Subtract(m1.gameObject, m2.gameObject);
                m3 = modelC.AddModel();
                m3.meshFilter.sharedMesh = result_substract.mesh;
                break;
        }
        if(m3 == null)
            modelC.RemoveSelectedModel();
        else
        {
            m1.isVisible = false;
            m2.isVisible = false;
            m3.ModelName = selectedOperation.ToString();
            modelC.LoadModelFromFilter();
            m3.Recenter();
            PopupMenu.SetMessege(m3.ModelName + " Created, other models hidden", PopupMenu.MessageType.Info);
            modelC.UpdateMesh(m1);
            modelC.UpdateMesh(m2);
        }
        modelC.SelectedModel = m3 != null ? m3 : firstModel;
        modelC.UpdateMesh();
        object_menu.UpdateObjects();
        gameObject.SetActive(false);
    }


}
