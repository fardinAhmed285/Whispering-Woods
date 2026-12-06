using UnityEngine;

public class StructureInteraction : MonoBehaviour
{
    public float pickupRadius = 1.8f;

    private bool collected = false;
    private Transform playerTransform;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    private void Update()
    {
        if (collected) return;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
            return;
        }

        // Respaldo por proximidad para evitar fallos si los colliders no se tocan
        if (Vector3.Distance(transform.position, playerTransform.position) <= pickupRadius)
        {
            CollectObject();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        CollectObject();
    }

    private void CollectObject()
    {
        if (collected) return;
        collected = true;

        gameObject.layer = LayerMask.NameToLayer("Default");

        if (QuadrantZoneManager2.Instance != null)
        {
            QuadrantZoneManager2.Instance.RegisterObjectFound();
        }
        else
        {
            Debug.LogWarning("[ObjetoMision] No se encontró QuadrantZoneManager2.Instance en la escena.");
        }

        gameObject.SetActive(false);
    }
}