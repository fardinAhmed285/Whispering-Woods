using UnityEngine;

// Locks part of the map until enough campfires are lit.
// Hidden Until Unlocked: objects that only appear once it opens (e.g. a parkour course).
// Removed When Unlocked: objects that disappear once it opens (e.g. a fog wall).
public class LevelGate : MonoBehaviour
{
    public int requiredLitCampfires = 1;
    public GameObject[] hiddenUntilUnlocked = new GameObject[0];
    public GameObject[] removedWhenUnlocked = new GameObject[0];

    [Tooltip("The locked message shows when the player is this close to this object.")]
    public float messageDistance = 10f;

    private bool unlocked;
    private Transform player;

    void Start()
    {
        SetLocked(true);

        GameObject found = GameObject.FindGameObjectWithTag("Player");

        if (found != null)
            player = found.transform;
    }

    void Update()
    {
        if (unlocked)
            return;

        if (CampfireInteraction.LitCampfireCount >= requiredLitCampfires)
        {
            unlocked = true;
            SetLocked(false);
            Debug.Log(name + " is now open!");
        }
    }

    void SetLocked(bool locked)
    {
        foreach (GameObject obj in hiddenUntilUnlocked)
        {
            if (obj != null)
                obj.SetActive(!locked);
        }

        foreach (GameObject obj in removedWhenUnlocked)
        {
            if (obj != null)
                obj.SetActive(locked);
        }
    }

    void OnGUI()
    {
        if (unlocked || player == null)
            return;

        if (Vector3.Distance(player.position, transform.position) > messageDistance)
            return;

        int missing = requiredLitCampfires - CampfireInteraction.LitCampfireCount;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 18;
        style.alignment = TextAnchor.MiddleCenter;

        GUI.Box(new Rect(Screen.width / 2f - 230f, 40f, 460f, 36f),
            "The path is sealed. Light " + missing + " more campfire(s) to open it.", style);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.6f, 0.6f, 1f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}
