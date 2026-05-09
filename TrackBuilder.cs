using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Procedurally generates track segments including road pieces,
/// ramps, platforms, and obstacle placements for each level.
/// Attach to an empty GameObject in the scene.
/// </summary>
public class TrackBuilder : MonoBehaviour
{
    [Header("Road Prefabs")]
    [SerializeField] private GameObject straightRoadPrefab;
    [SerializeField] private GameObject turnRoadPrefab;
    [SerializeField] private GameObject rampPrefab;
    [SerializeField] private GameObject platformPrefab;

    [Header("Obstacle Prefabs")]
    [SerializeField] private GameObject cratePrefab;
    [SerializeField] private GameObject barrierPrefab;
    [SerializeField] private GameObject warningSignPrefab;

    [Header("Decoration Prefabs")]
    [SerializeField] private GameObject treePrefab;
    [SerializeField] private GameObject buildingPrefab;
    [SerializeField] private GameObject castlePrefab;

    [Header("Checkpoint Prefabs")]
    [SerializeField] private GameObject checkpointPrefab;
    [SerializeField] private GameObject finishLinePrefab;

    [Header("Track Settings")]
    [SerializeField] private float roadWidth = 8f;
    [SerializeField] private float segmentLength = 10f;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    /// <summary>
    /// Build a level track from a LevelData configuration.
    /// Call this from a LevelLoader or directly in the scene.
    /// </summary>
    public void BuildTrack(LevelData levelData)
    {
        ClearTrack();

        Vector3 currentPos = levelData.startPosition;
        Quaternion currentRot = Quaternion.identity;
        Vector3 forward = Vector3.forward;

        foreach (var segment in levelData.segments)
        {
            switch (segment.type)
            {
                case SegmentType.Straight:
                    SpawnStraight(currentPos, currentRot, segment.length);
                    currentPos += forward * segment.length;
                    break;

                case SegmentType.TurnLeft:
                    SpawnTurn(currentPos, currentRot, -90f);
                    currentRot *= Quaternion.Euler(0, -90f, 0);
                    forward = currentRot * Vector3.forward;
                    currentPos += forward * segmentLength;
                    break;

                case SegmentType.TurnRight:
                    SpawnTurn(currentPos, currentRot, 90f);
                    currentRot *= Quaternion.Euler(0, 90f, 0);
                    forward = currentRot * Vector3.forward;
                    currentPos += forward * segmentLength;
                    break;

                case SegmentType.RampUp:
                    SpawnRamp(currentPos, currentRot, segment.rampAngle, segment.length);
                    float height = Mathf.Sin(segment.rampAngle * Mathf.Deg2Rad) * segment.length;
                    float horizontalDist = Mathf.Cos(segment.rampAngle * Mathf.Deg2Rad) * segment.length;
                    currentPos += forward * horizontalDist + Vector3.up * height;
                    break;

                case SegmentType.Platform:
                    SpawnPlatform(currentPos, currentRot, segment.platformSize);
                    break;

                case SegmentType.Obstacle:
                    SpawnObstacle(currentPos, currentRot, segment.obstacleType);
                    currentPos += forward * 2f; // Small gap after obstacle
                    break;

                case SegmentType.Checkpoint:
                    SpawnCheckpoint(currentPos, currentRot, false);
                    break;

                case SegmentType.FinishLine:
                    SpawnCheckpoint(currentPos, currentRot, true);
                    break;

                case SegmentType.Decoration:
                    SpawnDecoration(currentPos, currentRot, segment.decorationType);
                    break;
            }
        }
    }

    private void SpawnStraight(Vector3 pos, Quaternion rot, float length)
    {
        if (straightRoadPrefab == null) return;

        int segments = Mathf.CeilToInt(length / segmentLength);
        Vector3 forward = rot * Vector3.forward;

        for (int i = 0; i < segments; i++)
        {
            Vector3 segPos = pos + forward * (i * segmentLength);
            var obj = Instantiate(straightRoadPrefab, segPos, rot, transform);
            spawnedObjects.Add(obj);
        }
    }

    private void SpawnTurn(Vector3 pos, Quaternion rot, float angle)
    {
        if (turnRoadPrefab == null) return;

        var obj = Instantiate(turnRoadPrefab, pos, rot, transform);
        if (angle < 0) obj.transform.localScale = new Vector3(-1, 1, 1);
        spawnedObjects.Add(obj);
    }

    private void SpawnRamp(Vector3 pos, Quaternion rot, float angle, float length)
    {
        if (rampPrefab == null) return;

        Quaternion rampRot = rot * Quaternion.Euler(-angle, 0, 0);
        var obj = Instantiate(rampPrefab, pos, rampRot, transform);
        obj.transform.localScale = new Vector3(1, 1, length / segmentLength);
        spawnedObjects.Add(obj);

        // Warning signs on either side
        if (warningSignPrefab != null)
        {
            Vector3 right = rot * Vector3.right;
            SpawnAt(warningSignPrefab, pos + right * (roadWidth * 0.6f), rot);
            SpawnAt(warningSignPrefab, pos - right * (roadWidth * 0.6f), rot);
        }
    }

    private void SpawnPlatform(Vector3 pos, Quaternion rot, Vector2 size)
    {
        if (platformPrefab == null) return;

        var obj = Instantiate(platformPrefab, pos, rot, transform);
        obj.transform.localScale = new Vector3(size.x, 1, size.y);
        spawnedObjects.Add(obj);
    }

    private void SpawnObstacle(Vector3 pos, Quaternion rot, string obstacleType)
    {
        GameObject prefab = null;

        switch (obstacleType)
        {
            case "crate":
                prefab = cratePrefab;
                break;
            case "barrier":
                prefab = barrierPrefab;
                break;
            default:
                prefab = cratePrefab;
                break;
        }

        if (prefab != null)
        {
            SpawnAt(prefab, pos + Vector3.up * 0.5f, rot);
        }
    }

    private void SpawnCheckpoint(Vector3 pos, Quaternion rot, bool isFinish)
    {
        GameObject prefab = isFinish ? finishLinePrefab : checkpointPrefab;
        if (prefab != null)
        {
            SpawnAt(prefab, pos, rot);
        }
    }

    private void SpawnDecoration(Vector3 pos, Quaternion rot, string decoType)
    {
        GameObject prefab = null;

        switch (decoType)
        {
            case "tree":
                prefab = treePrefab;
                break;
            case "building":
                prefab = buildingPrefab;
                break;
            case "castle":
                prefab = castlePrefab;
                break;
        }

        if (prefab != null)
            SpawnAt(prefab, pos, rot);
    }

    private GameObject SpawnAt(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        var obj = Instantiate(prefab, pos, rot, transform);
        spawnedObjects.Add(obj);
        return obj;
    }

    public void ClearTrack()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null) Destroy(obj);
        }
        spawnedObjects.Clear();
    }
}

/// <summary>
/// Defines the layout of a single track level.
/// </summary>
[System.Serializable]
public class LevelData
{
    public string levelName;
    public Vector3 startPosition;
    public TrackSegment[] segments;
}

public enum SegmentType
{
    Straight,
    TurnLeft,
    TurnRight,
    RampUp,
    Platform,
    Obstacle,
    Checkpoint,
    FinishLine,
    Decoration
}

[System.Serializable]
public class TrackSegment
{
    public SegmentType type;
    public float length = 10f;
    public float rampAngle = 30f;
    public Vector2 platformSize = new Vector2(10, 10);
    public string obstacleType = "crate";
    public string decorationType = "tree";
}
