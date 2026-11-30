using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// The big ghost of the final level. Needs a NavMeshAgent and EnemyHealth
// (use Whispering Woods > Create Boss to set it up).
//
// Phase 1 (100-60%): volleys of straight shots (dodge sideways) and shockwaves (jump over).
// Phase 2 (60-30%): also summons small ghosts.
// Phase 3 (< 30%): faster, attacks more often, double shockwaves.
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyHealth))]
public class BossGhost : MonoBehaviour
{
    public string bossName = "The Shadow";

    [Header("Fight")]
    public float activationRange = 22f;
    public float preferredDistance = 9f;
    public float attackInterval = 3f;
    [Tooltip("Lights itself when the boss is defeated.")]
    public CampfireInteraction finalCampfire;

    [Header("Volley (dodge sideways)")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public int volleyCount = 3;
    public float volleySpread = 12f;
    public float projectileSpeed = 9f;
    public float projectileDamage = 12f;

    [Header("Shockwave (jump over it)")]
    public float shockwaveDamage = 20f;
    public float shockwaveSpeed = 9f;
    public float shockwaveMaxRadius = 22f;
    public Color shockwaveColor = new Color(0.7f, 0.2f, 1f);

    [Header("Minions (phase 2 and 3)")]
    public GameObject minionPrefab;
    public int minionsPerSummon = 2;

    private NavMeshAgent agent;
    private EnemyHealth health;
    private Animator animator;
    private Transform player;
    private PlayerHealth playerHealth;
    private CharacterController playerController;
    private Transform arenaCenter;
    private float normalBaseOffset;

    private bool fightStarted;
    private bool busy;
    private float attackTimer = 2f;
    private int phase = 1;
    private readonly List<GameObject> activeRings = new List<GameObject>();
    private string banner;
    private float bannerTimer;

    float HealthPercent => health.currentHealth / health.maxHealth;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();
        animator = GetComponentInChildren<Animator>();
        normalBaseOffset = agent.baseOffset;

        playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth != null)
        {
            player = playerHealth.transform;
            playerController = playerHealth.GetComponent<CharacterController>();
        }

