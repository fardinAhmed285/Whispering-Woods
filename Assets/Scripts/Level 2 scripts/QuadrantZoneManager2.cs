using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class QuadrantZoneManager2 : MonoBehaviour
{
    public static QuadrantZoneManager2 Instance;

    [Header("Referencias del Nivel")]
    public GameObject fairyObject;
    public GameObject extraLevelContent;

    [Header("Generación de los 8 Objetos")]
    public GameObject objectPrefab;
    public int totalObjects = 8;
    public float minSpacing = 18f;
    public float borderMargin = 15f;

    [Header("Visibilidad alrededor del jugador")]
    public float visibilityRadius = 11f;
    public float fadeStartOffset = 4.5f;
    public Color darknessColor = Color.black;

    private BoxCollider zoneCollider;
    private Transform playerTransform;
    private Camera activeCam;

    // Estado original de cámara y niebla del mapa
    private CameraClearFlags originalClearFlags;
    private Color originalBgColor;
    private bool originalFogEnabled;
    private FogMode originalFogMode;
    private Color originalFogColor;
    private float originalFogStart;
    private float originalFogEnd;
    private bool originalSettingsSaved = false;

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

        activeCam = Camera.main;
        SaveOriginalEnvironment();

        if (fairyObject != null) fairyObject.SetActive(false);
    }

    private void SaveOriginalEnvironment()
    {
        if (originalSettingsSaved) return;

        if (activeCam == null) activeCam = Camera.main;
        if (activeCam != null)
        {
            originalClearFlags = activeCam.clearFlags;
            originalBgColor = activeCam.backgroundColor;
        }

        originalFogEnabled = RenderSettings.fog;
        originalFogMode = RenderSettings.fogMode;
        originalFogColor = RenderSettings.fogColor;
        originalFogStart = RenderSettings.fogStartDistance;
        originalFogEnd = RenderSettings.fogEndDistance;
        originalSettingsSaved = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isLevelCompleted || darknessActive || !other.CompareTag("Player")) return;

        if (playerTransform == null) playerTransform = other.transform;
        if (activeCam == null) activeCam = Camera.main;
        SaveOriginalEnvironment();

        darknessActive = true;
        collectedCount = 0;

        if (extraLevelContent != null) extraLevelContent.SetActive(true);

        if (fairyObject != null)
        {
            Vector3 spawnInFront = playerTransform.position + playerTransform.forward * 2.5f + Vector3.up * 1.5f;
            if (Physics.Raycast(spawnInFront + Vector3.up * 20f, Vector3.down, out RaycastHit groundHit, 40f, ~0, QueryTriggerInteraction.Ignore))
            {
                spawnInFront.y = Mathf.Max(spawnInFront.y, groundHit.point.y + 1.5f);
            }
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
        Debug.Log("[lvl 2] Saliste de la zona antes de terminar. Nivel reiniciado.");
    }

    public void RegisterObjectFound()
    {
        if (!darknessActive || isLevelCompleted) return;

        collectedCount++;
        int targetCount = spawnedObjects.Count > 0 ? spawnedObjects.Count : totalObjects;
        Debug.Log($"[lvl 2] Objetos recogidos: {collectedCount} / {targetCount}");

        if (collectedCount >= targetCount)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        isLevelCompleted = true;
        darknessActive = false;

        RestoreVisibility();
        ClearSpawnedObjects();

        if (extraLevelContent != null) extraLevelContent.SetActive(false);
        zoneCollider.enabled = false;

        Debug.Log("[lvl 2] ¡Nivel completado! Visión restaurada y nivel limpiado.");
    }

    private void LateUpdate()
    {
        if (!darknessActive || isLevelCompleted || playerTransform == null || activeCam == null) return;

        float camToPlayerDist = Vector3.Distance(activeCam.transform.position, playerTransform.position);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = darknessColor;
        RenderSettings.fogStartDistance = camToPlayerDist + fadeStartOffset;
        RenderSettings.fogEndDistance = camToPlayerDist + visibilityRadius;

        activeCam.clearFlags = CameraClearFlags.SolidColor;
        activeCam.backgroundColor = darknessColor;
    }

    private void SpawnInQuadrant()
    {
        ClearSpawnedObjects();

        Bounds b = zoneCollider.bounds;
        float safeMarginX = Mathf.Min(borderMargin, b.extents.x * 0.25f);
        float safeMarginZ = Mathf.Min(borderMargin, b.extents.z * 0.25f);
        float currentSpacing = minSpacing;

        int attempts = 0;
        while (spawnedObjects.Count < totalObjects && attempts < 800)
        {
            attempts++;

            // Si el cuadrante es pequeño y cuesta ubicar los 8, reduce la distancia mínima automáticamente
            if (attempts == 400) currentSpacing = minSpacing * 0.5f;
            if (attempts == 650) currentSpacing = 3f;

            float x = Random.Range(b.min.x + safeMarginX, b.max.x - safeMarginX);
            float z = Random.Range(b.min.z + safeMarginZ, b.max.z - safeMarginZ);
            Vector3 rayOrigin = new Vector3(x, b.max.y + 30f, z);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 200f, ~0, QueryTriggerInteraction.Ignore))
            {
                Vector3 candidatePos = hit.point + Vector3.up * 0.5f;

                bool tooClose = false;
                for (int i = 0; i < spawnedObjects.Count; i++)
                {
                    if (Vector3.Distance(candidatePos, spawnedObjects[i].transform.position) < currentSpacing)
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (!tooClose)
                {
                    GameObject obj = Instantiate(objectPrefab, candidatePos, Quaternion.identity, transform);
                    spawnedObjects.Add(obj);
                }
            }
        }

        Debug.Log($"[lvl 2] Objetos generados en el cuadrante: {spawnedObjects.Count}");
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

        RenderSettings.fog = originalFogEnabled;
        RenderSettings.fogMode = originalFogMode;
        RenderSettings.fogColor = originalFogColor;
        RenderSettings.fogStartDistance = originalFogStart;
        RenderSettings.fogEndDistance = originalFogEnd;

        if (activeCam == null) activeCam = Camera.main;
        if (activeCam != null)
        {
            activeCam.clearFlags = originalClearFlags;
            activeCam.backgroundColor = originalBgColor;
        }
    }
}