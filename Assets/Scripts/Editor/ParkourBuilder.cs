using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

// Menu: Whispering Woods > Build Test Parkour
// Builds a parkour course in front of the player that adapts to the terrain:
// it is raised above every hill, fixed platforms stand on pillars down to the ground,
// and a ramp leads from the ground to the start. Saved as a prefab.
public static class ParkourBuilder
{
    const string MaterialFolder = "Assets/Materials/Parkour";
    const string PrefabPath = "Assets/Prefabs/Parkour.prefab";
    const string GhostModelPath = "Assets/Dark Ghosts FREE/Prefabs/LittleGhost_3.prefab";
    const float Clearance = 0.4f;      // min gap between a platform and the ground below
    const float RampAngle = 30f;

    enum Kind { Fixed, Moving, Falling, Timed }

    struct Piece
    {
        public string name;
        public Vector3 position;
        public Vector3 size;
        public Kind kind;
        public float timeOffset;

        public Piece(string name, Vector3 position, Vector3 size, Kind kind = Kind.Fixed, float timeOffset = 0f)
        {
            this.name = name;
            this.position = position;
            this.size = size;
            this.kind = kind;
            this.timeOffset = timeOffset;
        }
    }

    // Course layout, in local space (z = forward)
    static readonly Piece[] Course =
    {
        new Piece("Start",       new Vector3(0f, 1f,   0f),    new Vector3(4f, 0.5f, 4f)),
        new Piece("Step_1",      new Vector3(0f, 1.8f, 3.5f),  new Vector3(3f, 0.5f, 3f)),
        new Piece("Step_2",      new Vector3(0f, 2.6f, 7f),    new Vector3(2f, 0.5f, 2f)),
        // Long jump: sprint (Shift) needed
        new Piece("Long_Jump",   new Vector3(0f, 2.6f, 11f),   new Vector3(2f, 0.5f, 2f)),
        // Appearing / disappearing platforms
        new Piece("Timed_1",     new Vector3(0f, 3f,   14f),   new Vector3(2f, 0.5f, 2f), Kind.Timed, 0f),
        new Piece("Timed_2",     new Vector3(0f, 3.4f, 17f),   new Vector3(2f, 0.5f, 2f), Kind.Timed, 0.7f),
        new Piece("Timed_3",     new Vector3(0f, 3.8f, 20f),   new Vector3(2f, 0.5f, 2f), Kind.Timed, 1.4f),
        new Piece("Landing_1",   new Vector3(0f, 3.8f, 23.5f), new Vector3(3f, 0.5f, 3f)),
        // Platform shuttling left/right across the path
        new Piece("Shuttle",     new Vector3(-3f, 3.8f, 27f),  new Vector3(2.5f, 0.5f, 2.5f), Kind.Moving),
        new Piece("Landing_2",   new Vector3(0f, 3.8f, 30.5f), new Vector3(3f, 0.5f, 3f)),
        new Piece("Falling_1",   new Vector3(0f, 4.4f, 34f),   new Vector3(2.5f, 0.5f, 2.5f), Kind.Falling),
        new Piece("Falling_2",   new Vector3(0f, 5f,   37.5f), new Vector3(2.5f, 0.5f, 2.5f), Kind.Falling),
        // Low spinning bar to jump over
        new Piece("Arena",       new Vector3(0f, 5.6f, 41.5f),   new Vector3(6f, 0.5f, 6f)),
        // Narrow bridge with pushing ghosts
        new Piece("Ghost_Bridge",new Vector3(0f, 5.6f, 49f),   new Vector3(3f, 0.5f, 8f)),
        new Piece("Spike_Walk",  new Vector3(0f, 6.2f, 56f),   new Vector3(3f, 0.5f, 5f)),
        new Piece("Goal",        new Vector3(0f, 6.8f, 61.5f), new Vector3(6f, 0.5f, 6f)),
    };

    static readonly Vector3 ShuttleOffset = new Vector3(6f, 0f, 0f);

    [MenuItem("Whispering Woods/Build Test Parkour")]
    public static void Build()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Terrain terrain = Terrain.activeTerrain;

        if (player == null || terrain == null)
        {
            EditorUtility.DisplayDialog("Parkour", "Needs an object tagged Player and a Terrain in the scene.", "OK");
            return;
        }

        Material platformMat = GetMaterial("Platform", new Color(0.45f, 0.38f, 0.3f));
        Material pillarMat = GetMaterial("Pillar", new Color(0.3f, 0.28f, 0.27f));
        Material movingMat = GetMaterial("Moving", new Color(0.25f, 0.45f, 0.9f));
        Material fallingMat = GetMaterial("Falling", new Color(0.95f, 0.55f, 0.15f));
        Material timedMat = GetMaterial("Timed", new Color(0.6f, 0.3f, 0.9f));
        Material hazardMat = GetMaterial("Hazard", new Color(0.85f, 0.1f, 0.1f));

        // Root: 8 m in front of the player, facing the same way
        Vector3 forward = player.transform.forward;
        forward.y = 0f;
        forward = forward.sqrMagnitude > 0.01f ? forward.normalized : Vector3.forward;
        Quaternion rotation = Quaternion.LookRotation(forward);
        Vector3 origin = player.transform.position + forward * 8f;

