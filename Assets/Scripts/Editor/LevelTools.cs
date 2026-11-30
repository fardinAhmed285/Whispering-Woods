using UnityEngine;
using UnityEditor;

// Menu: Whispering Woods > Create Play Area / Create Fog Gate
public static class LevelTools
{
    const string MistPath = "Assets/Materials/MistMaterial.mat";

    // A 250 x 250 m playable area in the corner of the map where the game starts
    [MenuItem("Whispering Woods/Create Play Area")]
    public static void CreatePlayArea()
    {
        Terrain terrain = Terrain.activeTerrain;

        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Play Area", "No Terrain in the scene.", "OK");
            return;
        }

        Vector3 center = terrain.transform.position + new Vector3(125f, 0f, 125f);
        center.y = terrain.SampleHeight(center) + terrain.transform.position.y;

        GameObject area = new GameObject("PlayArea");
        area.transform.position = center;
        area.AddComponent<PlayAreaBounds>();

        Undo.RegisterCreatedObjectUndo(area, "Create Play Area");
        Select(area);
    }

    // A fog wall in the middle of the Scene view, facing the camera.
    // Move / stretch it to block a passage, then set Required Lit Campfires.
    [MenuItem("Whispering Woods/Create Fog Gate")]
    public static void CreateFogGate()
    {
        SceneView view = SceneView.lastActiveSceneView;
        Terrain terrain = Terrain.activeTerrain;

        if (view == null || terrain == null)
        {
            EditorUtility.DisplayDialog("Fog Gate", "Open the Scene view, with a Terrain in the scene.", "OK");
            return;
        }

        Vector3 position = view.pivot;
        position.y = terrain.SampleHeight(position) + terrain.transform.position.y;

        Vector3 facing = view.camera.transform.forward;
        facing.y = 0f;
        facing = facing.sqrMagnitude > 0.01f ? facing.normalized : Vector3.forward;

        GameObject gate = new GameObject("FogGate");
        gate.transform.SetPositionAndRotation(position, Quaternion.LookRotation(facing));

        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "FogWall";
        wall.transform.SetParent(gate.transform, false);
        wall.transform.localPosition = new Vector3(0f, 3f, 0f);
        wall.transform.localScale = new Vector3(16f, 10f, 0.5f);

        Material mist = AssetDatabase.LoadAssetAtPath<Material>(MistPath);

        if (mist != null)
            wall.GetComponent<Renderer>().sharedMaterial = mist;

        LevelGate levelGate = gate.AddComponent<LevelGate>();
        levelGate.requiredLitCampfires = 1;
        levelGate.removedWhenUnlocked = new[] { wall };

        Undo.RegisterCreatedObjectUndo(gate, "Create Fog Gate");
        Select(gate);
    }

    static void Select(GameObject obj)
    {
        Selection.activeGameObject = obj;
        SceneView.lastActiveSceneView?.FrameSelected();
    }
}
