using System.Collections;
using UnityEngine;

// the first two seconds of a level
// the sun comes up from 0 and the gate opens by itself, both on coroutines,
// so nothing waits on them and the player can already walk around
public class LevelIntro : MonoBehaviour
{
    public LevelLighting lighting;
    public Light sun;
    public Door door;
    public float sunRiseSeconds = 1.5f;
    public float doorAtSeconds = 0.9f;

    void Start()
    {
        StartCoroutine(SunRise());
        if (door != null) StartCoroutine(OpenDoorSoon());
    }

    IEnumerator SunRise()
    {
        float target = lighting.TargetIntensity; // set by LevelLighting in Awake
        float t = 0f;
        while (t < sunRiseSeconds)
        {
            t += Time.deltaTime;
            sun.intensity = Mathf.SmoothStep(0f, target, t / sunRiseSeconds);
            yield return null;
        }
        sun.intensity = target;
    }

    IEnumerator OpenDoorSoon()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        door.SetOpen(true); // same method the E key uses
    }
}
