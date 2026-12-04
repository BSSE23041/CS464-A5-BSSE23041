using UnityEngine;

// coin pickup
// the sound is played by the SfxPlayer and not by the coin, otherwise
// it would get cut off when the coin is switched off
// (the spinning moved to PickupSpin in assignment 5)
public class Pickup : MonoBehaviour
{
    public int points = 10;
    public AudioClip pickupClip;

    bool taken;

    void OnTriggerEnter(Collider other)
    {
        if (taken || !other.CompareTag("Player")) return;
        taken = true;

        if (SfxPlayer.Instance != null) SfxPlayer.Instance.Play(pickupClip);
        // the sparkle comes from the pool now, it used to be Instantiate here
        if (EffectPool.Instance != null) EffectPool.Instance.Play(transform.position);
        if (LevelManager.Instance != null) LevelManager.Instance.AddScore(points);

        // switched off instead of Destroy, so there's nothing for the GC to clean up
        gameObject.SetActive(false);
    }
}
