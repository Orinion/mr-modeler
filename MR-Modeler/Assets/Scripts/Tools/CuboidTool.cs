using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CuboidTool : ToolInterface
{
    BoxPreviewHelper box;

    public override string ToolName => "Cuboid";

    public override SelectionMode[] SupportedModes => new SelectionMode[0]; 

    public override string GetDescription()
    {
        return "Form a 3D cube";
    }

    // Update is called once per frame
    public override void OnUpdate()
    {
        if (model == null) return;

        if(box != null)
        {
            box.UpdatePreview(hand.triggerPos);

            if(hand.TriggerUp)
            {
                UndoController.instance.SaveCopy();

                var filter = box.GetComponentInChildren<MeshFilter>();
                var Mesh = filter.sharedMesh;
                var vs = Mesh.vertices.Select(v => filter.transform.TransformPoint(v))
                    .Select(v => model.transform.InverseTransformPoint(v)).
                    Select(v => model.AddVertex(v)).ToArray();
                var triangles = Mesh.triangles.Select(i => vs[i]).Select((elem, index) => new { elem, index })
                    .GroupBy(x => x.index / 3) // create groups of 3
                    .Select(x => new Vertex[] {
                                  x.ElementAt(0).elem,
                                  x.ElementAt(1).elem,
                                  x.ElementAt(2).elem
                    });
                foreach(var tri in triangles)                
                    model.AddTriangle(tri);
                modelC.SendModelToFilter();
                Destroy(box);
                box = null;
            }
        }
        else if (hand.TriggerDown)
        {
            box = Instantiate(PrefabHelper.prefabs.box_prefab, transform).GetComponent<BoxPreviewHelper>();
            box.StartPreview(hand.triggerPos);
        }
    }
}
