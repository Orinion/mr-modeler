using System;
using System.Collections;
using System.Collections.Generic;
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

    ModelController modelC;
    Model selectedModel => modelC.SelectedModel;
    Model firstModel;
    ObjectSelectionMenu object_menu => FindAnyObjectByType<ObjectSelectionMenu>();
    CombineOperations selectedOperation;
    public enum CombineOperations
    {
        Merge,
        //Cut
    }

    private void Awake()
    {
        modelC = ModelController.Instance;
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
        if(firstModel == null)
        {
            gameObject.SetActive(false);
            return;
        }
        firstModel = selectedModel;
        FirstSelected.text = firstModel.ModelName;
    }

    void Combine()
    {
        var m1 = firstModel;
        var m2 = selectedModel;
        if (m1 == m2 || m2 == null) return;

        switch(selectedOperation)
        {
            case CombineOperations.Merge:
                foreach (Vertex v in m2.vertices)
                    v.position = m1.transform.InverseTransformPoint(v.GlobalPosition(m2));
                foreach (Triangle t in m2.triangles)
                    m1.AddTriangle(t.Vertecies);
                break;
        }

        modelC.RemoveSelectedModel();
        object_menu.UpdateObjects();
        gameObject.SetActive(false);
    }


}
