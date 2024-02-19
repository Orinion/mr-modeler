using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

public class RadialToolMenu : MonoBehaviour
{
    [SerializeField]
    GameObject radial_menu;
    [SerializeField]
    Toggle[] toggles;
    bool isHidden = false;
    [SerializeField]
    RectTransform Pointer;

    [SerializeField]
    protected ScrollRect ToolsList;
    [SerializeField]
    protected RectTransform contentPanel;
    ToolController toolController => ToolController.instance;
    int selected = -1;

    // Start is called before the first frame update
    void Start()
    {
        Assert.IsTrue(toggles.Length == 8);
        for (int i = 0; i < 8; i++)
        {
            var n = toolController.tools[i].ToolName;
            toggles[i].GetComponentInChildren<TMP_Text>().text = n;
        }
    }

    private int GetAngleIndex(float angle)
    {
        const float apf = 360f / 8f; // angle corresponding to each field
        float angle_s = (angle + apf/2 + 360) % 360; // in 0..360
        return (int)(angle_s / apf); // in 0..7
    }

    private int GetVectorIndex(Vector2 input)
    {
        float angle = Vector2.SignedAngle(input, new Vector2(0, 1));
        return GetAngleIndex(angle);
    }

    public void SnapTo(RectTransform target)
    {
        var t = ToolsList.transform;
        var y = (t.InverseTransformPoint(contentPanel.position)
                - t.InverseTransformPoint(target.position)).y;
        contentPanel.anchoredPosition = new Vector2(contentPanel.anchoredPosition.x, y - 20f);             
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        if (input == Vector2.zero || !toolController.isSelected)
        {
            if (isHidden) return;
            radial_menu.SetActive(false);
            isHidden = true;
            if (selected > -1)
            {
                toolController.Select(selected);
                if(toolController.currentTool != null)
                    SnapTo(contentPanel.GetComponentsInChildren<Toggle>()[selected].GetComponent<RectTransform>());
            }
            return;
        }
      
        if(isHidden)
        {
            isHidden = false;
            selected = -1;
            radial_menu.SetActive(true);
        }
        Pointer.localPosition = 100 * input;
        if (input.sqrMagnitude < 0.7f) return;
        var index = GetVectorIndex(input);
        if (index == -1)  return;
        selected = index;
        toggles[index].isOn = true;
    }
}
