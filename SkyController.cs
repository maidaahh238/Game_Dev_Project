using UnityEngine;

/// <summary>
/// Controls the sky and ambient environment per level.
/// Handles skybox color transitions, fog, and lighting mood.
/// </summary>
public class SkyController : MonoBehaviour
{
    [Header("Sky Presets")]
    [SerializeField] private SkyPreset dayPreset;
    [SerializeField] private SkyPreset sunsetPreset;
    [SerializeField] private SkyPreset nightPreset;

    [Header("Current Settings")]
    [SerializeField] private SkyTheme currentTheme = SkyTheme.Day;

    [Header("References")]
    [SerializeField] private Light directionalLight;
    [SerializeField] private Camera mainCamera;

    public enum SkyTheme { Day, Sunset, Night }

    [System.Serializable]
    public class SkyPreset
    {
        public Color skyColor = new Color(0.53f, 0.81f, 0.98f);
        public Color horizonColor = new Color(0.85f, 0.92f, 0.97f);
        public Color ambientLight = new Color(0.6f, 0.6f, 0.7f);
        public Color directionalColor = Color.white;
        public float lightIntensity = 1f;
        public Vector3 lightRotation = new Vector3(50, -30, 0);
        public bool enableFog = false;
        public Color fogColor = Color.gray;
        public float fogDensity = 0.005f;
    }

    private void Start()
    {
        ApplyTheme(currentTheme);
    }

    public void ApplyTheme(SkyTheme theme)
    {
        SkyPreset preset = theme switch
        {
            SkyTheme.Day => dayPreset ?? GetDefaultDay(),
            SkyTheme.Sunset => sunsetPreset ?? GetDefaultSunset(),
            SkyTheme.Night => nightPreset ?? GetDefaultNight(),
            _ => GetDefaultDay()
        };

        ApplyPreset(preset);
    }

    private void ApplyPreset(SkyPreset preset)
    {
        if (mainCamera == null) mainCamera = Camera.main;

        if (mainCamera != null)
        {
            mainCamera.backgroundColor = preset.skyColor;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
        }

        RenderSettings.ambientLight = preset.ambientLight;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.fog = preset.enableFog;
        RenderSettings.fogColor = preset.fogColor;
        RenderSettings.fogDensity = preset.fogDensity;

        if (directionalLight != null)
        {
            directionalLight.color = preset.directionalColor;
            directionalLight.intensity = preset.lightIntensity;
            directionalLight.transform.rotation = Quaternion.Euler(preset.lightRotation);
        }
    }

    private SkyPreset GetDefaultDay()
    {
        return new SkyPreset
        {
            skyColor = new Color(0.53f, 0.81f, 0.98f),
            ambientLight = new Color(0.7f, 0.7f, 0.8f),
            directionalColor = new Color(1f, 0.96f, 0.84f),
            lightIntensity = 1.2f,
            lightRotation = new Vector3(50, -30, 0)
        };
    }

    private SkyPreset GetDefaultSunset()
    {
        return new SkyPreset
        {
            skyColor = new Color(0.95f, 0.55f, 0.3f),
            ambientLight = new Color(0.5f, 0.35f, 0.3f),
            directionalColor = new Color(1f, 0.7f, 0.4f),
            lightIntensity = 0.9f,
            lightRotation = new Vector3(10, -60, 0),
            enableFog = true,
            fogColor = new Color(0.9f, 0.6f, 0.4f),
            fogDensity = 0.003f
        };
    }

    private SkyPreset GetDefaultNight()
    {
        return new SkyPreset
        {
            skyColor = new Color(0.05f, 0.05f, 0.15f),
            ambientLight = new Color(0.15f, 0.15f, 0.25f),
            directionalColor = new Color(0.5f, 0.5f, 0.7f),
            lightIntensity = 0.4f,
            lightRotation = new Vector3(30, 120, 0),
            enableFog = true,
            fogColor = new Color(0.05f, 0.05f, 0.1f),
            fogDensity = 0.008f
        };
    }
}
