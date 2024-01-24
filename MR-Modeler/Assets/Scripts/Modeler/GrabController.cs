using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabController : MonoBehaviour
{
    HandPosition hand;
    ModelController modelC;
    bool isMoving = false; 
    Vector3 lastPos = Vector3.zero;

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
            if (hand.GripUp || modelC.SelectedModel == null)
            {
                isMoving = false;
                return;
            }
            var p = hand.gripPos;
            modelC.SelectedModel.transform.position += p - lastPos;
            modelC.SendModelToFilter();
            lastPos = p;
        }
        if (hand.GripDown)
        {
            isMoving = true;
            lastPos = hand.gripPos;
        }
    }
}
