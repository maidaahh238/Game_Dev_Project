using UnityEngine;

/// <summary>
/// Third-person chase camera that follows the car from behind.
/// Smoothly interpolates position and look-at with configurable offsets.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -7f);
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private float lookSpeed = 12f;
    [SerializeField] private float heightDamping = 5f;

    [Header("Dynamic Camera")]
    [SerializeField] private float speedFOVEffect = 0.15f;
    [SerializeField] private float baseFOV = 60f;
    [SerializeField] private float maxFOV = 75f;

    private Camera cam;
    private CarController car;

    private void Start()
    {
        cam = GetComponent<Camera>();

        if (target == null)
        {
            var playerCar = FindFirstObjectByType<CarController>();
            if (playerCar != null)
            {
                target = playerCar.transform;
                car = playerCar;
            }
        }
        else
        {
            car = target.GetComponent<CarController>();
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Calculate desired position behind the car
        Vector3 desiredPosition = target.TransformPoint(offset);

        // Smooth follow
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Look at the car (slightly above center)
        Vector3 lookTarget = target.position + Vector3.up * 1.5f;
        Quaternion lookRotation = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, lookSpeed * Time.deltaTime);

        // Dynamic FOV based on speed
        if (cam != null && car != null)
        {
            float targetFOV = baseFOV + Mathf.Abs(car.CurrentSpeed) * speedFOVEffect;
            targetFOV = Mathf.Clamp(targetFOV, baseFOV, maxFOV);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, 3f * Time.deltaTime);
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        car = newTarget?.GetComponent<CarController>();
    }

    public void SnapToTarget()
    {
        if (target == null) return;
        transform.position = target.TransformPoint(offset);
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
