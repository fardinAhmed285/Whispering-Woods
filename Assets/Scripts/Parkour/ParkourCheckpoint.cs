using UnityEngine;

// Start: touching it starts the run (failing sends you back to Respawn Point).
// Finish: touching it ends the run.
// Needs a trigger collider.
public class ParkourCheckpoint : MonoBehaviour
{
    public enum Kind { Start, Finish }

    public Kind kind = Kind.Start;

    [Tooltip("Start only: where you go back to when you fail.")]
    public Transform respawnPoint;

    public static Vector3? RespawnPosition { get; private set; }
    public static bool IsActive => RespawnPosition != null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRun()
    {
        RespawnPosition = null;
    }

    public static void Clear()
    {
        RespawnPosition = null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null)
            return;

        if (kind == Kind.Start)
        {
            if (!IsActive)
                Debug.Log("Parkour started!");

            RespawnPosition = respawnPoint != null ? respawnPoint.position : transform.position;
        }
        else
        {
            if (IsActive)
                Debug.Log("Parkour complete!");

            Clear();
        }
    }

    // Failed: back to the start of the course
    public static void SendPlayerBack(PlayerHealth player)
    {
        if (!IsActive)
            return;

        Vector3 target = RespawnPosition.Value;
        Clear();

        PlayerKnockback knockback = player.GetComponent<PlayerKnockback>();

        if (knockback != null)
            knockback.Stop();

        CharacterController controller = player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.transform.position = target;

        if (controller != null)
            controller.enabled = true;

        Debug.Log("Failed! Back to the start.");
    }

    void OnDrawGizmos()
    {
        Gizmos.color = kind == Kind.Start ? Color.cyan : Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
