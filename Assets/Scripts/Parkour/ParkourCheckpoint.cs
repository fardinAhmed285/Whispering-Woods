using UnityEngine;

// Touch it to save your spot in the parkour. Needs a trigger collider.
public class ParkourCheckpoint : MonoBehaviour
{
    public static Vector3? LastPosition { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCheckpoint()
    {
        LastPosition = null;
    }

    public static void Clear()
    {
        LastPosition = null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null)
            return;

        if (LastPosition != transform.position)
            Debug.Log("Parkour checkpoint reached.");

        LastPosition = transform.position;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 0.6f, 1f);
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
