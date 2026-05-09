#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility for quickly creating game objects with correct
/// components, materials, and layers. Access via Tools menu.
/// </summary>
public class SkyRoadTools : EditorWindow
{
    [MenuItem("Tools/Sky Road Racer/Create Road Segment")]
    static void CreateRoadSegment()
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "RoadSegment";
        road.transform.localScale = new Vector3(8f, 0.3f, 10f);
        road.layer = LayerMask.NameToLayer("Default");

        // Apply dark gray material
        var renderer = road.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = new Color(0.25f, 0.25f, 0.25f);

        Selection.activeGameObject = road;
        SceneView.lastActiveSceneView?.FrameSelected();
    }

    [MenuItem("Tools/Sky Road Racer/Create Ramp")]
    static void CreateRamp()
    {
        GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = "WoodenRamp";
        ramp.transform.localScale = new Vector3(6f, 0.2f, 15f);
        ramp.transform.rotation = Quaternion.Euler(-30f, 0, 0);

        var renderer = ramp.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = new Color(0.55f, 0.35f, 0.17f);

        Selection.activeGameObject = ramp;
    }

    [MenuItem("Tools/Sky Road Racer/Create Crate Obstacle")]
    static void CreateCrate()
    {
        GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crate.name = "WoodenCrate";
        crate.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
        crate.tag = "Obstacle";

        var rb = crate.AddComponent<Rigidbody>();
        rb.mass = 5f;

        crate.AddComponent<Obstacle>();

        var renderer = crate.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = new Color(0.76f, 0.6f, 0.34f);

        Selection.activeGameObject = crate;
    }

    [MenuItem("Tools/Sky Road Racer/Create Barrier")]
    static void CreateBarrier()
    {
        GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrier.name = "Barrier";
        barrier.transform.localScale = new Vector3(2f, 1f, 0.5f);

        var renderer = barrier.GetComponent<Renderer>();
        var mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.8f, 0.2f, 0.2f);
        renderer.material = mat;

        var rb = barrier.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        var obstacle = barrier.AddComponent<Obstacle>();

        Selection.activeGameObject = barrier;
    }

    [MenuItem("Tools/Sky Road Racer/Create Checkpoint")]
    static void CreateCheckpoint()
    {
        GameObject cp = new GameObject("Checkpoint");
        var col = cp.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(8f, 4f, 1f);

        cp.AddComponent<Checkpoint>();

        // Visual indicator
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Plane);
        visual.name = "CheckerPattern";
        visual.transform.SetParent(cp.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.Euler(90, 0, 0);
        visual.transform.localScale = new Vector3(0.8f, 1f, 0.4f);

        var renderer = visual.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = Color.white;

        // Remove collider from visual
        DestroyImmediate(visual.GetComponent<Collider>());

        // Spawn point
        GameObject spawn = new GameObject("SpawnPoint");
        spawn.transform.SetParent(cp.transform);
        spawn.transform.localPosition = new Vector3(0, 0, 2f);

        Selection.activeGameObject = cp;
    }

    [MenuItem("Tools/Sky Road Racer/Create Warning Sign")]
    static void CreateWarningSign()
    {
        GameObject sign = new GameObject("WarningSign");

        // Post
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "Post";
        post.transform.SetParent(sign.transform);
        post.transform.localScale = new Vector3(0.1f, 1.5f, 0.1f);
        post.transform.localPosition = new Vector3(0, 1.5f, 0);
        var postRenderer = post.GetComponent<Renderer>();
        postRenderer.material = new Material(Shader.Find("Standard"));
        postRenderer.material.color = Color.gray;

        // Sign face
        GameObject face = GameObject.CreatePrimitive(PrimitiveType.Cube);
        face.name = "SignFace";
        face.transform.SetParent(sign.transform);
        face.transform.localScale = new Vector3(1.2f, 1.2f, 0.05f);
        face.transform.localPosition = new Vector3(0, 3f, 0);
        face.transform.localRotation = Quaternion.Euler(0, 0, 45);
        var faceRenderer = face.GetComponent<Renderer>();
        faceRenderer.material = new Material(Shader.Find("Standard"));
        faceRenderer.material.color = new Color(1f, 0.2f, 0.2f);

        Selection.activeGameObject = sign;
    }

    [MenuItem("Tools/Sky Road Racer/Create Player Car (Placeholder)")]
    static void CreatePlayerCar()
    {
        // Car body
        GameObject car = new GameObject("PlayerCar");
        car.tag = "Player";
        car.layer = LayerMask.NameToLayer("Default");

        // Body
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(car.transform);
        body.transform.localScale = new Vector3(1.6f, 0.8f, 2.5f);
        body.transform.localPosition = new Vector3(0, 0.5f, 0);
        var bodyRenderer = body.GetComponent<Renderer>();
        bodyRenderer.material = new Material(Shader.Find("Standard"));
        bodyRenderer.material.color = new Color(0.4f, 0.9f, 0.4f); // Green
        DestroyImmediate(body.GetComponent<Collider>());

        // Cabin
        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Cabin";
        cabin.transform.SetParent(car.transform);
        cabin.transform.localScale = new Vector3(1.4f, 0.6f, 1.2f);
        cabin.transform.localPosition = new Vector3(0, 1.1f, -0.2f);
        var cabinRenderer = cabin.GetComponent<Renderer>();
        cabinRenderer.material = new Material(Shader.Find("Standard"));
        cabinRenderer.material.color = new Color(0.9f, 0.95f, 0.95f);
        DestroyImmediate(cabin.GetComponent<Collider>());

        // Wheels
        string[] wheelNames = { "WheelFL", "WheelFR", "WheelBL", "WheelBR" };
        Vector3[] wheelPositions = {
            new Vector3(-0.7f, 0.15f, 0.8f),
            new Vector3(0.7f, 0.15f, 0.8f),
            new Vector3(-0.7f, 0.15f, -0.8f),
            new Vector3(0.7f, 0.15f, -0.8f)
        };

        for (int i = 0; i < 4; i++)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = wheelNames[i];
            wheel.transform.SetParent(car.transform);
            wheel.transform.localPosition = wheelPositions[i];
            wheel.transform.localScale = new Vector3(0.35f, 0.15f, 0.35f);
            wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
            var wheelRenderer = wheel.GetComponent<Renderer>();
            wheelRenderer.material = new Material(Shader.Find("Standard"));
            wheelRenderer.material.color = new Color(0.15f, 0.15f, 0.15f);
            DestroyImmediate(wheel.GetComponent<Collider>());
        }

        // Main collider
        var boxCol = car.AddComponent<BoxCollider>();
        boxCol.center = new Vector3(0, 0.6f, 0);
        boxCol.size = new Vector3(1.6f, 1.2f, 2.5f);

        // Rigidbody
        var rb = car.AddComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 2f;

        // Car controller
        car.AddComponent<CarController>();

        Selection.activeGameObject = car;
        SceneView.lastActiveSceneView?.FrameSelected();
    }

    [MenuItem("Tools/Sky Road Racer/Create Cloud")]
    static void CreateCloud()
    {
        GameObject cloud = new GameObject("Cloud");

        // Create cloud from overlapping spheres
        for (int i = 0; i < 4; i++)
        {
            GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            puff.name = "Puff_" + i;
            puff.transform.SetParent(cloud.transform);
            float x = Random.Range(-1.5f, 1.5f);
            float y = Random.Range(-0.3f, 0.3f);
            float z = Random.Range(-0.5f, 0.5f);
            puff.transform.localPosition = new Vector3(x, y, z);
            float scale = Random.Range(1f, 2f);
            puff.transform.localScale = Vector3.one * scale;

            var renderer = puff.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = Color.white;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            DestroyImmediate(puff.GetComponent<Collider>());
        }

        Selection.activeGameObject = cloud;
    }

    [MenuItem("Tools/Sky Road Racer/Setup Scene")]
    static void SetupScene()
    {
        // Create essential scene objects
        if (FindFirstObjectByType<GameManager>() == null)
        {
            var gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }

        if (FindFirstObjectByType<UIManager>() == null)
        {
            var ui = new GameObject("UIManager");
            ui.AddComponent<UIManager>();
        }

        if (FindFirstObjectByType<CloudSpawner>() == null)
        {
            var clouds = new GameObject("CloudSpawner");
            clouds.AddComponent<CloudSpawner>();
        }

        if (FindFirstObjectByType<SkyController>() == null)
        {
            var sky = new GameObject("SkyController");
            sky.AddComponent<SkyController>();
        }

        if (FindFirstObjectByType<AudioManager>() == null)
        {
            var audio = new GameObject("AudioManager");
            audio.AddComponent<AudioManager>();
        }

        Debug.Log("Scene setup complete! Use other tools to add track pieces.");
    }
}
#endif
