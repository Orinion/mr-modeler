using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BoxPreviewHeper : MonoBehaviour
{
    [HideInInspector]
    public Vector3 pos1 = Vector3.zero, pos2 = Vector3.zero;

    public void StartPreview(Vector3 pos)
    {
        pos1 = pos;
        transform.localScale = Vector3.zero;
    }

    public void UpdatePreview(Vector3 pos)
    {
        pos2 = pos;

        var posMin = Vector3.Min(pos1, pos2);
        var posMax = Vector3.Max(pos1, pos2);

        transform.position = posMin;
        transform.localScale = posMax - posMin;
    }

    void OnDestroy() { 
        if(gameObject != null)
            Destroy(gameObject);
    }

}
