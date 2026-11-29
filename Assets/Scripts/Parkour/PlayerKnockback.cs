using UnityEngine;

// Lets traps push the player (the CharacterController ignores physics forces).
// Added automatically by Hazard if missing.
public class PlayerKnockback : MonoBehaviour
{
    public float drag = 6f;

    private CharacterController controller;
    private Vector3 velocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void Push(Vector3 force)
    {
        velocity = force;
    }

    void Update()
    {
        if (controller == null || !controller.enabled)
            return;

        if (velocity.sqrMagnitude < 0.01f)
            return;

        controller.Move(velocity * Time.deltaTime);
        velocity = Vector3.Lerp(velocity, Vector3.zero, drag * Time.deltaTime);
    }

    public void Stop()
    {
        velocity = Vector3.zero;
    }
}
