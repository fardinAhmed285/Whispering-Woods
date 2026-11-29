using UnityEngine;

// Big trigger under the parkour: falling sends you back to the last
// parkour checkpoint (or Fallback Point) instead of killing you.
public class FallZone : MonoBehaviour
{
    public Transform fallbackPoint;
    public float damage = 10f;

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health == null || health.IsDead)
            return;

        Vector3 respawn = ParkourCheckpoint.LastPosition ??
            (fallbackPoint != null ? fallbackPoint.position : health.transform.position);

        CharacterController controller = health.GetComponent<CharacterController>();
        PlayerKnockback knockback = health.GetComponent<PlayerKnockback>();

        if (knockback != null)
            knockback.Stop();

        if (controller != null)
            controller.enabled = false;

        health.transform.position = respawn + Vector3.up * 0.5f;

        if (controller != null)
            controller.enabled = true;

        health.TakeDamage(damage);
        Debug.Log("Fell! Back to the last checkpoint.");
    }
}
