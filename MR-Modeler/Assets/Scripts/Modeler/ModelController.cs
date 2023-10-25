using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelController : MonoBehaviour
{
    public List<Model> models = new List<Model>();
    public int selected = 0;

    [SerializeField]
    public GameObject modelPrefab;

    public void AddModel()
    {
        models.Add(Instantiate(modelPrefab, transform).GetComponent<Model>());
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