        // Minions patrol around where the boss started
        arenaCenter = new GameObject(bossName + " Arena").transform;
        arenaCenter.position = transform.position;
    }

    void Update()
    {
        if (bannerTimer > 0f)
            bannerTimer -= Time.deltaTime;

        if (player == null)
            return;

        float distance = FlatDistance(transform.position, player.position);

        if (!fightStarted)
        {
            if (distance <= activationRange)
            {
                fightStarted = true;
                ShowBanner(bossName + " awakens!");
            }

            return;
        }

        if (playerHealth.IsDead)
        {
            agent.ResetPath();
            return;
        }

        UpdatePhase();

        if (!busy)
        {
            // Stay at a medium distance from the player
            if (distance > preferredDistance + 1f)
                agent.SetDestination(player.position);
            else
                agent.ResetPath();
        }

        FacePlayer();

        if (animator != null)
            animator.SetFloat("Speed", agent.velocity.magnitude > 0.1f ? 1f : 0f);

        attackTimer -= Time.deltaTime;

        if (!busy && attackTimer <= 0f)
            StartCoroutine(Attack());
    }

    void UpdatePhase()
    {
        int newPhase = HealthPercent > 0.6f ? 1 : HealthPercent > 0.3f ? 2 : 3;

        if (newPhase <= phase)
            return;

        phase = newPhase;

        if (phase == 2)
        {
            ShowBanner(bossName + " calls for help!");
        }
        else
        {
            ShowBanner(bossName + " is enraged!");
            agent.speed *= 1.4f;
        }
    }

    IEnumerator Attack()
    {
        busy = true;
        agent.ResetPath();

        // Phase 1: volley or shockwave. Phase 2+: minions too.
        int choice = Random.Range(0, phase == 1 ? 2 : 3);

        if (choice == 0)
            yield return Volley();
        else if (choice == 1)
            yield return Shockwave(phase == 3 ? 2 : 1);
        else
            yield return Summon();

        attackTimer = phase == 3 ? attackInterval * 0.6f : attackInterval;
        busy = false;
    }

    // Several straight shots in a fan
    IEnumerator Volley()
    {
        if (animator != null)
            animator.SetTrigger("Attack");

        yield return new WaitForSeconds(0.4f);

        if (projectilePrefab == null)
            yield break;

        Vector3 start = firePoint != null ? firePoint.position : transform.position + Vector3.up * 3f;
        Vector3 toPlayer = (player.position + Vector3.up - start).normalized;

        for (int i = 0; i < volleyCount; i++)
        {
            float angle = (i - (volleyCount - 1) / 2f) * volleySpread;
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * toPlayer;

            GameObject shot = Instantiate(projectilePrefab, start, Quaternion.LookRotation(direction));
            GhostProjectile projectile = shot.GetComponent<GhostProjectile>();
            projectile.damage = projectileDamage;
            projectile.speed = projectileSpeed;
            projectile.LaunchStraight(start + direction * 40f);
        }

        yield return new WaitForSeconds(0.5f);
    }

    // Rises (warning), slams down, sends a ring along the ground
    IEnumerator Shockwave(int rings)
    {
        for (float t = 0f; t < 0.8f; t += Time.deltaTime)
        {
            agent.baseOffset = normalBaseOffset + Mathf.Lerp(0f, 1.5f, t / 0.8f);
            yield return null;
        }

        agent.baseOffset = normalBaseOffset;

        for (int i = 0; i < rings; i++)
        {
            StartCoroutine(Ring(transform.position));
            yield return new WaitForSeconds(0.7f);
        }

        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator Ring(Vector3 center)
    {
        GameObject ringObject = new GameObject("Shockwave");
        activeRings.Add(ringObject);
        LineRenderer ring = ringObject.AddComponent<LineRenderer>();
        ring.material = new Material(Shader.Find("Sprites/Default"));
        ring.loop = true;
        ring.positionCount = 60;
        ring.widthMultiplier = 0.5f;
        ring.startColor = shockwaveColor;
        ring.endColor = shockwaveColor;

        Terrain terrain = Terrain.activeTerrain;
        bool hitPlayer = false;

        for (float radius = 0.5f; radius < shockwaveMaxRadius; radius += shockwaveSpeed * Time.deltaTime)
        {
            // Draw the circle, hugging the ground
            for (int i = 0; i < ring.positionCount; i++)
            {
                float angle = i * 2f * Mathf.PI / ring.positionCount;
                Vector3 point = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

                if (terrain != null)
                    point.y = terrain.SampleHeight(point) + terrain.transform.position.y;

                ring.SetPosition(i, point + Vector3.up * 0.25f);
            }

            // Hits the player if they are on the ground when it passes
            if (!hitPlayer && player != null && !playerHealth.IsDead)
            {
                float playerDistance = FlatDistance(center, player.position);
                bool onGround = playerController == null || playerController.isGrounded;

                if (Mathf.Abs(playerDistance - radius) < 0.7f && onGround)
                {
                    hitPlayer = true;
                    playerHealth.TakeDamage(shockwaveDamage);
                }
            }

            yield return null;
        }

        activeRings.Remove(ringObject);
        Destroy(ring.material);
        Destroy(ringObject);
    }

    IEnumerator Summon()
    {
        if (minionPrefab == null)
            yield break;

        if (animator != null)
            animator.SetTrigger("Attack");

        for (int i = 0; i < minionsPerSummon; i++)
        {
            Vector3 spot = transform.position + Random.insideUnitSphere * 4f;

            if (!NavMesh.SamplePosition(spot, out NavMeshHit hit, 4f, NavMesh.AllAreas))
                continue;

            GameObject minion = Instantiate(minionPrefab, hit.position, transform.rotation);
            EnemyAI ai = minion.GetComponent<EnemyAI>();

            if (ai != null)
            {
                ai.patrolCenter = arenaCenter;
                ai.vanishWhenCampfireLit = false;
            }
        }

        yield return new WaitForSeconds(0.8f);
    }

    void OnDestroy()
    {
        // EnemyHealth destroys the boss when it reaches 0 HP
        if (health != null && health.currentHealth <= 0f && finalCampfire != null)
            finalCampfire.LightAfterDefense();

        if (arenaCenter != null)
            Destroy(arenaCenter.gameObject);

        foreach (GameObject ring in activeRings)
        {
            if (ring != null)
                Destroy(ring);
        }
    }

    void FacePlayer()
    {
        Vector3 look = player.position - transform.position;
        look.y = 0f;

        if (look.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 5f * Time.deltaTime);
    }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    void ShowBanner(string text)
    {
        banner = text;
        bannerTimer = 3f;
    }

    // Health bar at the top of the screen
    void OnGUI()
    {
        if (!fightStarted || health == null || health.currentHealth <= 0f)
            return;

        float width = 500f;
        float x = Screen.width / 2f - width / 2f;

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 20;
        title.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(x, 15f, width, 25f), bossName, title);

        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(x, 42f, width, 16f), Texture2D.whiteTexture);
        GUI.color = new Color(0.6f, 0.1f, 0.8f);
        GUI.DrawTexture(new Rect(x, 42f, width * HealthPercent, 16f), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (bannerTimer > 0f)
        {
            GUIStyle style = new GUIStyle(GUI.skin.box);
            style.fontSize = 22;
            style.alignment = TextAnchor.MiddleCenter;
            GUI.Box(new Rect(Screen.width / 2f - 250f, 70f, 500f, 40f), banner, style);
        }
    }
}
