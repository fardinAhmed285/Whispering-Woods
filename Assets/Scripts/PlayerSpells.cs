using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// Put on PlayerArmature, next to PlayerMagicAttack.
// T: triple shot. R: blast that hurts every ghost around you.
public class PlayerSpells : MonoBehaviour
{
    [Header("Triple Shot (T)")]
    public float tripleShotDamage = 10f;
    [Tooltip("Distance between the 3 parallel shots.")]
    public float shotSpacing = 0.6f;
    public float tripleShotCooldown = 3f;

    [Header("Blast (R)")]
    public float blastRadius = 6f;
    public float blastDamage = 25f;
    public float blastPush = 4f;
    public float blastCooldown = 8f;
    public Color blastColor = new Color(0.4f, 1f, 0.8f);
    [Tooltip("Optional: a particle effect spawned when you cast the blast.")]
    public GameObject blastEffect;

    private PlayerMagicAttack magicAttack;
    private float tripleShotTimer;
    private float blastTimer;

    void Start()
    {
        // Reuse the projectile and fire point set on PlayerMagicAttack
        magicAttack = GetComponent<PlayerMagicAttack>();
    }

    void Update()
    {
        tripleShotTimer -= Time.deltaTime;
        blastTimer -= Time.deltaTime;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.tKey.wasPressedThisFrame && tripleShotTimer <= 0f)
        {
            TripleShot();
            tripleShotTimer = tripleShotCooldown;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame && blastTimer <= 0f)
        {
            Blast();
            blastTimer = blastCooldown;
        }
    }

    // Fires 3 parallel projectiles: centre, left and right
    void TripleShot()
    {
        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        ShootProjectile(Vector3.zero, forward);
        ShootProjectile(-right * shotSpacing, forward);
        ShootProjectile(right * shotSpacing, forward);
    }

    void ShootProjectile(Vector3 sideOffset, Vector3 direction)
    {
        Vector3 start = magicAttack.firePoint.position + sideOffset;

        GameObject projectile = Instantiate(
            magicAttack.projectilePrefab,
            start,
            Quaternion.LookRotation(direction));

        GhostProjectile magic = projectile.GetComponent<GhostProjectile>();
        magic.damage = tripleShotDamage;
        magic.speed = magicAttack.projectileSpeed;
        magic.LaunchAtEnemyPoint(start + direction * magicAttack.attackRange);
    }

    // Damages every ghost within blastRadius
    void Blast()
    {
        StartCoroutine(BlastRing());

        if (blastEffect != null)
        {
            GameObject effect = Instantiate(blastEffect, transform.position, Quaternion.identity);
            Destroy(effect, 2f);
        }

        foreach (EnemyHealth ghost in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            float distance = Vector3.Distance(transform.position, ghost.transform.position);

            if (distance <= blastRadius)
            {
                StartCoroutine(PushGhost(ghost.GetComponent<NavMeshAgent>()));
                ghost.TakeDamage(blastDamage);
            }
        }
    }

    // Slides the ghost away from the player over 0.2 seconds
    IEnumerator PushGhost(NavMeshAgent ghost)
    {
        if (ghost == null)
            yield break;

        Vector3 direction = ghost.transform.position - transform.position;
        direction.y = 0f;
        Vector3 push = direction.normalized * blastPush;

        float duration = 0.2f;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            if (ghost == null)
                yield break;

            ghost.Move(push * Time.deltaTime / duration);
            yield return null;
        }
    }

    // Visual: a glowing ring that grows to blastRadius and fades out
    IEnumerator BlastRing()
    {
        GameObject ringObject = new GameObject("BlastRing");
        ringObject.transform.position = transform.position + Vector3.up * 0.5f;

        LineRenderer ring = ringObject.AddComponent<LineRenderer>();
        ring.material = new Material(Shader.Find("Sprites/Default"));
        ring.useWorldSpace = false;
        ring.loop = true;
        ring.positionCount = 40;
        ring.widthMultiplier = 0.3f;

        Light glow = ringObject.AddComponent<Light>();
        glow.color = blastColor;

        float duration = 0.4f;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float progress = time / duration;
            float radius = blastRadius * progress;

            // Place the points of the circle
            for (int i = 0; i < ring.positionCount; i++)
            {
                float angle = i * 2f * Mathf.PI / ring.positionCount;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius);
            }

            // Fade out
            Color color = blastColor;
            color.a = 1f - progress;
            ring.startColor = color;
            ring.endColor = color;

            glow.range = radius * 2f;
            glow.intensity = 5f * (1f - progress);

            yield return null;
        }

        Destroy(ringObject);
    }

    // Shows the cooldowns in the bottom-left corner
    void OnGUI()
    {
        string triple = tripleShotTimer > 0f ? Mathf.CeilToInt(tripleShotTimer) + "s" : "ready";
        string blast = blastTimer > 0f ? Mathf.CeilToInt(blastTimer) + "s" : "ready";

        GUI.Box(new Rect(20, Screen.height - 80, 220, 25), "T  Triple shot: " + triple);
        GUI.Box(new Rect(20, Screen.height - 50, 220, 25), "R  Blast: " + blast);
    }
}
