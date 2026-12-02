using UnityEngine;

public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;               // sirf dikhne wala child
    [SerializeField] float degreesPerSecond = 90f;   // 4 s mein poora chakkar
    [SerializeField] float bobHeight = 0.12f;        // upar neeche kitna
    [SerializeField] float bobSpeed = 1.5f;          // 1 second mein kitni baar
    public float bobPhase;                           // har coin ka alag (0, 1.1, 2.2 ...)

    Vector3 startLocalPos;

    void Awake()
    {
        startLocalPos = visual.localPosition;
        bobPhase = transform.position.x * 1.1f;
    }

    void Update()
    {
        // deltaTime se multiply: 30 fps ho ya 120, speed same rahegi
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);

        // sine khud upar-neeche palatta hai; phase se coins ek saath nahi hilte
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = startLocalPos + new Vector3(0f, bob, 0f);
    }
}