        // Raise the course so every platform clears the ground under it
        float rootY = float.MinValue;

        foreach (Piece piece in Course)
        {
            List<Vector3> spots = new List<Vector3> { piece.position };

            if (piece.kind == Kind.Moving)
                spots.Add(piece.position + ShuttleOffset);

            foreach (Vector3 spot in spots)
            {
                float ground = GroundUnder(terrain, origin, rotation, spot, piece.size);
                float needed = ground - (spot.y - piece.size.y / 2f) + Clearance;
                rootY = Mathf.Max(rootY, needed);
            }
        }

        origin.y = rootY;

        GameObject root = new GameObject("Parkour");
        root.transform.SetPositionAndRotation(origin, rotation);

        GameObject course = new GameObject("Course");
        course.transform.SetParent(root.transform, false);

        LevelGate gate = root.AddComponent<LevelGate>();
        gate.hiddenUntilUnlocked = new[] { course };
        gate.requiredLitCampfires = 2;

        root.AddComponent<FallZone>();

        // Platforms (+ pillars under the fixed ones)
        foreach (Piece piece in Course)
        {
            Material mat = piece.kind == Kind.Moving ? movingMat
                         : piece.kind == Kind.Falling ? fallingMat
                         : piece.kind == Kind.Timed ? timedMat
                         : platformMat;

            GameObject block = Block(course, piece.name, piece.position, piece.size, mat);

            switch (piece.kind)
            {
                case Kind.Moving:
                    MovingPlatform shuttle = block.AddComponent<MovingPlatform>();
                    shuttle.offset = ShuttleOffset;
                    shuttle.speed = 2.5f;
                    shuttle.waitAtEnds = 0.4f;
                    break;

                case Kind.Falling:
                    block.AddComponent<FallingPlatform>().shakeTime = 0.45f;
                    break;

                case Kind.Timed:
                    block.AddComponent<TimedPlatform>().timeOffset = piece.timeOffset;
                    break;

                default:
                    Pillar(course, terrain, root.transform, piece, pillarMat);
                    break;
            }
        }

        // Low spinning bar on the Arena: jump over it
        GameObject bar = Block(course, "Spinning_Bar", new Vector3(0f, 6.05f, 41.5f), new Vector3(5.8f, 0.3f, 0.3f), hazardMat);
        MakeTrigger(bar);
        bar.AddComponent<Hazard>();
        bar.AddComponent<Rotator>().degreesPerSecond = new Vector3(0f, 110f, 0f);

        // Ghosts sliding across the bridge
        GhostPusherAt(course, root.transform, "Ghost_Pusher_1", new Vector3(-1.8f, 6.6f, 47f), 2.6f, 0f);
        GhostPusherAt(course, root.transform, "Ghost_Pusher_2", new Vector3(-1.8f, 6.6f, 51f), 2.0f, 0.5f);

        // Spikes to jump over
        GameObject spikes = Block(course, "Spikes", new Vector3(0f, 6.55f, 56f), new Vector3(3f, 0.2f, 1.3f), hazardMat);
        MakeTrigger(spikes);
        spikes.AddComponent<Hazard>();

        // Start trigger on Step_1 (the first jump), respawn on the Start platform
        GameObject respawn = new GameObject("Respawn_Point");
        respawn.transform.SetParent(course.transform, false);
        respawn.transform.localPosition = new Vector3(0f, 1.8f, 0f);

        Trigger(course, "Run_Start", new Vector3(0f, 2.6f, 3.5f), ParkourCheckpoint.Kind.Start, respawn.transform);
        Trigger(course, "Run_Finish", new Vector3(0f, 7.6f, 61.5f), ParkourCheckpoint.Kind.Finish, null);

        GameObject campfireSpot = new GameObject("Campfire_Spot (put fire here)");
        campfireSpot.transform.SetParent(course.transform, false);
        campfireSpot.transform.localPosition = new Vector3(0f, 7.05f, 62.5f);

        Ramp(course, terrain, root.transform, platformMat);

        // Save as prefab so the course lives in its own file
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        string path = AssetDatabase.GenerateUniqueAssetPath(PrefabPath);
        PrefabUtility.SaveAsPrefabAssetAndConnect(root, path, InteractionMode.UserAction);

        Undo.RegisterCreatedObjectUndo(root, "Build Test Parkour");
        Selection.activeGameObject = root;
        SceneView.lastActiveSceneView?.FrameSelected();

