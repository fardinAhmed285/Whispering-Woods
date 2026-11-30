using UnityEngine;

// Limits the playable area to a rectangle with invisible walls.
// Put it on an empty object: the yellow rectangle in the Scene view shows the area.
public class PlayAreaBounds : MonoBehaviour
{
    [Tooltip("Width (x) and length (z) of the playable area, in metres.")]
    public Vector2 size = new Vector2(250f, 250f);
    public float wallHeight = 600f;
    [Tooltip("The message shows when the player is this close to the edge.")]
    public float warningDistance = 4f;

    private Transform player;

    void Start()
    {
        CreateWall("Wall_North", new Vector3(0f, 0f, size.y / 2f), new Vector3(size.x + 2f, wallHeight, 1f));
        CreateWall("Wall_South", new Vector3(0f, 0f, -size.y / 2f), new Vector3(size.x + 2f, wallHeight, 1f));
        CreateWall("Wall_East", new Vector3(size.x / 2f, 0f, 0f), new Vector3(1f, wallHeight, size.y + 2f));
        CreateWall("Wall_West", new Vector3(-size.x / 2f, 0f, 0f), new Vector3(1f, wallHeight, size.y + 2f));

        GameObject found = GameObject.FindGameObjectWithTag("Player");

        if (found != null)
            player = found.transform;
    }

    void CreateWall(string wallName, Vector3 localCenter, Vector3 wallSize)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.SetParent(transform, false);
        wall.transform.localPosition = localCenter;

        BoxCollider box = wall.AddComponent<BoxCollider>();
        box.size = wallSize;
    }

    void OnGUI()
    {
        if (player == null)
            return;

        Vector3 local = transform.InverseTransformPoint(player.position);
        float toEdgeX = size.x / 2f - Mathf.Abs(local.x);
        float toEdgeZ = size.y / 2f - Mathf.Abs(local.z);

        if (Mathf.Min(toEdgeX, toEdgeZ) > warningDistance)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 18;
        style.alignment = TextAnchor.MiddleCenter;

        GUI.Box(new Rect(Screen.width / 2f - 230f, 40f, 460f, 36f),
            "The forest is too dark to go further.", style);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(size.x, wallHeight, size.y));
    }
}
