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
    public override SelectionMode[] SupportedModes => new SelectionMode[] { SelectionMode.All };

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

        // Add new model
        mc.AddModel();
        var m = mc.SelectedModel;
        m.ModelName = "new Scan";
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
        mc.SendModelToFilter();
        if(m.vertices.Count > 0)
        {
            UndoController.instance.SaveCopy();
        }
        else
            mc.RemoveSelectedModel();
        Destroy(preview);
        preview = null;
    }

    private void CreateSingleScan()
    {
        var mc = ModelController.Instance;
        // Raycasting at the controller anchor's position
        var worldCenter = goal;
        // create list of viewspace vectors
        var viewSpaceCoordinate = WorldTo2d(worldCenter);
        // Perform ray casts
        var depth = depthAccess.RaycastViewSpaceBlocking(viewSpaceCoordinate);
        var p = DepthToPosition(depth, worldCenter);
        var vp = p - worldCenter;
        mc.AddModel();
        var m = mc.SelectedModel;
        m.name = "new Scan";
        m.transform.position = worldCenter;
        if(float.IsNormal(vp.x))
            m.AddVertex(vp);
       
        mc.SendModelToFilter();
        Destroy(preview);
        preview = null;
    }

    private void SimpleBoxScan()
    {
        BoxPreviewHeper box_preview = null;
        var posMin = Vector3.Min(box_preview.pos1, box_preview.pos2);
        var posMax = Vector3.Max(box_preview.pos1, box_preview.pos2);
        var roomT = RoomMeshHelper.Instance.transform;
        bool inBounds(Vector3 pos) {
            var t = roomT.TransformPoint(pos);
            return Vector3.Min(posMin, t) == posMin
              && Vector3.Max(posMax, t) == posMax; }
        var mesh = RoomMeshHelper.Instance.meshFilter.sharedMesh;
        var mc = ModelController.Instance;
        mc.AddModel();
        var m = mc.SelectedModel;
        m.name = "BoxScan";
        foreach (var v in mesh.vertices)
        {
            if (inBounds(v) && m.FindVertex(v) == null)
                m.AddVertex(v);
        }
        var triangles = mesh.triangles.Select(i => m.FindVertex(mesh.vertices[i])).Select((elem, index) => new { elem, index })
           .GroupBy(x => x.index / 3) // create groups of 3
           .Where(x=> x.All(e => e.elem != null)) // All Vertecies exist
           .Select(x => new Vertex[] {
                          x.ElementAt(0).elem,
                          x.ElementAt(1).elem,
                          x.ElementAt(2).elem}
           ).ToList();
        foreach (var t in triangles)
            m.AddTriangle(t);
        foreach (Vertex v in m.vertices.ToArray())
            if (v.triangles.Count < 2)
                m.RemoveVertex(v);
        mc.SendModelToFilter();
        // Spawn

        Destroy(box_preview);
        box_preview = null;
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
