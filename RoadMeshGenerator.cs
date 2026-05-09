using UnityEngine;

/// <summary>
/// Generates road mesh pieces at runtime: straight sections, turns, and ramps.
/// Creates mesh with proper UV mapping for road texture (center line, lane markings).
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class RoadMeshGenerator : MonoBehaviour
{
    [Header("Road Dimensions")]
    [SerializeField] private float width = 8f;
    [SerializeField] private float length = 10f;
    [SerializeField] private float thickness = 0.3f;

    [Header("Appearance")]
    [SerializeField] private Material roadMaterial;

    /// <summary>
    /// Generate a straight road segment.
    /// </summary>
    public void GenerateStraight(float roadWidth, float roadLength)
    {
        width = roadWidth;
        length = roadLength;

        MeshFilter meshFilter = GetComponent<MeshFilter>();
        Mesh mesh = new Mesh();

        float hw = width / 2f;

        // Top face + bottom face + side faces
        Vector3[] vertices = new Vector3[]
        {
            // Top face
            new Vector3(-hw, 0, 0),
            new Vector3(hw, 0, 0),
            new Vector3(-hw, 0, length),
            new Vector3(hw, 0, length),
            // Bottom face
            new Vector3(-hw, -thickness, 0),
            new Vector3(hw, -thickness, 0),
            new Vector3(-hw, -thickness, length),
            new Vector3(hw, -thickness, length),
        };

        Vector2[] uvs = new Vector2[]
        {
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, length / width), new Vector2(1, length / width),
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, 1), new Vector2(1, 1),
        };

        int[] triangles = new int[]
        {
            // Top
            0, 2, 1, 1, 2, 3,
            // Bottom
            4, 5, 6, 5, 7, 6,
            // Left side
            0, 4, 2, 2, 4, 6,
            // Right side
            1, 3, 5, 3, 7, 5,
            // Front
            2, 6, 3, 3, 6, 7,
            // Back
            0, 1, 4, 1, 5, 4,
        };

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;

        MeshCollider col = GetComponent<MeshCollider>();
        col.sharedMesh = mesh;

        if (roadMaterial != null)
            GetComponent<MeshRenderer>().material = roadMaterial;

        gameObject.layer = LayerMask.NameToLayer("Ground");
    }

    /// <summary>
    /// Generate a ramp segment going upward at the specified angle.
    /// </summary>
    public void GenerateRamp(float roadWidth, float roadLength, float angle)
    {
        width = roadWidth;
        length = roadLength;

        MeshFilter meshFilter = GetComponent<MeshFilter>();
        Mesh mesh = new Mesh();

        float hw = width / 2f;
        float rampHeight = Mathf.Sin(angle * Mathf.Deg2Rad) * length;
        float rampHoriz = Mathf.Cos(angle * Mathf.Deg2Rad) * length;

        Vector3[] vertices = new Vector3[]
        {
            // Bottom edge
            new Vector3(-hw, 0, 0),
            new Vector3(hw, 0, 0),
            // Top edge
            new Vector3(-hw, rampHeight, rampHoriz),
            new Vector3(hw, rampHeight, rampHoriz),
            // Bottom face (underside)
            new Vector3(-hw, -thickness, 0),
            new Vector3(hw, -thickness, 0),
            new Vector3(-hw, rampHeight - thickness, rampHoriz),
            new Vector3(hw, rampHeight - thickness, rampHoriz),
        };

        Vector2[] uvs = new Vector2[]
        {
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, length / width), new Vector2(1, length / width),
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, 1), new Vector2(1, 1),
        };

        int[] triangles = new int[]
        {
            0, 2, 1, 1, 2, 3,
            4, 5, 6, 5, 7, 6,
            0, 4, 2, 2, 4, 6,
            1, 3, 5, 3, 7, 5,
            2, 6, 3, 3, 6, 7,
            0, 1, 4, 1, 5, 4,
        };

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;

        MeshCollider col = GetComponent<MeshCollider>();
        col.sharedMesh = mesh;

        if (roadMaterial != null)
            GetComponent<MeshRenderer>().material = roadMaterial;

        gameObject.layer = LayerMask.NameToLayer("Ground");
    }
}
