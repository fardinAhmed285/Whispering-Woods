using UnityEngine;

// Put on the parkour root. During a run, touching the terrain (= you fell)
// sends you back to the start. Works on hilly ground.
public class FallZone : MonoBehaviour
{
    private PlayerHealth player;

    void Update()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<PlayerHealth>();
            return;
        }

        // Dying ends the run (you respawn at a campfire instead)
        if (player.IsDead)
        {
            ParkourCheckpoint.Clear();
            return;
        }

        if (ParkourCheckpoint.IsActive && IsOnTerrain())
            ParkourCheckpoint.SendPlayerBack(player);
    }

    bool IsOnTerrain()
    {
        Vector3 origin = player.transform.position + Vector3.up * 0.3f;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 0.6f,
                ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.collider is TerrainCollider;
        }

        return false;
    }
}
