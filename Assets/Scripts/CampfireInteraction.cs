using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CampfireInteraction : MonoBehaviour
{
    private static readonly List<CampfireInteraction> litCampfires =
        new List<CampfireInteraction>();

    [Header("Safe Zone")]
    [Tooltip("Ghosts ignore the player inside this radius once lit.")]
    public float safeRadius = 10f;

    public bool IsLit => isLit;
    public static int LitCampfireCount => litCampfires.Count;
    public static int UnlitCampfireCount
    {
        get
        {
            CampfireInteraction[] allCampfires =
                FindObjectsByType<CampfireInteraction>(FindObjectsSortMode.None);

            return allCampfires.Length - litCampfires.Count;
        }
    }
    // Last lit campfire the player visited: respawn point after death.
    public static CampfireInteraction LastCheckpoint { get; private set; }

    public Vector3 GetRespawnPoint()
    {
        Vector3 point = transform.position + transform.forward * 2.5f;

        if (UnityEngine.AI.NavMesh.SamplePosition(
            point, out UnityEngine.AI.NavMeshHit hit, 4f,
            UnityEngine.AI.NavMesh.AllAreas))
        {
            return hit.position;
        }

        return point + Vector3.up;
    }

    public static bool IsInsideLitCampfire(Vector3 position)
    {
        foreach (CampfireInteraction campfire in litCampfires)
        {
            if (campfire == null)
                continue;

            Vector3 offset = position - campfire.transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude <= campfire.safeRadius * campfire.safeRadius)
                return true;
        }

        return false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetLitCampfires()
    {
        litCampfires.Clear();
        LastCheckpoint = null;
    }

    private void OnDestroy()
    {
        litCampfires.Remove(this);
    }

    private void OnDrawGizmosSelected()
    {
        // Safe zone
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, safeRadius);
    }

    [Header("Campfire Effects")]
    public GameObject fireEffect;
    public Light fireLight;

    [Header("Healing")]
    public float healPerSecond = 5f;

    [Header("Guarded")]
    [Tooltip("The fire can't be lit while a ghost is within this radius.")]
    public float ghostBlockRadius = 10f;

    [Header("Manager")]
    public CampfireManager manager;

    private bool isLit = false;
    private bool playerNearby = false;
    private PlayerHealth playerHealth;
    private float blockedMessageTimer;
    private CampfireWaves waves;
    private int blockingGhosts;

    private void Start()
    {
        waves = GetComponentInParent<CampfireWaves>();

        if (fireEffect != null)
            fireEffect.SetActive(false);

        if (fireLight != null)
            fireLight.enabled = false;

        Debug.Log("Campfire initialized. Manager assigned: " + (manager != null));
    }

    private void Update()
    {
        if (isLit && playerNearby && playerHealth != null)
        {
            playerHealth.Heal(healPerSecond * Time.deltaTime);
        }

        if (blockedMessageTimer > 0f)
            blockedMessageTimer -= Time.deltaTime;

        if (playerNearby && !isLit &&
            Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            blockingGhosts = CountGhostsNearby();

            if (blockingGhosts > 0)
            {
                blockedMessageTimer = 2f;
                Debug.Log("Can't light the fire: " + blockingGhosts + " ghost(s) nearby.");
            }
            else if (waves != null && !waves.Completed)
            {
                // This fire has a wave defense: lighting starts it instead
                waves.StartDefense();
            }
            else
            {
                LightCampfire();
            }
        }
    }

    // Used by CampfireWaves once every wave is cleared
    public void LightAfterDefense()
    {
        if (!isLit)
            LightCampfire();
    }

    private int CountGhostsNearby()
    {
        int count = 0;

        foreach (EnemyHealth ghost in
                 FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (ghost.currentHealth <= 0f)
                continue;

            Vector3 offset = ghost.transform.position - transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude <= ghostBlockRadius * ghostBlockRadius)
                count++;
        }

        return count;
    }

    private void OnGUI()
    {
        if (blockedMessageTimer <= 0f)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 20;
        style.alignment = TextAnchor.MiddleCenter;

        string text = blockingGhosts == 1
            ? "A ghost is guarding this fire. Defeat it first!"
            : blockingGhosts + " ghosts are guarding this fire. Defeat them first!";

        GUI.Box(
            new Rect(Screen.width / 2f - 260f, Screen.height - 120f, 520f, 40f),
            text,
            style);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            playerNearby = true;
            playerHealth = health;

            if (isLit)
                LastCheckpoint = this;
            Debug.Log("Player entered campfire zone.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null && health == playerHealth)
        {
            playerNearby = false;
            playerHealth = null;
        }
    }

    private void LightCampfire()
    {
        isLit = true;
        LastCheckpoint = this;

        if (!litCampfires.Contains(this))
            litCampfires.Add(this);

        Debug.Log("Campfire relit!");

        Debug.Log("Manager reference: " + (manager != null));

        if (manager != null)
        {
            manager.RegisterCampfireLit();
        }
        else
        {
            Debug.LogError("CampfireManager is not assigned!");
        }

        if (fireEffect != null)
            fireEffect.SetActive(true);

        if (fireLight != null)
            fireLight.enabled = true;
    }
}