using UnityEngine;

// A ghost that slides back and forth and shoves the player.
// Needs a trigger collider and a kinematic Rigidbody (the builder adds them).
public class GhostPusher : MonoBehaviour
{
    [Tooltip("Distance it travels from its start position, relative to the course (so it follows when the course is moved or rotated).")]
    public Vector3 offset = new Vector3(3.6f, 0f, 0f);
    public float period = 3f;
    [Range(0f, 1f)] public float phase = 0f;
    public float pushStrength = 9f;

    private Vector3 startLocal;
    private Vector3 lastPosition;
    private float lastPushTime = -10f;

    void Start()
    {
        startLocal = transform.localPosition;
        lastPosition = transform.position;
    }

    void Update()
    {
        // Smooth back-and-forth between start and start + offset
        float t = (Mathf.Sin((Time.time / period + phase) * Mathf.PI * 2f) + 1f) / 2f;
        lastPosition = transform.position;
        transform.localPosition = startLocal + offset * t;
    }

    void OnTriggerStay(Collider other)
    {
        if (Time.time - lastPushTime < 0.5f)
            return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.IsDead)
            return;

        lastPushTime = Time.time;

        // Push in the direction the ghost is moving, plus away from it
        Vector3 moving = transform.position - lastPosition;
        Vector3 away = player.transform.position - transform.position;
        moving.y = 0f;
        away.y = 0f;

        Vector3 direction = (moving.normalized + away.normalized).normalized;

        PlayerKnockback knockback = player.GetComponent<PlayerKnockback>();

        if (knockback == null)
            knockback = player.gameObject.AddComponent<PlayerKnockback>();

        knockback.Push(direction * pushStrength + Vector3.up * 3f);
    }
}
