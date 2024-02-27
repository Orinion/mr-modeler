using UnityEditor;
using UnityEngine;
/**
* Abstract class for a tool to that uses selection.
**/
public abstract class SelectToolInterface : ToolInterface
{
    private GameObject closestPreview;
    private BoxPreviewHelper box_preview;
    private float maxDistance = 0.01f;
    protected bool isSelecting = false;
    protected TargetMode targetMode;
    protected SelectionMode selectionMode;
    public override bool BlockGrab() => isSelecting;
    public override TargetMode[] SupportedTargets { get => new TargetMode[] { TargetMode.Single, TargetMode.Multiple, TargetMode.Box}; }

    // Called when the Tool is selected
    public override void OnSelect()
    {
        selectionC.Clear();
        targetMode = selectionC.targetMode;
        selectionMode = selectionC.selectionMode;
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
    {
        ClearPreview();
    }

    protected void ClearPreview()
    {
        if (closestPreview)
        {
            Destroy(closestPreview);
            closestPreview = null;
        }
        if (box_preview)
        {
            Destroy(box_preview);
            box_preview = null;
        }
    }

    // Override this to handle selections
    protected abstract void OnSelected();

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (model == null || !model.CanBeModified || model.vertices.Count == 0) return;

        switch (selectionC.selectionMode)
        {
            case SelectionMode.Faces:
                modelC.DrawOnlyBorder = true;
                break;
            case SelectionMode.Triangles:
                modelC.DrawOnlyBorder = false;
                break;
        }
        if (!isSelecting && hand.TriggerDown)
        {
            selectionC.Clear();
            isSelecting = true;
            targetMode = selectionC.targetMode;
            selectionMode = selectionC.selectionMode;
            AudioHelper.PlayPoke();
            switch (selectionC.targetMode)
            {
                case TargetMode.Box:
                    box_preview = Instantiate(PrefabHelper.prefabs.box_prefab, transform).GetComponent<BoxPreviewHelper>();
                    box_preview.StartPreview(hand.triggerPos);
                    break;
                case TargetMode.Single:
                    closestPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
                    break;
            }
        }
        if (isSelecting)
        {
            bool endSelection = hand.TriggerUp || selectionC.targetMode != targetMode || selectionMode != selectionC.selectionMode;
            switch (selectionC.targetMode)
            {
                case TargetMode.Box: {
                        box_preview.UpdatePreview(hand.triggerPos);
                        selectionC.Clear();
                        selectionC.SelectBox(box_preview.pos1, box_preview.pos2);                   
                        break;
                    }
                case TargetMode.Single: {
                        // Select Closest    
                        closestPreview.transform.position = selectionC.GetClosestGlobalVector(hand.triggerPos);
                        selectionC.Clear();
                        selectionC.SelectClosest(closestPreview.transform.position);                 
                        break;
                    }
                case TargetMode.Multiple:
                    {
                        // Select Multiple
                        if (selectionC.getClosestDistanceGlobal(hand.triggerPos) < maxDistance)
                            selectionC.SelectClosest(hand.triggerPos);                         
                        break;
                    }
            }
            if (endSelection)
            {
                isSelecting = false;
                OnSelected(); 
                ClearPreview();
            }

        }
    }



    // Returns buttons currently used by tool and their functionality
    public override string GetButtonText()
    {
        return "Select: Trigger";
    }

}
