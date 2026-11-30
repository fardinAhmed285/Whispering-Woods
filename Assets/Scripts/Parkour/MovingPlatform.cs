using UnityEngine;

// Moves back and forth between its start position and start + Offset
// (relative to its parent, so it follows when the course is moved or rotated).
// Carries the player standing on it.
public class MovingPlatform : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, 0f, 6f);
    public float speed = 2f;
    public float waitAtEnds = 1f;

    private Vector3 startLocal;
    private bool goingOut = true;
    private float waitTimer;

    void Start()
    {
        startLocal = transform.localPosition;
    }

    void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 target = goingOut ? startLocal + offset : startLocal;
        Vector3 before = transform.position;

        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition, target, speed * Time.deltaTime);

        Vector3 delta = transform.position - before;

        if (delta != Vector3.zero && PlayerOnPlatform.IsStandingOn(transform))
            PlayerOnPlatform.Player.Move(delta);

        if (transform.localPosition == target)
        {
            goingOut = !goingOut;
            waitTimer = waitAtEnds;
        }
    }

    void OnDrawGizmosSelected()
    {
        Transform parent = transform.parent;
        Vector3 from = transform.position;
        Vector3 to = parent != null
            ? parent.TransformPoint((Application.isPlaying ? startLocal : transform.localPosition) + offset)
            : from + offset;

        if (Application.isPlaying && parent != null)
            from = parent.TransformPoint(startLocal);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireCube(to, transform.lossyScale);
    }
}
