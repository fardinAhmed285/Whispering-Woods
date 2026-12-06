using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class QuadrantZoneManager : MonoBehaviour
{
    public static QuadrantZoneManager Instance;

    [Header("Referencias del Nivel")]
    public GameObject fairyObject;
    public GameObject extraLevelContent;

    [Header("Generación de los 8 Objetos")]
    public GameObject objectPrefab;
    public int totalObjects = 8;
    public float minSpacing = 18f;
    public float borderMargin = 15f;

    [Header("Visibilidad (6m alrededor del jugador)")]
    public float visibilityRadius = 6f;
    public float fadeStartOffset = 2.5f;
    public Color darknessColor = Color.black;

    private BoxCollider zoneCollider;
    private Transform playerTransform;
    private Camera mainCam;
    private CameraClearFlags originalClearFlags;
    private Color originalBgColor;

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private bool darknessActive = false;
    private bool isLevelCompleted = false;
    private int collectedCount = 0;

    private void Awake()
    {
        Instance = this;
        zoneCollider = GetComponent<BoxCollider>();
        zoneCollider.isTrigger = true;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        mainCam = Camera.main;
        if (mainCam != null)
        {
            originalClearFlags = mainCam.clearFlags;
            originalBgColor = mainCam.backgroundColor;
        }

        if (fairyObject != null) fairyObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isLevelCompleted || darknessActive || !other.CompareTag("Player")) return;

        if (playerTransform == null) playerTransform = other.transform;

        darknessActive = true;
        collectedCount = 0;

        if (extraLevelContent != null) extraLevelContent.SetActive(true);

        if (fairyObject != null)
        {
            Vector3 spawnInFront = playerTransform.position + playerTransform.forward * 2.5f + Vector3.up * 1.5f;
            fairyObject.transform.position = spawnInFront;
            fairyObject.SetActive(true);
        }

        SpawnInQuadrant();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!darknessActive || isLevelCompleted || !other.CompareTag("Player")) return;
        if (zoneCollider.bounds.Contains(other.transform.position)) return;

        ResetLevel();
    }

    private void ResetLevel()
    {
        RestoreVisibility();
        ClearSpawnedObjects();
        collectedCount = 0;

        if (fairyObject != null) fairyObject.SetActive(false);
        Debug.Log("Saliste de la zona antes de tiempo. Nivel reiniciado.");
    }

    public void RegisterObjectFound()
    {
        if (!darknessActive || isLevelCompleted) return;

        collectedCount++;
        Debug.Log($"Objetos encontrados: {collectedCount} / {totalObjects}");

        if (collectedCount >= totalObjects)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        isLevelCompleted = true;
        RestoreVisibility();
        ClearSpawnedObjects();

        if (extraLevelContent != null) extraLevelContent.SetActive(false);
        zoneCollider.enabled = false;

        Debug.Log("¡Nivel completado! Todo desaparece excepto tu hada compañera.");
    }

    private void LateUpdate()
    {
        if (!darknessActive || playerTransform == null || mainCam == null) return;

        float camToPlayerDist = Vector3.Distance(mainCam.transform.position, playerTransform.position);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = darknessColor;
        RenderSettings.fogStartDistance = camToPlayerDist + fadeStartOffset;
        RenderSettings.fogEndDistance = camToPlayerDist + visibilityRadius;

        mainCam.clearFlags = CameraClearFlags.SolidColor;
        mainCam.backgroundColor = darknessColor;
    }

    private void SpawnInQuadrant()
    {
        ClearSpawnedObjects();

        Bounds b = zoneCollider.bounds;
        int spawned = 0;
        int attempts = 0;

        while (spawned < totalObjects && attempts < 600)
        {
            attempts++;
            float x = Random.Range(b.min.x + borderMargin, b.max.x - borderMargin);
            float z = Random.Range(b.min.z + borderMargin, b.max.z - borderMargin);
            Vector3 rayOrigin = new Vector3(x, b.max.y + 20f, z);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 150f, ~0, QueryTriggerInteraction.Ignore))
            {
                Vector3 candidatePos = hit.point + Vector3.up * 0.5f;

                bool tooClose = false;
                for (int i = 0; i < spawnedObjects.Count; i++)
                {
                    if (Vector3.Distance(candidatePos, spawnedObjects[i].transform.position) < minSpacing)
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (!tooClose)
                {
                    GameObject obj = Instantiate(objectPrefab, candidatePos, Quaternion.identity, transform);
                    spawnedObjects.Add(obj);
                    spawned++;
                }
            }
        }
    }

    private void ClearSpawnedObjects()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            if (spawnedObjects[i] != null) Destroy(spawnedObjects[i]);
        }
        spawnedObjects.Clear();
    }

    private void RestoreVisibility()
    {
        darknessActive = false;
        RenderSettings.fog = false;

        if (mainCam != null)
        {
            mainCam.clearFlags = originalClearFlags;
            mainCam.backgroundColor = originalBgColor;
        }
    }
}