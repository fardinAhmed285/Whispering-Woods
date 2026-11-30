using UnityEngine;
using UnityEngine.AI;
using UnityEditor;

// Menu: Whispering Woods > Create Boss
// Select the final campfire in the Hierarchy first: the boss is placed 10 m
// in front of it and lights it when defeated.
public static class BossBuilder
{
    const string ModelPath = "Assets/Dark Ghosts FREE/Prefabs/LittleGhost_5.prefab";
    const string ProjectilePath = "Assets/Prefabs/Ghost Projectile.prefab";
    const float Size = 3f;

    [MenuItem("Whispering Woods/Create Boss")]
    public static void Create()
    {
        GameObject selected = Selection.activeGameObject;
        CampfireInteraction campfire = selected != null
            ? selected.GetComponentInChildren<CampfireInteraction>()
            : null;

        if (campfire == null)
        {
            EditorUtility.DisplayDialog("Create Boss",
                "Select the final campfire in the Hierarchy first (its ..._Root object).", "OK");
            return;
        }

        // Place it 10 m from the fire, on the NavMesh
        Vector3 spot = selected.transform.position + selected.transform.forward * 10f;

        if (NavMesh.SamplePosition(spot, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            spot = hit.position;

        GameObject boss = new GameObject("Boss_TheShadow");
        boss.transform.position = spot;
        boss.transform.rotation = Quaternion.LookRotation(selected.transform.position - spot);

        // Look: a ghost model, 3 times bigger
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);

        if (model != null)
        {
            GameObject look = (GameObject)PrefabUtility.InstantiatePrefab(model, boss.transform);
            look.transform.localPosition = Vector3.zero;
            look.transform.localRotation = Quaternion.identity;
            look.transform.localScale = Vector3.one * Size;
        }

        NavMeshAgent agent = boss.AddComponent<NavMeshAgent>();
        agent.radius = 1.5f;
        agent.height = 5f;
        agent.speed = 3f;

        // Solid body: blocks the player and catches their shots
        CapsuleCollider body = boss.AddComponent<CapsuleCollider>();
        body.radius = 1.5f;
        body.height = 5f;
        body.center = new Vector3(0f, 2.5f, 0f);

        EnemyHealth health = boss.AddComponent<EnemyHealth>();
        health.maxHealth = 400f;

        GameObject firePoint = new GameObject("FirePoint");
        firePoint.transform.SetParent(boss.transform, false);
        firePoint.transform.localPosition = new Vector3(0f, 3f, 1.5f);

        BossGhost ghost = boss.AddComponent<BossGhost>();
        ghost.finalCampfire = campfire;
        ghost.firePoint = firePoint.transform;
        ghost.projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectilePath);
        ghost.minionPrefab = FindMinionPrefab();

        Undo.RegisterCreatedObjectUndo(boss, "Create Boss");
        Selection.activeGameObject = boss;
        SceneView.lastActiveSceneView?.FrameSelected();

        if (ghost.minionPrefab == null)
            Debug.LogWarning("Boss created, but no ghost prefab with EnemyAI was found in Assets/Prefabs: drag one into Minion Prefab.");
        else
            Debug.Log("Boss created next to " + selected.name + ".");
    }

    // First prefab in Assets/Prefabs that has an EnemyAI (the small ghost)
    static GameObject FindMinionPrefab()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));

            if (prefab != null && prefab.GetComponent<EnemyAI>() != null)
                return prefab;
        }

        return null;
    }
}
