using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabController : MonoBehaviour
{
    HandPosition hand => HandPosition.Instance;
    ModelController modelC => ModelController.Instance;
    Model model => modelC.SelectedModel;
    ToolInterface tool => ToolController.instance.currentTool;
    bool isMoving = false; 
    Vector3 lastPos = Vector3.zero;
    Quaternion grabRotation;
    bool CanGrab => model != null && model.CanBeModified && (tool == null || !tool.BlockGrab());

 
    // Update is called once per frame
    void Update()
    {
        // Move model position
        if (isMoving)
        {
            if (hand.GripUp || !CanGrab)
            {
                isMoving = false;
                return;
            }
            var p = hand.gripPos;
            model.transform.position += p - lastPos;
            model.transform.rotation = hand.gripT.rotation * grabRotation;
            modelC.UpdateMesh();
            lastPos = p;
        }
        if (hand.GripDown && CanGrab)
        {
            UndoController.instance.SaveCopy();
            //model.Recenter();
            isMoving = true;
            lastPos = hand.gripPos;
            grabRotation = Quaternion.Inverse(hand.gripT.rotation) * model.transform.rotation;
        }
    }
}
