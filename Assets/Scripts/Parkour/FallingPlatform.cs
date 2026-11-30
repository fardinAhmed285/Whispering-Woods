using System.Collections;
using UnityEngine;

// Shakes when the player lands on it, falls, then comes back.
public class FallingPlatform : MonoBehaviour
{
    public float shakeTime = 0.7f;
    public float shakeAmount = 0.06f;
    public float respawnDelay = 3f;

    private Vector3 startPosition;
    private Collider[] colliders;
    private Renderer[] renderers;
    private bool triggered;

    void Start()
    {
        startPosition = transform.position;
        colliders = GetComponentsInChildren<Collider>();
        renderers = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (!triggered && PlayerOnPlatform.IsStandingOn(transform))
            StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        triggered = true;

        float elapsed = 0f;

        while (elapsed < shakeTime)
        {
            transform.position = startPosition + Random.insideUnitSphere * shakeAmount;
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = startPosition;
        SetSolid(false);

        float speed = 0f;
        elapsed = 0f;

        while (elapsed < 1.5f)
        {
            speed += 15f * Time.deltaTime;
            transform.position += Vector3.down * speed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }

        SetVisible(false);
        yield return new WaitForSeconds(respawnDelay);

        transform.position = startPosition;
        SetVisible(true);
        SetSolid(true);
        triggered = false;
    }

    void SetSolid(bool solid)
    {
        foreach (Collider col in colliders)
            col.enabled = solid;
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers)
            r.enabled = visible;
    }
}
