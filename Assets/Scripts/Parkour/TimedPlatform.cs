using UnityEngine;

// Appears and disappears in a loop. Blinks just before vanishing.
// Time Offset = delay: give each next platform a bigger offset to make a wave.
public class TimedPlatform : MonoBehaviour
{
    public float visibleTime = 2f;
    public float hiddenTime = 1.5f;
    public float timeOffset = 0f;
    public float warningTime = 0.6f;

    private Collider[] colliders;
    private Renderer[] renderers;

    void Start()
    {
        colliders = GetComponentsInChildren<Collider>();
        renderers = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        float cycle = visibleTime + hiddenTime;
        float t = Mathf.Repeat(Time.time - timeOffset, cycle);

        bool solid = t < visibleTime;
        bool warning = solid && t > visibleTime - warningTime;
        bool blinkOff = warning && Mathf.Repeat(Time.time * 8f, 1f) < 0.5f;

        foreach (Collider col in colliders)
            col.enabled = solid;

        foreach (Renderer r in renderers)
            r.enabled = solid && !blinkOff;
    }
}
