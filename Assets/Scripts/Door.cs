using UnityEngine;
using UnityEngine.InputSystem;

// the gate in front of the goal
// this script only decides WHEN the door opens or closes. HOW it swings (the ease,
// the overshoot, the 92 degrees) lives in the Door_Open / Door_Close clips.
// the Animator Controller only has one bool, "Open", and SetOpen is the only
// place that writes it, so IsOpen can never be out of sync with the animator.
public class Door : MonoBehaviour
{
    // hashed once instead of hashing the string on every call
    static readonly int OpenId = Animator.StringToHash("Open");

    public Animator animator;
    public Transform player;
    public float range = 3f;        // how close you need to be to press E
    public float closeDelay = 1.5f; // time after you walk away before it closes behind you
    public GameObject hint;         // text on the HUD

    [Header("Sounds (played by the clips' Animation Events)")]
    public AudioSource source;
    public AudioClip openClip;  // latch
    public AudioClip shutClip;  // thud

    public bool IsOpen { get; private set; }
    public bool PlayerNear { get; private set; }

    float leftAt = -1f;
    bool playerWentThrough; // only auto close once the player has actually been at the door

    // every way of opening the door goes through here: the E key and the level intro
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (PauseMenu.IsPaused || player == null) return;

        PlayerNear = (player.position - transform.position).sqrMagnitude <= range * range;

        Keyboard keyboard = Keyboard.current;
        if (PlayerNear && keyboard != null && keyboard.eKey.wasPressedThisFrame)
            SetOpen(!IsOpen);

        // "E - open the gate" only while you're standing at a shut gate
        bool showHint = PlayerNear && !IsOpen;
        if (hint != null && hint.activeSelf != showHint) hint.SetActive(showHint);

        if (!IsOpen) return;

        if (PlayerNear)
        {
            playerWentThrough = true;
            leftAt = -1f;
        }
        else if (playerWentThrough)
        {
            // player walked away, wait closeDelay then shut it behind them
            if (leftAt < 0f) leftAt = Time.time;
            else if (Time.time - leftAt >= closeDelay)
            {
                playerWentThrough = false;
                SetOpen(false);
            }
        }
    }

    // called by the Animation Events inside the clips, on the exact frame
    // "door-open" is frame 1 of Door_Open (latch lets go), "door-shut" is frame 35 of Door_Close
    public void DoorSound(string id)
    {
        if (source == null) return;
        if (id == "door-open") source.PlayOneShot(openClip);
        else if (id == "door-shut") source.PlayOneShot(shutClip);
    }
}
