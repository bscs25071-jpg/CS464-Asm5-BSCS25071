using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class LevelLighting : MonoBehaviour
{
    [System.Serializable]
    public struct LevelLook
    {
        public string moodName;
        public Color sunColor;
        [Range(0f, 2f)] public float sunIntensity;
        public Color ambientColor;
        public Color fogColor;
        [Range(0f, 0.05f)] public float fogDensity;
    }

    [Header("Row 0 = MainMenu, Rows 1-5 = Level01 to Level05")]
    public LevelLook[] looks = new LevelLook[6];
    public Light sun;

    [Header("Optional Flickering Lamp (Only assign in Level03)")]
    public Light flickerLamp;
    public float baseLampIntensity = 3.0f;
    public float flickerAmplitude = 0.5f;
    public float flickerSpeed = 3.5f;
    public float noiseSeed = 17.3f;

    public float TargetSunIntensity { get; private set; }

    void Awake()
    {
        int idx = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        LevelLook look = looks[idx];

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambientColor;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fogColor;
        RenderSettings.fogDensity = look.fogDensity;

        TargetSunIntensity = look.sunIntensity;
        if (sun != null)
        {
            sun.color = look.sunColor;
            sun.intensity = look.sunIntensity;
        }
    }

    void Update()
    {
        if (flickerLamp != null)
        {
            float noise = Mathf.PerlinNoise(noiseSeed, Time.time * flickerSpeed) * 2f - 1f;
            flickerLamp.intensity = Mathf.Max(0f, baseLampIntensity + noise * flickerAmplitude);
        }
    }
}
