using UnityEngine;

public class HandPosition : MonoBehaviour
{
    public static HandPosition Instance;

    public Transform rHand;
    public Transform lHand;

    public Vector3 rPos => rHand.position;
    public Vector3 lPos => lHand.position;

    HandPosition() { Instance = this; }

    // Track first trigger pressed until released
    private bool triggerDown = false, triggerHeld = false, triggerUp = false, triggerPrimary = false;
    public Transform triggerT => triggerPrimary ? lHand : rHand;
    public Vector3 triggerPos => triggerT.position;
    public bool TriggerDown { get => triggerDown; }
    public bool TriggerUp { get => triggerUp; }

    // Track first grip pressed until released
    private bool gripDown = false, gripHeld = false, gripUp = false, gripPrimary = false;
    public Transform gripT => gripPrimary ? lHand : rHand;
    public Vector3 gripPos => gripT.position;
    public bool GripDown { get => gripDown; }
    public bool GripUp { get => gripUp; }

    void Update()
    {
        UpdateGrip();
        UpdateIndexTrigger();
    }

    private void UpdateGrip()
    {
        if (gripUp)
            gripUp = false;

        // if was  held, check if now up
        if (gripHeld)
        {
            if (gripDown)
                gripDown = false;
            if (OVRInput.GetUp(gripPrimary ? OVRInput.Button.PrimaryHandTrigger : OVRInput.Button.SecondaryHandTrigger))
            {
                gripHeld = false; gripUp = true;
            }
            return;
        }
        // else check if now down
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            gripDown = true; gripHeld = true; gripPrimary = true;
        }
        else if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            gripDown = true; gripHeld = true; gripPrimary = false;
        }
    }

    private void UpdateIndexTrigger()
    {
        if (triggerUp)
            triggerUp = false;

        // if was  held, check if now up
        if (triggerHeld)
        {
            if (triggerDown)
                triggerDown = false;
            if (OVRInput.GetUp(triggerPrimary ? OVRInput.Button.PrimaryIndexTrigger : OVRInput.Button.SecondaryIndexTrigger))
            {
                triggerHeld = false; triggerUp = true;
            }
            return;
        }
        // else check if now down
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger))
        {
            triggerDown = true; triggerHeld = true; triggerPrimary = true;
        }
        else if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            triggerDown = true; triggerHeld = true; triggerPrimary = false;
        }
    }
}
