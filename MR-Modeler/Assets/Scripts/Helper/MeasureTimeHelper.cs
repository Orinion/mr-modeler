using UnityEngine;

public class MeasureTimeHelper
{
    float startTime = 0f;
    public MeasureTimeHelper() { StartTimer(); }
    // Start is called before the first frame update
    public void StartTimer()
    {
        startTime = Time.realtimeSinceStartup;
    }

    // Update is called once per frame
    public float GetTime()
    {
        return Time.realtimeSinceStartup - startTime;
    }

    public void LogTime(string prefix)
    {
        Debug.Log(prefix + ": " + GetTime().ToString("0.00"));
    }

    public void LogTimeAndRestert(string prefix)
    {
        LogTime(prefix);
        StartTimer();
    }
}
