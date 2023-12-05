using UnityEngine;

public class BoxSelectionTool : ToolInterface
{
    public override string ToolName => "Box Select";

    SelectionController controller;

    Vector3 start = Vector3.zero;

    [SerializeField]
    GameObject prefab;

    Vector3 rhand => OVRInput.GetLocalControllerPosition(OVRInput.Controller.RHand);
    GameObject preview;

    // Called when the Tool is selected
    public override void OnSelect()
    {
        controller = FindObjectOfType<SelectionController>();
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {

    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            start = rhand;
            preview = Instantiate(prefab, transform);
        }
        if(preview)
        {
            var hand = rhand;
            var posMin = Vector3.Min(start, hand);
            var posMax = Vector3.Max(start, hand);
            preview.transform.position = posMin;
            preview.transform.localScale = posMax - posMin;
            if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger))
            {
                controller.SelectBox(posMin, posMax);
                Destroy(preview);
                preview = null;
            }
        }
       
        if (OVRInput.GetDown(OVRInput.Button.One))
            controller.selectionMode = (SelectionMode)(((int)controller.selectionMode + 1) % (int)SelectionMode.NONE);        
        if (OVRInput.GetDown(OVRInput.Button.Two))
            controller.Clear();        
    }

    public override string GetInfoText()
    {
        return "BoxSelect Mode(A):" + controller.selectionMode.ToString() + " Clear(B), Selecting:"+ (preview != null).ToString() +" Selected:" + controller.SelectionCount;
    }

}