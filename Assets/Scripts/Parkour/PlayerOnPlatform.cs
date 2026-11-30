using UnityEngine;

// Shared helper: is the player standing on this object?
public static class PlayerOnPlatform
{
    static CharacterController player;

    public static CharacterController Player
    {
        get
        {
            if (player == null)
            {
                GameObject found = GameObject.FindGameObjectWithTag("Player");

                if (found != null)
                    player = found.GetComponentInParent<CharacterController>();
            }

            return player;
        }
    }

    public static bool IsStandingOn(Transform platform)
    {
        CharacterController cc = Player;

        if (cc == null || !cc.enabled)
            return false;

        Vector3 origin = cc.transform.position + Vector3.up * 0.2f;

        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 0.6f,
                ~0, QueryTriggerInteraction.Ignore))
            return false;

        return hit.transform == platform || hit.transform.IsChildOf(platform);
    }
}
