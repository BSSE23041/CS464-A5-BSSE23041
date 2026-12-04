using UnityEngine;

// makes a realtime lamp "breathe" (the campfire in level 3, the storm lamp in level 5)
// Perlin noise is smooth so it looks like a flame, Random.value just jitters
// only for Realtime lights - a baked lamp can't change after the bake
[RequireComponent(typeof(Light))]
public class LampFlicker : MonoBehaviour
{
    public float amount = 0.25f; // how much it moves, as a fraction of the base intensity
    public float speed = 3f;     // how fast the noise scrolls
    public float seed = 7.3f;    // different seed = different flicker pattern

    Light lamp;
    float baseIntensity;

    void Awake()
    {
        lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f; // -1 to 1
        lamp.intensity = baseIntensity * (1f + noise * amount);
    }
}
