using UnityEngine;

public class BoxPreviewHelper : MonoBehaviour
{
    [HideInInspector]
    public Vector3 pos1 = Vector3.zero, pos2 = Vector3.zero;
    public Vector3 Min => Vector3.Min(pos1, pos2);
    public Vector3 Max => Vector3.Max(pos1, pos2);

    public void StartPreview(Vector3 pos)
    {
        pos1 = pos;
        transform.localScale = Vector3.zero;
    }

    public void UpdatePreview(Vector3 pos)
    {
        pos2 = pos;
        transform.position = Min;
        transform.localScale = (Max - Min);
    }

    void OnDestroy() { 
        if(gameObject != null)
            Destroy(gameObject);
    }

}
