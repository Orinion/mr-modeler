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

    // Called when the Tool is selected
    public override void OnSelect()
    {
        selectionC.Clear();
    }

    // Called when the Tool is unselected
    public override void OnUnSelect()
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
        if (model == null || model.isLocked || model.vertices.Count == 0) return;

        switch (selectionC.targetMode)
        {
            case TargetMode.Box:
                {
                    // Box Select
                    if (isSelecting)
                    {
                        var l = box_preview.transform.InverseTransformPoint(hand.triggerPos);
                        box_preview.UpdatePreview(l);

                        selectionC.Clear();
                        selectionC.SelectBox(box_preview.pos1, box_preview.pos2);

                        if (hand.TriggerUp)
                        {
                            Destroy(box_preview);
                            box_preview = null;
                            isSelecting = false;
                            OnSelected();
                        }
                    }
                    else
                    {
                        if (hand.TriggerDown)
                        {
                            selectionC.Clear();
                            box_preview = Instantiate(PrefabHelper.prefabs.box_prefab, transform).GetComponent<BoxPreviewHelper>();
                            box_preview.StartPreview(hand.triggerPos);
                            isSelecting = true;
                        }
                    }
                    break;
                }
            case TargetMode.Single:
                {
                    // Select Closest            
                    if (isSelecting)
                    {
                        closestPreview.transform.position = selectionC.GetClosestGlobalVector(hand.triggerPos);
                        if (hand.TriggerUp)
                        {
                            selectionC.SelectClosest(closestPreview.transform.position);
                            Destroy(closestPreview);
                            closestPreview = null;
                            isSelecting = false;
                            OnSelected();
                        }
                    }
                    else
                    {
                        if (hand.TriggerDown)
                        {
                            selectionC.Clear();
                            closestPreview = Instantiate(PrefabHelper.prefabs.highlight_prefab, transform);
                            isSelecting = true;
                        }
                    }
                    break;
                }
            case TargetMode.Multiple:
                {
                    // Select Multiple        
                    if (isSelecting)
                    {
                        var p = selectionC.GetClosestGlobalVector(hand.triggerPos);
                        if(Vector3.Distance(p, hand.triggerPos) < maxDistance)
                        {
                            selectionC.SelectClosest(p);
                        }
                        if (hand.TriggerUp)
                        {
                            isSelecting = false;
                            OnSelected();
                        }
                    }
                    else
                    {
                        if (hand.TriggerDown)
                        {
                            selectionC.Clear();
                            isSelecting = true;
                        }
                    }
                    break;
                }
        }
    }



    // Returns buttons currently used by tool and their functionality
    public override string GetButtonText()
    {
        return "Select: Trigger";
    }

}
