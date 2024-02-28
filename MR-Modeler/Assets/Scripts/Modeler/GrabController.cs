using UnityEngine;

public class GrabController : MonoBehaviour
{
    HandPosition hand => HandPosition.Instance;
    ModelController modelC => ModelController.Instance;
    Model model => modelC.SelectedModel;
    ToolInterface tool => ToolController.instance.currentTool;
    bool isMoving = false; 
    Vector3 grabOffset = Vector3.zero;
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
            model.transform.position = hand.gripT.rotation * grabOffset + hand.gripPos;
            model.transform.rotation = hand.gripT.rotation * grabRotation;
            modelC.UpdateMesh();
        }
        if (hand.GripDown && CanGrab)
        {
            UndoController.instance.SaveCopy();
            isMoving = true;
            grabOffset = Quaternion.Inverse(hand.gripT.rotation) * (model.transform.position - hand.gripPos);
            grabRotation = Quaternion.Inverse(hand.gripT.rotation) * model.transform.rotation;
        }
    }
}
