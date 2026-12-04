using UnityEngine;

// coin animation with just maths, no clip and no Animator
// spin is in degrees per second (so it's the same at 30 or 120 fps),
// the bob is a sine wave, and bobPhase shifts each coin so a row isn't in step
public class PickupSpin : MonoBehaviour
{
    public Transform visual;              // the child that moves, the collider stays still
    public float degreesPerSecond = 90f;  // one turn every 4 seconds
    public float bobHeight = 0.12f;       // metres up and down
    public float bobSpeed = 1.5f;         // bobs per second
    public float bobPhase = 0f;           // radians, different on every coin (0, 1.1, 2.2 ...)

    Vector3 basePosition;

    void Awake()
    {
        basePosition = visual.localPosition;
    }

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = basePosition + Vector3.up * bob;
    }
}
