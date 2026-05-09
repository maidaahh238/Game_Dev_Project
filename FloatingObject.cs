using UnityEngine;

/// <summary>
/// Simple utility to rotate or float objects.
/// Use on decorative items, pickups, or indicators.
/// </summary>
public class FloatingObject : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0, 30, 0);

    [Header("Floating")]
    [SerializeField] private bool enableFloat = false;
    [SerializeField] private float floatAmplitude = 0.3f;
    [SerializeField] private float floatFrequency = 1f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);

        if (enableFloat)
        {
            Vector3 pos = startPosition;
            pos.y += Mathf.Sin(Time.time * floatFrequency * Mathf.PI * 2f) * floatAmplitude;
            transform.position = pos;
        }
    }
}
