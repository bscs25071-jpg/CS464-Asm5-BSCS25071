using System.Collections;
using UnityEngine;

public class LevelIntro : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] DoorController door;
    [SerializeField] float riseSeconds = 1.5f;   // sun 1.5 s mein upar
    [SerializeField] float doorAtSeconds = 0.9f; // door 0.9 s par khule

    void Start()
    {
        // Coroutine frame ko rokti nahi, isliye player chal sakta hai
        StartCoroutine(SunRise());
        StartCoroutine(OpenDoor());
    }

    IEnumerator SunRise()
    {
        float target = sun.intensity;   // LevelLighting ne jo set kiya (Awake mein)
        float t = 0f;
        while (t < riseSeconds)
        {
            t += Time.deltaTime;
            // SmoothStep = naram shuruaat aur naram ant
            sun.intensity = Mathf.SmoothStep(0f, target, t / riseSeconds);
            yield return null;          // agle frame tak ruko
        }
        sun.intensity = target;
    }

    IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        door.SetOpen(true);   // wahi method jo E key use karti hai
    }
}