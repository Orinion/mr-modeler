using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;

public class ScanTool : ToolInterface
{
    public override string ToolName => "Scan";
    public override bool BlockGrab() => preview != null;
    private Resolution resolution = Resolution.mid;
    int pixels => (int)resolution;
    private ScanSize distance = ScanSize.small;
    float diameter => ((int)distance) / 100f;
    float radius => ((int)distance) / 200f;
    private Vector3 goal => hand.triggerPos // start at hand
        + 0.5f * radius * hand.triggerT.forward // go f by half radius
        + hand.triggerT.up * (radius + 0.05f); // go up by radius + 5cm
    private Vector3 cameraP => cameraT.transform.position;
    [SerializeField]
    private EnvironmentDepthAccess depthAccess;
    MrMenu mr => MrMenu.instance;
    [SerializeField]
    Material line_mat;
    List<LineRenderer> lines = new List<LineRenderer>();
    Camera cameraT => mr.center_camera;
    GameObject preview = null;

    public enum Resolution : int
    {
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
    public override SelectionMode[] SupportedModes => new SelectionMode[0];
    public override TargetMode[] SupportedTargets => new TargetMode[0];

    public override void OnUpdate()
    {
        if (!mr.isMREnabled)
        {
            if (OVRInput.GetDown(OVRInput.Button.One))
            {
                mr.isMREnabled = true;
                mr.UpdateMR();
            }
            if(hand.TriggerDown)
            {
                PopupMenu.SetMessege("MR Required. Enable it with (A)");
            }
            return;
        }
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            resolution = resolution.Next();
            AudioHelper.PlayPoke();
        }
        if (OVRInput.GetDown(OVRInput.Button.Two))
        {
            distance = distance.Next();
            AudioHelper.PlayPoke();
        }
        if (hand.TriggerDown)
        {
            preview = Instantiate(PrefabHelper.prefabs.scan_prefab, transform);
            AudioHelper.PlayPoke();
            for (int i = 0; i < 4; i++)
                lines.Add(PrefabHelper.CreateLineRenderer(transform, line_mat, positionCount: 2));
        }
        if (preview)
        {
            UpdatePreview();
        }
        if (hand.TriggerUp)
        {
            CreateScan();

            Destroy(preview);
            preview = null;
            foreach (LineRenderer lr in lines)
                Destroy(lr.gameObject);
            lines.Clear();
        }
    }

    private void UpdatePreview()
    {
        preview.transform.position = goal;
        preview.transform.localScale = diameter * Vector3.one;
        preview.transform.rotation = cameraT.transform.rotation;
        var r = cameraT.transform.right;
        var u = cameraT.transform.up;
        var f = cameraT.transform.forward;
        Vector3 PosC(bool up, bool right) => cameraT.transform.position
            + r * 0.15f * (right ? 1 : -1)
            + u * 0.15f * (up ? 1 : -1);
        Vector3 PosS(bool up, bool right) => goal - f * radius
            + r * radius * (right ? 1 : -1)
            + u * radius * (up ? 1 : -1);
        lines[0].SetPositions(new Vector3[] { PosC(true, true), PosS(true, true) });
        lines[1].SetPositions(new Vector3[] { PosC(true, false), PosS(true, false) });
        lines[2].SetPositions(new Vector3[] { PosC(false, true), PosS(false, true) });
        lines[3].SetPositions(new Vector3[] { PosC(false, false), PosS(false, false) });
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
        float rPerPixel = diameter / pixels;

        // create list of viewspace vectors
        for (int y = 0; y < pixels; y++)
            for (int x = 0; x < pixels; x++)
            {
                var xdiff = up * (x * rPerPixel - radius);
                var ydiff = right * (y * rPerPixel - radius);
                var wp = scanCenter + xdiff + ydiff;
               coords.Add(wp);
            }
        List<float> results = new();
        // Perform ray casts
        try
        {
            depthAccess.RaycastViewSpaceBlocking(coords.Select(wp => WorldTo2d(wp)).ToList(), out results);
        }
        catch(ArgumentException)
        {
            PopupMenu.SetMessege("Scan failed. (Desktop?)", PopupMenu.MessageType.Error);
#if UNITY_EDITOR
            // Depthaccess not available (Desktop mode)
            // Create model to make tutorial possible
            var m2 = mc.AddModel();
            m2.ModelName = GetNewScanName();
#endif
            return;
        }
        var prevSelected = mc.Selected;
        // Add new model
        var m = mc.AddModel();
        m.ModelName = GetNewScanName();
        m.transform.position = scanCenter;

        // Add scanned positions to model
        var vs = results.Select((depth,i) => DepthToPosition(depth, coords[i])).Select((p, i) => {
            if (float.IsNaN(p.x) || float.IsInfinity(p.x)) return null;
            if (Vector3.Distance(coords[i],p) > diameter) return null;
            return m.AddVertexGlobal(p);
        } ).ToArray();
        // connect vertices to create mesh
        for (int y = 0; y + 1 < pixels; y++)
            for (int x = 0; x + 1 < pixels; x++)
            {
                /* p1-p2
                 * | / |
                 * p3-p4
                 * 
                 */
                Vertex p3 = vs[x + (y + 1) * pixels], p2 = vs[x + 1 + y * pixels];
                if (p2 == null || p3 == null) continue;
                Vertex p1 = vs[x + y * pixels], p4 = vs[x + 1 + (y + 1) * pixels];
                // check if distance too big
                if (p1 != null && p1.Distance(p3.position) < rPerPixel * 3)
                    m.AddTriangle(p1, p2, p3);
                if (p4 != null && p2.Distance(p3.position) < rPerPixel * 3)
                    m.AddTriangle(p2, p4, p3);
            }
        // Remove unconnected Ts
        foreach (var t in m.triangles.ToArray())
            if (t.ConnectedTriangles.Length == 0)
                m.RemoveTriangle(t);
        // Remove single Vs
        foreach (var v in m.vertices.ToArray())
            if(v.triangles.Count == 0) 
                m.RemoveVertex(v);

        if (m.vertices.Count > 0)
        {
            mc.UpdateMesh();
            UndoController.instance.SaveCopy();
            AudioHelper.PlayPress();
        }
        else
        {
            // Undo model creation
            mc.RemoveSelectedModel();
            mc.Selected = prevSelected;
            PopupMenu.SetMessege("No Objects found inside Cube.", PopupMenu.MessageType.Info);
        }
    }

    public override void OnUnSelect()
    {
        if(preview != null) { 
            Destroy(preview);
            preview = null;
        }
        foreach (LineRenderer lr in lines)
            Destroy(lr.gameObject);
        lines.Clear();
    }

    public override string GetInfoText()
    {
        if(!mr.isMREnabled) return "MR Required. Press (A) to enable it"; 
       
        return "Resolution: "+ resolution.ToString() + " Size: " + ((int)distance) + "cm";
    }

    public override string GetButtonText()
    {
        if (!mr.isMREnabled)
            return "Enable MR: (A)";
        if (preview)
            return "Scan: Release (Trigger), Resolution: (A), Size: (B)";
        return "Scan: Press (Trigger), Resolution: (A), Size: (B)";
    }

    public override bool RequiresModel() => false;

    public override string GetDescription()
    {
        return "This tool can create a virtual scan of a physical object. " +
            "The level of detail and size of the area that is scanned can be changed. " +
            "While trigger is pressed, the scan area is shown. The rotation is the same as that of the head. " +
            "The area inside the cube is scanned when the button is released";
    }
}
