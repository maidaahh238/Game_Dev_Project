using UnityEngine;

/// <summary>
/// Manages game audio: engine sounds, collision SFX, ambient music,
/// and UI sounds. Engine pitch scales with car speed.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource engineSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Engine Settings")]
    [SerializeField] private float minPitch = 0.5f;
    [SerializeField] private float maxPitch = 2.0f;
    [SerializeField] private float pitchSmoothSpeed = 5f;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip collisionClip;
    [SerializeField] private AudioClip checkpointClip;
    [SerializeField] private AudioClip finishClip;
    [SerializeField] private AudioClip countdownClip;

    private CarController playerCar;
    private float targetPitch;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        playerCar = FindFirstObjectByType<CarController>();

        if (engineSource != null)
        {
            engineSource.loop = true;
            engineSource.Play();
        }

        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.volume = 0.3f;
        }
    }

    private void Update()
    {
        UpdateEnginePitch();
    }

    private void UpdateEnginePitch()
    {
        if (engineSource == null || playerCar == null) return;

        float speedNormalized = Mathf.Abs(playerCar.CurrentSpeed) / 25f;
        targetPitch = Mathf.Lerp(minPitch, maxPitch, speedNormalized);

        engineSource.pitch = Mathf.Lerp(engineSource.pitch, targetPitch, pitchSmoothSpeed * Time.deltaTime);
        engineSource.volume = Mathf.Lerp(0.3f, 0.8f, speedNormalized);
    }

    public void PlayCollision(float impactForce)
    {
        if (sfxSource != null && collisionClip != null)
        {
            float volume = Mathf.Clamp01(impactForce / 20f);
            sfxSource.PlayOneShot(collisionClip, volume);
        }
    }

    public void PlayCheckpoint()
    {
        if (sfxSource != null && checkpointClip != null)
            sfxSource.PlayOneShot(checkpointClip);
    }

    public void PlayFinish()
    {
        if (sfxSource != null && finishClip != null)
            sfxSource.PlayOneShot(finishClip);
    }

    public void PlayCountdown()
    {
        if (sfxSource != null && countdownClip != null)
            sfxSource.PlayOneShot(countdownClip);
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
            musicSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
            sfxSource.volume = volume;
    }
}
