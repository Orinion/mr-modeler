#if UNITY_EDITOR
using UnityEngine;

public class AutoSelectHelper : MonoBehaviour
{
    public SelectionController Controller;

    // Update is called once per frame
    void FixedUpdate()
    {
        if(SelectionController_Inspector.autoSelect)
        {
           Controller.SelectClosest(transform.localPosition);
        }
    }
}
#endif