        Debug.Log("Parkour built and saved as " + path);
    }

    static void GhostPusherAt(GameObject parent, Transform root, string name, Vector3 local, float period, float phase)
    {
        GameObject pusher = new GameObject(name);
        pusher.transform.SetParent(parent.transform, false);
        pusher.transform.localPosition = local;

        BoxCollider zone = pusher.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.size = new Vector3(1.2f, 2f, 1.2f);

        Rigidbody body = pusher.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        GhostPusher ghost = pusher.AddComponent<GhostPusher>();
        ghost.offset = new Vector3(3.6f, 0f, 0f);
        ghost.period = period;
        ghost.phase = phase;

        // Ghost model (just the look, no AI)
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(GhostModelPath);

        if (model != null)
        {
            GameObject look = (GameObject)PrefabUtility.InstantiatePrefab(model, pusher.transform);
            look.transform.localPosition = new Vector3(0f, -1f, 0f);
            look.transform.localRotation = Quaternion.identity;
        }
    }

    // Highest ground under a platform (centre + corners + edges)
    static float GroundUnder(Terrain terrain, Vector3 origin, Quaternion rotation, Vector3 local, Vector3 size)
    {
        float highest = float.MinValue;

        for (int x = -1; x <= 1; x++)
        for (int z = -1; z <= 1; z++)
        {
            Vector3 corner = local + new Vector3(x * size.x / 2f, 0f, z * size.z / 2f);
            highest = Mathf.Max(highest, Height(terrain, origin + rotation * corner));
        }

        return highest;
    }

    static float Height(Terrain terrain, Vector3 world)
    {
        return terrain.SampleHeight(world) + terrain.transform.position.y;
    }

    static void Pillar(GameObject parent, Terrain terrain, Transform root, Piece piece, Material material)
    {
        Vector3 centre = root.TransformPoint(piece.position);
        float bottom = centre.y - piece.size.y / 2f;
        float ground = Height(terrain, centre) - 0.5f;   // sink a bit into the ground
        float height = bottom - ground;

        if (height < 0.3f)
            return;

        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pillar.name = piece.name + "_Pillar";
        pillar.transform.SetParent(parent.transform, true);
        pillar.transform.SetPositionAndRotation(new Vector3(centre.x, ground + height / 2f, centre.z), root.rotation);
        pillar.transform.localScale = new Vector3(piece.size.x * 0.6f, height, piece.size.z * 0.6f);
        pillar.GetComponent<Renderer>().sharedMaterial = material;
    }

    // Ramp from the ground up to the back edge of the Start platform
    static void Ramp(GameObject parent, Terrain terrain, Transform root, Material material)
    {
        Piece start = Course[0];
        Vector3 top = new Vector3(start.position.x, start.position.y + start.size.y / 2f, start.position.z - start.size.z / 2f);
        Vector3 topWorld = root.TransformPoint(top);

        // Find where the ramp meets the ground (the ground is not flat, so refine a few times)
        float run = 0f;

        for (int i = 0; i < 5; i++)
        {
            Vector3 foot = root.TransformPoint(top + Vector3.back * run);
            float rise = topWorld.y - Height(terrain, foot);
            run = Mathf.Max(0f, rise) / Mathf.Tan(RampAngle * Mathf.Deg2Rad);
        }

        if (run < 0.5f)
            return;

        float riseLocal = Mathf.Tan(RampAngle * Mathf.Deg2Rad) * run;
        float length = Mathf.Sqrt(run * run + riseLocal * riseLocal) + 1f;   // +1 m sinks into the ground
        const float thickness = 0.4f;

        Quaternion tilt = Quaternion.Euler(-RampAngle, 0f, 0f);
        Vector3 middle = top + new Vector3(0f, -riseLocal / 2f, -run / 2f);
        middle -= tilt * Vector3.up * (thickness / 2f);
        middle += tilt * Vector3.back * 0.5f;

        GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = "Ramp";
        ramp.transform.SetParent(parent.transform, false);
        ramp.transform.localPosition = middle;
        ramp.transform.localRotation = tilt;
        ramp.transform.localScale = new Vector3(3f, thickness, length);
        ramp.GetComponent<Renderer>().sharedMaterial = material;
    }

    static GameObject Block(GameObject parent, string name, Vector3 position, Vector3 size, Material material)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.SetParent(parent.transform, false);
        block.transform.localPosition = position;
        block.transform.localScale = size;
        block.GetComponent<Renderer>().sharedMaterial = material;
        return block;
    }

    // Trigger + kinematic Rigidbody so moving traps detect the player
    static void MakeTrigger(GameObject block)
    {
        block.GetComponent<Collider>().isTrigger = true;

        Rigidbody body = block.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    static void Trigger(GameObject parent, string name, Vector3 position, ParkourCheckpoint.Kind kind, Transform respawnPoint)
    {
        GameObject trigger = new GameObject(name);
        trigger.transform.SetParent(parent.transform, false);
        trigger.transform.localPosition = position;

        BoxCollider zone = trigger.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.size = new Vector3(2.5f, 1.5f, 2.5f);

        ParkourCheckpoint checkpoint = trigger.AddComponent<ParkourCheckpoint>();
        checkpoint.kind = kind;
        checkpoint.respawnPoint = respawnPoint;
    }

    static Material GetMaterial(string name, Color color)
    {
        string path = MaterialFolder + "/Parkour_" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material != null)
            return material;

        if (!AssetDatabase.IsValidFolder(MaterialFolder))
            AssetDatabase.CreateFolder("Assets/Materials", "Parkour");

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        material = new Material(shader);
        material.SetColor("_BaseColor", color);

        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
