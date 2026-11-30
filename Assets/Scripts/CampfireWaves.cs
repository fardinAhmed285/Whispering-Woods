using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Put on a campfire root (next to its CampfireInteraction).
// Pressing F starts a defense: survive every wave, then the fire lights.
public class CampfireWaves : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public int ghostCount = 2;
        [Tooltip("1 = normal ghost health, 0.5 = half.")]
        public float healthMultiplier = 1f;
        [TextArea] public string tip;
    }

    [Tooltip("A ghost prefab with EnemyAI + EnemyHealth (drag LittleGhost_1 into Prefabs to make one).")]
    public GameObject ghostPrefab;
    public float spawnRadius = 16f;
    public float timeBetweenWaves = 4f;

    public Wave[] waves =
    {
        new Wave { ghostCount = 2, healthMultiplier = 0.6f,
            tip = "Shoot the ghosts with left click.\nYour wolf fights too: aim at a ghost and right-click to send it." },
        new Wave { ghostCount = 3, healthMultiplier = 0.8f,
            tip = "More of them! Press T for a triple shot." },
        new Wave { ghostCount = 4, healthMultiplier = 1f,
            tip = "Surrounded? Press R to blast them away!" },
    };

    public bool Completed { get; private set; }

    private bool running;
    private int waveIndex;
    private float breakTimer;
    private readonly List<EnemyHealth> alive = new List<EnemyHealth>();
    private CampfireInteraction campfire;
    private PlayerHealth player;
    private string finalMessage;
    private float finalMessageTimer;

    void Start()
    {
        campfire = GetComponentInChildren<CampfireInteraction>();
        player = FindFirstObjectByType<PlayerHealth>();
    }

    public void StartDefense()
    {
        if (running || Completed)
            return;

        if (ghostPrefab == null)
        {
            Debug.LogError("CampfireWaves: assign a Ghost Prefab.", this);
            return;
        }

        running = true;
        waveIndex = 0;
        SpawnWave(waves[0]);
        Debug.Log("Defend the fire! Wave 1/" + waves.Length);
    }

    void Update()
    {
        if (finalMessageTimer > 0f)
            finalMessageTimer -= Time.deltaTime;

        if (!running)
            return;

        // Player died: stop the defense so it can be tried again
        if (player != null && player.IsDead)
        {
            StopDefense();
            return;
        }

        alive.RemoveAll(ghost => ghost == null);

        if (alive.Count > 0)
            return;

        // Wave cleared
        if (waveIndex >= waves.Length - 1)
        {
            Finish();
            return;
        }

        breakTimer += Time.deltaTime;

        if (breakTimer >= timeBetweenWaves)
        {
            breakTimer = 0f;
            waveIndex++;
            SpawnWave(waves[waveIndex]);
            Debug.Log("Wave " + (waveIndex + 1) + "/" + waves.Length);
        }
    }

    void SpawnWave(Wave wave)
    {
        for (int i = 0; i < wave.ghostCount; i++)
        {
            // Evenly spread around the fire, with a bit of randomness
            float angle = (i / (float)wave.ghostCount) * 360f + Random.Range(-20f, 20f);
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Vector3 spot = transform.position + direction * spawnRadius;

            if (!NavMesh.SamplePosition(spot, out NavMeshHit hit, 6f, NavMesh.AllAreas))
                continue;

            GameObject ghost = Instantiate(ghostPrefab, hit.position, Quaternion.LookRotation(-direction));

            EnemyAI ai = ghost.GetComponent<EnemyAI>();

            if (ai != null)
                ai.patrolCenter = transform;

            EnemyHealth health = ghost.GetComponent<EnemyHealth>();

            if (health != null)
            {
                health.maxHealth *= wave.healthMultiplier;
                alive.Add(health);
            }
        }
    }

    void Finish()
    {
        running = false;
        Completed = true;

        if (campfire != null)
            campfire.LightAfterDefense();

        finalMessage = "The fire is lit!\nLit campfires heal you and keep the ghosts away.";
        finalMessageTimer = 6f;
        Debug.Log("All waves cleared!");
    }

    void StopDefense()
    {
        running = false;
        breakTimer = 0f;

        foreach (EnemyHealth ghost in alive)
        {
            if (ghost != null)
                Destroy(ghost.gameObject);
        }

        alive.Clear();
    }

    void OnGUI()
    {
        string text = null;

        if (running)
        {
            Wave wave = waves[waveIndex];
            string status = alive.Count > 0
                ? "Wave " + (waveIndex + 1) + "/" + waves.Length + "  -  Ghosts left: " + alive.Count
                : "Wave cleared! Next wave in " + Mathf.CeilToInt(timeBetweenWaves - breakTimer) + "s";

            text = status + "\n" + wave.tip;
        }
        else if (finalMessageTimer > 0f)
        {
            text = finalMessage;
        }

        if (text == null)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 18;
        style.alignment = TextAnchor.MiddleCenter;
        style.wordWrap = true;

        GUI.Box(new Rect(Screen.width / 2f - 300f, 30f, 600f, 80f), text, style);
    }
}
