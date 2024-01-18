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
    private bool triggerDown = false, triggerHeld = false, triggerUp = false, primary = false;
    public Transform triggerT => primary ? lHand : rHand;
    public Vector3 triggerPos => primary ? lPos : rPos;

    public bool TriggerDown { get => triggerDown; }
    public bool TriggerUp { get => triggerUp; }

    void Update()
    {
        // Reset triggerDown/Up from last frame
        if (triggerDown)
            triggerDown = false;
        if (triggerUp)
            triggerUp = false;

        // if was  held, check if now up
        if (triggerHeld) { 
            if (OVRInput.GetUp(primary ? OVRInput.Button.PrimaryIndexTrigger : OVRInput.Button.SecondaryIndexTrigger))
            {
                triggerHeld = false; triggerUp = true;                
            }
            return;
        }
        // else check if now down
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger))
        {
            triggerDown = true; triggerHeld = true; primary = true;
        }
        else if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            triggerDown = true; triggerHeld = true; primary = false;
        }                 
    }
}
