using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] Animator animator;      // door ka Animator
    [SerializeField] float closeDelay = 1.5f; // itni der baad band hoga
    [SerializeField] float range = 3f;        // player itne meter ke andar ho to E kaam kare
    [SerializeField] Transform player;

    // IMPORTANT: naam ko sirf EK baar hash karo, har frame string mat banao
    static readonly int OpenId = Animator.StringToHash("Open");

    public bool IsOpen { get; private set; }
    float leftAt = -1f; // jab player range se nikla uska time

    // Door kholne/band karne ka SIRF yahi ek raasta hai.
    // E key, lever, intro, sab isi ko call karein.
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        bool near = (player.position - transform.position).sqrMagnitude <= range * range;

        // E dabao + paas ho -> toggle
        if (near && Input.GetKeyDown(KeyCode.E))
            SetOpen(!IsOpen);

        // Khula hai aur player door se door chala gaya -> 1.5 s baad band
        if (IsOpen && !near)
        {
            if (leftAt < 0f) leftAt = Time.time;
            if (Time.time - leftAt >= closeDelay) SetOpen(false);
        }
        else leftAt = -1f;
    }

    // Animation Event isi ko call karta hai (clip se, script se nahi)
    public void OnDoorSound(string soundName)
    {
        // Yahan apna AudioManager call karo, jaise:
        // AudioManager.Instance.PlaySFX(soundName);
        Debug.Log("Door sound: " + soundName);
    }
}
