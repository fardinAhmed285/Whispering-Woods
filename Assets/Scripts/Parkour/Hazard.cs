using UnityEngine;

// Trap: hurts the player and pushes them away on contact.
// Needs a collider with Is Trigger ticked.
public class Hazard : MonoBehaviour
{
    public float damage = 10f;
    public float pushStrength = 10f;
    public float upwardPush = 4f;
    public float hitCooldown = 1f;

    private float lastHitTime = -10f;

    void OnTriggerEnter(Collider other)
    {
        TryHit(other);
    }

    void OnTriggerStay(Collider other)
    {
        TryHit(other);
    }

    void TryHit(Collider other)
    {
        if (Time.time - lastHitTime < hitCooldown)
            return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health == null || health.IsDead)
            return;

        lastHitTime = Time.time;
        health.TakeDamage(damage);

        Vector3 away = health.transform.position - transform.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.01f)
            away = -health.transform.forward;

        PlayerKnockback knockback = health.GetComponent<PlayerKnockback>();

        if (knockback == null)
            knockback = health.gameObject.AddComponent<PlayerKnockback>();

        knockback.Push(away.normalized * pushStrength + Vector3.up * upwardPush);
    }
}
