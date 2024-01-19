using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EnvironmentDepthAccess;

public class ScanTool : ToolInterface
{
    public override string ToolName => "Scan";
    private Resolution resolution = Resolution.low;
    private ScanSize distance = ScanSize.small;
    private EnvironmentDepthAccess depthAccess => Instance;
    private Vector3 goal => hand.triggerPos + hand.triggerT.forward * 0.1f;
    [SerializeField]
    Camera cameraT;
    [SerializeField]
    GameObject boxSelectPrefab;
    BoxPreviewHeper box_preview;
    GameObject preview = null;
    float last = 0f;
    public enum Resolution : int
    {
        box = 0,
        single =1,
        low = 10,
        mid = 50,
        high = 200
    }

    public enum ScanSize : int
    {
        small = 5,
        mid = 10,
        high = 45
    }
    private Vector3 WorldTo2d(Vector3 pos) => cameraT.WorldToViewportPoint(pos, Camera.MonoOrStereoscopicEye.Left);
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
            if(resolution == Resolution.box)
            {
                box_preview = Instantiate(boxSelectPrefab, transform).GetComponent<BoxPreviewHeper>();
                box_preview.StartPreview(goal);
            }
            else
                preview = Instantiate(SelectionController.Instance.VertexHighlightPrefab, transform);
        }
        if (preview)        
            preview.transform.localPosition = goal;        
        if (box_preview)
            box_preview.UpdatePreview(goal);
        if (hand.TriggerUp)
        {
            if (resolution == Resolution.box)
                SimpleBoxScan();
            else if (resolution == Resolution.single)
                CreateSingleScan();
            else
                CreateScan();
        }
    }

    private void CreateScan()
    {
        var mc = ModelController.Instance;
        // Raycasting at the controller anchor's position
        var scanCenter = goal;
        List<Vector2> coords = new List<Vector2>();
        int pixel = (int)resolution;
        float diameter = ((int)distance) / 100f; // in cm
        Vector3 up = cameraT.transform.up;
        Vector3 right = cameraT.transform.right;
        Debug.Log("T:" + up + " " + right);
        float radius = diameter / 2f;
        float rPerPixel = diameter / pixel;
        Debug.Log("R:" + rPerPixel);

        // create list of viewspace vectors
        for (int y = 0; y < pixel; y++)
            for (int x = 0; x < pixel; x++)
            {
                var xdiff = up * (x * rPerPixel - radius);
                var ydiff = right * (y * rPerPixel - radius);
                var wp = scanCenter + xdiff + ydiff;
               coords.Add(WorldTo2d(wp));
            }

        // Perform ray casts
        depthAccess.RaycastViewSpaceBlocking(coords, out List<DepthRaycastResult> results);

 
        mc.AddModel();
        var m = mc.SelectedModel;
        m.name = "new Scan";
        m.transform.position = scanCenter;

        var vs = results.Select(r => r.Position).Select(p => {
            Debug.Log(p);
            if (float.IsNaN(p.x) || float.IsInfinity(p.x)) return null;
            return m.AddVertex(m.transform.InverseTransformPoint(p));
        } ).ToArray();

        Debug.Log("C:" + coords.Count);
        Debug.Log("1."+results.First().Position);
        Debug.Log("3." + vs.First()?.position);
        for (int y = 0; y + 1 < pixel; y++)
            for (int x = 0; x + 1 < pixel; x++)
            {
                Vertex p1 = vs[x + y * pixel],p2 = vs[x + 1 + y * pixel];
                Vertex p3 = vs[x + (y + 1) * pixel], p4 = vs[x + 1 + (y + 1) * pixel];
                if (p1 != null && p2 != null && p3 != null)
                    m.AddTriangle(new Vertex[] { p1, p2, p3 });
                if (p2 != null && p4 != null && p3 != null)
                    m.AddTriangle(new Vertex[] { p2, p4, p3 });
            }
        mc.SendModelToFilter();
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
        Debug.Log("1:" + viewSpaceCoordinate);
        var r = depthAccess.RaycastViewSpaceBlocking(viewSpaceCoordinate);

        Debug.Log("2:" + r.Position);
        var vp = r.Position - worldCenter;
        mc.AddModel();
        var m = mc.SelectedModel;
        m.name = "new Scan";
        m.transform.position = worldCenter;
        if(float.IsNormal(vp.x))
            m.AddVertex(vp);
        last = vp.x;
        Debug.Log("3:" + vp);
       
        mc.SendModelToFilter();
        Destroy(preview);
        preview = null;
    }

    private void SimpleBoxScan()
    {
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
       
        return "Scan " + " Res: "+ resolution.ToString() + " Size: " + ((int)distance) + "cm" + "\n" + last.ToString();
    }

    public override string GetButtonText()
    {
        return "Scan: (Trigger), Resolution: (A), Size: (B)";
    }
}
