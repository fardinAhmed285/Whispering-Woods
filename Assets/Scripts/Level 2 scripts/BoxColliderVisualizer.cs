using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BoxColliderVisualizer : MonoBehaviour
{
    public Color edgeColor = Color.cyan;
    public float lineWidth = 0.08f;
    public float vertexSize = 0.25f;

    private BoxCollider boxCol;
    private GameObject visualContainer;

    private void Start()
    {
        boxCol = GetComponent<BoxCollider>();
        DrawBoxEdgesAndVertices();
    }

    private void DrawBoxEdgesAndVertices()
    {
        visualContainer = new GameObject("ZoneBorderVisuals");
        visualContainer.transform.SetParent(transform, false);

        Vector3 c = boxCol.center;
        Vector3 half = boxCol.size * 0.5f;

        // Calcular los 8 vértices en coordenadas del mundo
        Vector3[] v = new Vector3[8];
        v[0] = transform.TransformPoint(c + new Vector3(-half.x, -half.y, -half.z));
        v[1] = transform.TransformPoint(c + new Vector3( half.x, -half.y, -half.z));
        v[2] = transform.TransformPoint(c + new Vector3( half.x, -half.y,  half.z));
        v[3] = transform.TransformPoint(c + new Vector3(-half.x, -half.y,  half.z));
        v[4] = transform.TransformPoint(c + new Vector3(-half.x,  half.y, -half.z));
        v[5] = transform.TransformPoint(c + new Vector3( half.x,  half.y, -half.z));
        v[6] = transform.TransformPoint(c + new Vector3( half.x,  half.y,  half.z));
        v[7] = transform.TransformPoint(c + new Vector3(-half.x,  half.y,  half.z));

        Material lineMat = new Material(Shader.Find("Sprites/Default"));
        lineMat.color = edgeColor;

        // Dibujar los 8 vértices con esferas pequeñas sin collider
        for (int i = 0; i < 8; i++)
        {
            GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dot.name = "Vertex_" + i;
            dot.transform.SetParent(visualContainer.transform);
            dot.transform.position = v[i];
            dot.transform.localScale = Vector3.one * vertexSize;
            Destroy(dot.GetComponent<Collider>());
            dot.GetComponent<Renderer>().material = lineMat;
        }

        // Conectar las 12 aristas del cubo
        int[,] edges = new int[,]
        {
            {0,1}, {1,2}, {2,3}, {3,0}, // Base inferior
            {4,5}, {5,6}, {6,7}, {7,4}, // Base superior
            {0,4}, {1,5}, {2,6}, {3,7}  // Aristas verticales
        };

        for (int i = 0; i < 12; i++)
        {
            GameObject edgeObj = new GameObject("Edge_" + i);
            edgeObj.transform.SetParent(visualContainer.transform);

            LineRenderer lr = edgeObj.AddComponent<LineRenderer>();
            lr.material = lineMat;
            lr.startColor = edgeColor;
            lr.endColor = edgeColor;
            lr.startWidth = lineWidth;
            lr.endWidth = lineWidth;
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            lr.SetPosition(0, v[edges[i, 0]]);
            lr.SetPosition(1, v[edges[i, 1]]);
        }
    }
}