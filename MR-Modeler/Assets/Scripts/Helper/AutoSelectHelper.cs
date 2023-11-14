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
            var dist = Controller.getClosestDistance(transform.localPosition);
            if (dist < SelectionController_Inspector.distaneStreshhold)
            {
                Controller.SelectClosest(transform.localPosition);
            }
        }
    }
}
#endif