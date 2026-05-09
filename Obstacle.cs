using UnityEngine;

/// <summary>
/// Obstacle object (crate, barrier, barrel) that can be pushed or shattered on impact.
/// Attach to any obstacle prefab with a Rigidbody and Collider.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Obstacle : MonoBehaviour
{
    public enum ObstacleType { Pushable, Destructible, Static }

    [Header("Settings")]
    [SerializeField] private ObstacleType type = ObstacleType.Pushable;
    [SerializeField] private float hitForceMultiplier = 2f;
    [SerializeField] private float destroyDelay = 3f;

    [Header("Destructible Settings")]
    [SerializeField] private GameObject destroyedVersionPrefab;
    [SerializeField] private ParticleSystem destroyEffect;
    [SerializeField] private float minDestroySpeed = 8f;

    private Rigidbody rb;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        if (type == ObstacleType.Static)
        {
            rb.isKinematic = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        float impactSpeed = collision.relativeVelocity.magnitude;

        switch (type)
        {
            case ObstacleType.Pushable:
                // Physics handles pushing automatically
                Vector3 force = collision.relativeVelocity * hitForceMultiplier;
                rb.AddForce(force, ForceMode.Impulse);
                break;

            case ObstacleType.Destructible:
                if (impactSpeed >= minDestroySpeed)
                    Destroy();
                break;

            case ObstacleType.Static:
                // Static - car bounces off
                break;
        }
    }

    private void Destroy()
    {
        if (destroyEffect != null)
        {
            ParticleSystem effect = Instantiate(destroyEffect, transform.position, Quaternion.identity);
            UnityEngine.Object.Destroy(effect.gameObject, 3f);
        }

        if (destroyedVersionPrefab != null)
        {
            GameObject debris = Instantiate(destroyedVersionPrefab, transform.position, transform.rotation);
            UnityEngine.Object.Destroy(debris, destroyDelay);
        }

        gameObject.SetActive(false);
    }

    public void ResetObstacle()
    {
        transform.position = originalPosition;
        transform.rotation = originalRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        // Destroy if falls below the map
        if (transform.position.y < -100f)
        {
            gameObject.SetActive(false);
        }
    }
}
