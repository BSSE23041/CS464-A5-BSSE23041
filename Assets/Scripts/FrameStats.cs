using TMPro;
using Unity.Profiling;
using UnityEngine;

// little overlay in the corner of the HUD: frame time, batches and GC bytes
// it reads the same counters the Profiler shows, so the numbers in my README come from here
// "GC Allocated In Frame" only exists in the editor and Development Builds,
// so in a normal build this just hides itself
public class FrameStats : MonoBehaviour
{
    public TMP_Text label;
    public float refreshesPerSecond = 4f; // only rebuild the text 4 times a second

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;

    float nextRefresh;
    float timeSum;
    int frames;
    float worst;

    void Awake()
    {
#if !(DEVELOPMENT_BUILD || UNITY_EDITOR)
        gameObject.SetActive(false);
#endif
    }

    void OnEnable()
    {
        // names have to be spelt exactly, a wrong one just reads 0 with no error
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        // unscaled so it still works on the pause screen
        float ms = Time.unscaledDeltaTime * 1000f;
        timeSum += ms;
        frames++;
        if (ms > worst) worst = ms;

        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + 1f / refreshesPerSecond;

        float average = frames > 0 ? timeSum / frames : 0f;

        // SetText with numbers doesn't make a new string, so the overlay
        // isn't the allocation it is trying to measure
        label.SetText("Frame {0:1} ms  (worst {1:1})\nBatches {2}\nGC alloc {3} B",
            average, worst, batches.LastValue, gcAlloc.LastValue);

        timeSum = 0f;
        frames = 0;
        worst = 0f;
    }
}
