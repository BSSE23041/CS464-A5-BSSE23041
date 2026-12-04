using UnityEngine;

// goes on the sparkle prefab. the particle system's Stop Action is set to Callback
// so when it finishes it hands itself back to the pool instead of being destroyed
[RequireComponent(typeof(ParticleSystem))]
public class PooledEffect : MonoBehaviour
{
    [HideInInspector] public EffectPool pool;

    ParticleSystem particles;

    void Awake()
    {
        particles = GetComponent<ParticleSystem>();
    }

    public void Play()
    {
        particles.Clear();
        particles.Play();
    }

    void OnParticleSystemStopped()
    {
        if (pool != null) pool.Return(this);
        else gameObject.SetActive(false);
    }
}
