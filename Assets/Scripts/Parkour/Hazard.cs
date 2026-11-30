using UnityEngine;

// Red trap. During a parkour run, touching it sends you back to the start.
// Outside a run it just deals damage. Needs a collider with Is Trigger ticked.
public class Hazard : MonoBehaviour
{
    public float damageOutsideParkour = 20f;

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.IsDead)
            return;

        if (ParkourCheckpoint.IsActive)
            ParkourCheckpoint.SendPlayerBack(player);
        else
            player.TakeDamage(damageOutsideParkour);
    }
}
