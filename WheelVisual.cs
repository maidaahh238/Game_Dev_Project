using UnityEngine;

/// <summary>
/// Rotates wheel visuals based on the car's speed.
/// Attach to each wheel child transform.
/// </summary>
public class WheelVisual : MonoBehaviour
{
    [SerializeField] private CarController car;
    [SerializeField] private float rotationMultiplier = 400f;
    [SerializeField] private bool isFrontWheel = false;
    [SerializeField] private float maxSteerAngle = 25f;

    private void Update()
    {
        if (car == null) return;

        // Spin wheel based on speed
        float speed = car.CurrentSpeed;
        transform.Rotate(Vector3.right, speed * rotationMultiplier * Time.deltaTime, Space.Self);

        // Front wheels also steer
        if (isFrontWheel)
        {
            float steer = Input.GetAxis("Horizontal") * maxSteerAngle;
            Vector3 euler = transform.localEulerAngles;
            euler.y = steer;
            transform.localEulerAngles = euler;
        }
    }
}
