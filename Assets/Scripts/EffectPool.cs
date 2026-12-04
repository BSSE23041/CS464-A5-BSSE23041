using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// pool for the coin sparkle
// before this every coin did Instantiate on pickup and the particles destroyed
// themselves, which made garbage and a spike. now they are all made at Start,
// switched off, and reused. nothing gets destroyed so nothing gets collected.
public class EffectPool : MonoBehaviour
{
    public static EffectPool Instance { get; private set; }

    public PooledEffect prefab;
    public int prewarm = 8; // more than the most coins in any level (7)

    readonly Stack<PooledEffect> free = new Stack<PooledEffect>();

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        for (int i = 0; i < prewarm; i++)
            free.Push(Make());
        StartCoroutine(WarmUp());
    }

    // the pool alone didn't fix my worst frame: the frame after the first coin was
    // still ~11 ms because that's the first time a sparkle is ever DRAWN, and the
    // GPU sets up its shader right then. so one sparkle is drawn for two frames while
    // the level opens, hidden under the floor, and handed straight back
    IEnumerator WarmUp()
    {
        Camera cam = Camera.main;
        if (cam == null || free.Count == 0) yield break;
        PooledEffect item = free.Pop();
        item.transform.position = cam.transform.position + cam.transform.forward * 22f; // past the floor
        item.gameObject.SetActive(true);
        item.Play();
        yield return null;
        yield return null;
        Return(item);
    }

    PooledEffect Make()
    {
        PooledEffect item = Instantiate(prefab, transform);
        item.pool = this;
        item.gameObject.SetActive(false);
        return item;
    }

    public void Play(Vector3 position)
    {
        PooledEffect item = free.Count > 0 ? free.Pop() : Make();
        item.transform.position = position;
        item.gameObject.SetActive(true);
        item.Play();
    }

    public void Return(PooledEffect item)
    {
        item.gameObject.SetActive(false);
        free.Push(item);
    }
}
