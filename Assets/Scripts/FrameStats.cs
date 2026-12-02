using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;
    string text = "";          // string baar baar naya nahi banana
    float nextUpdate;
    float frameMs;

    void OnEnable()
    {
        // NAAM BILKUL SAHI likhna, ghalat naam par 0 aata hai aur error bhi nahi
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();   // zaroor dispose karo
        gcAlloc.Dispose();
    }

    void Update()
    {
        frameMs = Time.unscaledDeltaTime * 1000f;

        // sirf 4 baar ek second mein text banao (0.25 s)
        if (Time.unscaledTime >= nextUpdate)
        {
            nextUpdate = Time.unscaledTime + 0.25f;
            text = $"Frame {frameMs:F1} ms\nBatches {batches.LastValue}\nGC {gcAlloc.LastValue} B";
        }
    }

    void OnGUI() { GUI.Label(new Rect(10, 10, 300, 80), text); }
}