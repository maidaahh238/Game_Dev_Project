using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Spawns and animates floating clouds around the level.
/// Clouds drift slowly and respawn when out of range.
/// </summary>
public class CloudSpawner : MonoBehaviour
{
    [Header("Cloud Settings")]
    [SerializeField] private GameObject cloudPrefab;
    [SerializeField] private int cloudCount = 15;
    [SerializeField] private float spawnRadius = 200f;
    [SerializeField] private float minHeight = 30f;
    [SerializeField] private float maxHeight = 80f;
    [SerializeField] private float driftSpeed = 2f;
    [SerializeField] private float minScale = 3f;
    [SerializeField] private float maxScale = 8f;

    private List<Transform> clouds = new List<Transform>();
    private Transform player;

    private void Start()
    {
        var car = FindFirstObjectByType<CarController>();
        if (car != null) player = car.transform;

        SpawnClouds();
    }

    private void SpawnClouds()
    {
        for (int i = 0; i < cloudCount; i++)
        {
            SpawnCloud();
        }
    }

    private void SpawnCloud()
    {
        if (cloudPrefab == null) return;

        Vector3 pos = GetRandomPosition();
        GameObject cloud = Instantiate(cloudPrefab, pos, Quaternion.identity, transform);

        float scale = Random.Range(minScale, maxScale);
        cloud.transform.localScale = Vector3.one * scale;
        cloud.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

        clouds.Add(cloud.transform);
    }

    private Vector3 GetRandomPosition()
    {
        Vector3 center = player != null ? player.position : Vector3.zero;
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        float height = Random.Range(minHeight, maxHeight);

        return new Vector3(center.x + randomCircle.x, height, center.z + randomCircle.y);
    }

    private void Update()
    {
        Vector3 drift = Vector3.right * driftSpeed * Time.deltaTime;

        for (int i = clouds.Count - 1; i >= 0; i--)
        {
            if (clouds[i] == null)
            {
                clouds.RemoveAt(i);
                continue;
            }

            clouds[i].position += drift;

            // Recycle clouds that drift too far
            if (player != null)
            {
                float dist = Vector3.Distance(
                    new Vector3(clouds[i].position.x, 0, clouds[i].position.z),
                    new Vector3(player.position.x, 0, player.position.z));

                if (dist > spawnRadius * 1.5f)
                {
                    clouds[i].position = GetRandomPosition() - drift.normalized * spawnRadius;
                }
            }
        }
    }
}
