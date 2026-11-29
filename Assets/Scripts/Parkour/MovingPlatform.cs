using UnityEngine;

// Moves back and forth between its start position and start + Offset.
// Carries the player standing on it.
public class MovingPlatform : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, 0f, 6f);
    public float speed = 2f;
    public float waitAtEnds = 1f;

    private Vector3 startPosition;
    private bool goingOut = true;
    private float waitTimer;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 target = goingOut ? startPosition + offset : startPosition;
        Vector3 before = transform.position;

        transform.position = Vector3.MoveTowards(
            before, target, speed * Time.deltaTime);

        Vector3 delta = transform.position - before;

        if (delta != Vector3.zero && PlayerOnPlatform.IsStandingOn(transform))
            PlayerOnPlatform.Player.Move(delta);

        if (transform.position == target)
        {
            goingOut = !goingOut;
            waitTimer = waitAtEnds;
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? startPosition : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(from, from + offset);
        Gizmos.DrawWireCube(from + offset, transform.lossyScale);
    }
}
