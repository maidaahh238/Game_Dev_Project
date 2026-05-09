using UnityEngine;

/// <summary>
/// Attach to the root of each level scene.
/// Automatically sets up player car, camera, UI, and environment
/// based on the level configuration.
/// </summary>
public class LevelSetup : MonoBehaviour
{
    [Header("Level Info")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private SkyController.SkyTheme skyTheme = SkyController.SkyTheme.Day;

    [Header("Spawn Point")]
    [SerializeField] private Transform playerSpawnPoint;

    [Header("References (auto-found if null)")]
    [SerializeField] private CarController playerCar;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private SkyController skyController;

    private void Awake()
    {
        // Find references
        if (playerCar == null) playerCar = FindFirstObjectByType<CarController>();
        if (cameraFollow == null) cameraFollow = FindFirstObjectByType<CameraFollow>();
        if (skyController == null) skyController = FindFirstObjectByType<SkyController>();

        // Position player at spawn
        if (playerCar != null && playerSpawnPoint != null)
        {
            playerCar.transform.position = playerSpawnPoint.position;
            playerCar.transform.rotation = playerSpawnPoint.rotation;
            playerCar.SetSpawnPoint(playerSpawnPoint.position, playerSpawnPoint.rotation);
        }

        // Setup camera
        if (cameraFollow != null && playerCar != null)
        {
            cameraFollow.SetTarget(playerCar.transform);
            cameraFollow.SnapToTarget();
        }

        // Apply sky theme
        if (skyController != null)
        {
            skyController.ApplyTheme(skyTheme);
        }

        // Set game manager level
        if (GameManager.Instance != null)
        {
            // Level number is set based on scene
        }
    }
}
