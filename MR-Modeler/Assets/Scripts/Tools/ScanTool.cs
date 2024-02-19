using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;

public class ScanTool : ToolInterface
{
    public override string ToolName => "Scan";
    private Resolution resolution = Resolution.low;
    int pixel => (int)resolution;
    private ScanSize distance = ScanSize.small;
    float diameter => ((int)distance) / 100f;
    float radius => ((int)distance) / 200f;
    private Vector3 goal => hand.triggerPos // start at hand
        + 0.5f * radius * hand.triggerT.forward // go f by half radius
        + hand.triggerT.up * (radius + 0.05f); // go up by radius + 5cm
    private Vector3 cameraP => cameraT.transform.position;
    [SerializeField]
    private EnvironmentDepthAccess depthAccess;
    [SerializeField]
    Camera cameraT;
    GameObject preview = null;

    public enum Resolution : int
    {
        low = 10, // 100
        mid = 22, // 484 ~ 500
        high = 33, // 999 ~ 1000
    }

    public enum ScanSize : int
    {
        small = 10,
        mid = 20,
        high = 50,
    }
    private Vector2 WorldTo2d(Vector3 pos) => cameraT.WorldToViewportPoint(pos, Camera.MonoOrStereoscopicEye.Left);
    private Vector3 DepthToPosition(float returnedDepth, Vector3 requestedPosition) => (requestedPosition - cameraP).normalized * returnedDepth + cameraP;
    public override SelectionMode[] SupportedModes => new SelectionMode[] { };

    public override void OnUpdate()
    {
        if (!MrMenu.instance.isMREnabled) return;
        if (OVRInput.GetDown(OVRInput.Button.One))
            resolution = resolution.Next();

        if (OVRInput.GetDown(OVRInput.Button.Two))
            distance = distance.Next();
        if (hand.TriggerDown)
        {
            preview = Instantiate(PrefabHelper.prefabs.scan_prefab, transform);
        }
        if (preview)
        {
            preview.transform.position = goal;
            preview.transform.localScale = diameter * Vector3.one;
            preview.transform.rotation = cameraT.transform.rotation;
        }
        if (hand.TriggerUp)
        {
            CreateScan();
        }
    }

    private string GetNewScanName()
    {
        int i = 1;
        while(modelC.models.Any(m => m.ModelName.Equals("Scan "+i)))
            i++;
        return "Scan " + i;
    }

    private void CreateScan()
    {
        var mc = ModelController.Instance;
        // Raycasting at the controller anchor's position
        var scanCenter = goal;
        List<Vector3> coords = new();
        Vector3 up = cameraT.transform.up;
        Vector3 right = cameraT.transform.right;
        float rPerPixel = diameter / pixel;

        // create list of viewspace vectors
        for (int y = 0; y < pixel; y++)
            for (int x = 0; x < pixel; x++)
            {
                var xdiff = up * (x * rPerPixel - radius);
                var ydiff = right * (y * rPerPixel - radius);
                var wp = scanCenter + xdiff + ydiff;
               coords.Add(wp);
            }
        // Perform ray casts
        depthAccess.RaycastViewSpaceBlocking(coords.Select(wp=>WorldTo2d(wp)).ToList(), out List<float> results);
        var prevSelected = mc.Selected;
        // Add new model
        mc.AddModel();
        var m = mc.SelectedModel;
        m.ModelName = GetNewScanName();
        m.transform.position = scanCenter;

        // Add scanned positions to model
        var vs = results.Select((depth,i) => DepthToPosition(depth, coords[i])).Select((p, i) => {
            if (float.IsNaN(p.x) || float.IsInfinity(p.x)) return null;
            if (Vector3.Distance(coords[i],p) > diameter) return null;
            return m.AddVertex(m.transform.InverseTransformPoint(p));
        } ).ToArray();
        // connect vertecies to create mesh
        for (int y = 0; y + 1 < pixel; y++)
            for (int x = 0; x + 1 < pixel; x++)
            {
                /* p1-p2
                 * | / |
                 * p3-p4
                 */
                Vertex p3 = vs[x + (y + 1) * pixel], p2 = vs[x + 1 + y * pixel];
                if (p2 == null || p3 == null) continue;
                Vertex p1 = vs[x + y * pixel], p4 = vs[x + 1 + (y + 1) * pixel];
                if (p1 != null)
                    m.AddTriangle(new Vertex[] { p1, p2, p3 });
                if (p4 != null)
                    m.AddTriangle(new Vertex[] { p2, p4, p3 });
            }

        if(m.vertices.Count > 0)
        {
            mc.SendModelToFilter();
            UndoController.instance.SaveCopy();
        }
        else
        {
            // Undo model creation
            mc.RemoveSelectedModel();
            mc.Selected = prevSelected;
        }
        Destroy(preview);
        preview = null;
    }

    public override void OnUnSelect()
    {
        if(preview != null) { 
            Destroy(preview);
            preview = null;
        }
    }
    public override string GetInfoText()
    {
        if(!MrMenu.instance.isMREnabled) return "MR Required"; 
       
        return "Resolution: "+ resolution.ToString() + "\nSize: " + ((int)distance) + "cm";
    }

    public override string GetButtonText()
    {
        return "Scan: (Trigger), Resolution: (A), Size: (B)";
    }

    public override bool RequiresModel() => false;

    public override string GetDescription()
    {
        return "This tool can be used to create a virtual scan of an object. " +
            "The level of detail of the scan and the size of the area that is scanned can be changed. " +
            "When trigger is pressed, the scan area is shown. Only the area inside the cube is considered. " +
            "The scan is executed when the button is released";
    }
}
