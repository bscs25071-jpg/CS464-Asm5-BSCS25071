using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Slots")]
    [SerializeField] Animator animator;        // door ka Animator
    [SerializeField] Transform player;         // scene wala asli Player

    [Header("Numbers")]
    [SerializeField] float closeDelay = 1.5f;  // door se door jaane ke itni der baad band
    [SerializeField] float range = 3f;         // itne meter ke andar = paas

    [Header("Test (kaam hone ke baad untick karo)")]
    [SerializeField] bool debugLogs = true;    // screen par info dikhata hai

    // "Open" naam sirf ek baar hash hota hai
    static readonly int OpenId = Animator.StringToHash("Open");

    // IsOpen ab SEEDHA Animator ki bool se aata hai.
    // Chahe door E se khule, ya tumne Animator mein tick kiya ho, ye hamesha sahi rahega.
    public bool IsOpen { get { return animator != null && animator.GetBool(OpenId); } }

    float leftAt = -1f;     // jab player range se bahar gaya (-1 = abhi andar hai)
    float dist;             // debug ke liye
    bool near;              // debug ke liye

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();

        // Tag "Player" wala object mile to wahi use karo, warna slot wala
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;

        if (animator == null) Debug.LogError("DoorController: Animator nahi mila!", this);
        if (player == null) Debug.LogError("DoorController: Player nahi mila!", this);
    }

    // Door kholne/band karne ka SIRF yahi raasta
    public void SetOpen(bool value)
    {
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (player == null || animator == null) return;

        float sqr = (player.position - transform.position).sqrMagnitude;
        near = sqr <= range * range;
        if (debugLogs) dist = Mathf.Sqrt(sqr);

        // A) E dabao aur paas ho: toggle
        if (near && Input.GetKeyDown(KeyCode.E))
        {
            SetOpen(!IsOpen);
            return;
        }

        // B) Door khula hai aur player door se door: timer chalao, phir band
        if (IsOpen && !near)
        {
            if (leftAt < 0f) leftAt = Time.time;
            if (Time.time - leftAt >= closeDelay) SetOpen(false);
        }
        else
        {
            leftAt = -1f;
        }
    }

    // Animation Event isi ko call karta hai
    public void OnDoorSound(string soundName)
    {
        Debug.Log("Door sound: " + soundName);
    }

    // Test: Play mode mein script ke title par right-click -> Test Close
    [ContextMenu("Test Close")]
    void TestClose() { SetOpen(false); }

    // Game view ke corner mein info (sirf test ke liye)
    void OnGUI()
    {
        if (!debugLogs) return;
        GUI.Label(new Rect(10, 60, 400, 25),
            "Dist: " + dist.ToString("F1") + " | near: " + near + " | IsOpen: " + IsOpen);
    }

    // Scene view mein peela circle = range
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}