using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabController : MonoBehaviour
{
    HandPosition hand;
    ModelController modelC;
    Model model => modelC.SelectedModel;
    bool isMoving = false; 
    Vector3 lastPos = Vector3.zero;
    Quaternion grabRotation;

    // Start is called before the first frame update
    void Start()
    {
        hand = HandPosition.Instance;
        modelC = GetComponent<ModelController>();
    }

    // Update is called once per frame
    void Update()
    {
        // Move model position
        if (isMoving)
        {
            if (hand.GripUp || model == null)
            {
                isMoving = false;
                return;
            }
            var p = hand.gripPos;
            model.transform.position += p - lastPos;
            model.transform.rotation = hand.gripT.rotation * grabRotation;
            modelC.SendModelToFilter();
            lastPos = p;
        }
        if (hand.GripDown && model != null)
        {
            UndoController.instance.SaveCopy();
            isMoving = true;
            lastPos = hand.gripPos;
            grabRotation = Quaternion.Inverse(hand.gripT.rotation) * model.transform.rotation;
        }
    }
}
