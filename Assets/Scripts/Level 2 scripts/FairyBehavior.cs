using UnityEngine;

public class FairyBehavior : MonoBehaviour
{
    public enum FairyState
    {
        WaitingForPlayer,
        FollowingPlayer,
        MovingToStructure,
        OrbitingStructure,
        EvadingEnemy
    }

    [Header("Estado Actual (Solo lectura)")]
    public FairyState currentState = FairyState.WaitingForPlayer;

    [Header("Parámetros de Movimiento y Radar")]
    public float activationRange = 8f;
    public float followDistance = 4f;
    public float moveSpeed = 6f;
    public float maxStructureDetectionDistance = 25f;
    public float structureOrbitRadius = 2.5f;
    public float enemyDetectionRange = 5f;
    public float minGroundClearance = 1.4f; // Altura mínima sobre el suelo

    [Header("Capas y Alas (Opcional)")]
    public LayerMask structureLayer;
    public LayerMask enemyLayer;
    public Transform leftWing;
    public Transform rightWing;

    private Transform player;
    private Transform targetStructure;
    private float orbitAngle = 0f;

    private void OnEnable()
    {
        FindPlayer();
        if (structureLayer.value == 0)
        {
            structureLayer = LayerMask.GetMask("Estructura");
        }
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        AnimateWings();

        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // 1. Prioridad máxima: Evasión si hay enemigos cerca
        Transform nearbyEnemy = GetNearbyEnemy();
        if (nearbyEnemy != null)
        {
            currentState = FairyState.EvadingEnemy;
            EvadeEnemy(nearbyEnemy);
            return;
        }

        // 2. Estado inicial en espera hasta que el jugador entre en rango
        if (currentState == FairyState.WaitingForPlayer)
        {
            HoverInPlace();
            if (distToPlayer <= activationRange)
            {
                currentState = FairyState.FollowingPlayer;
            }
            return;
        }

        // 3. Buscar la estructura interactuable más cercana dentro de 25m
        targetStructure = FindNearestStructure();

        if (targetStructure != null)
        {
            float distToStruct = Vector3.Distance(transform.position, targetStructure.position);
            if (distToStruct <= structureOrbitRadius + 0.5f)
            {
                currentState = FairyState.OrbitingStructure;
                OrbitTarget(targetStructure.position, structureOrbitRadius, 2.5f);
            }
            else
            {
                currentState = FairyState.MovingToStructure;
                MoveTowardsStructureGuided();
            }
        }
        else
        {
            // 4. Volver a seguir y orbitar alrededor del jugador
            currentState = FairyState.FollowingPlayer;
            FollowPlayer();
        }
    }

    private void HoverInPlace()
    {
        Vector3 pos = transform.position;
        pos.y += Mathf.Sin(Time.time * 3f) * 0.15f * Time.deltaTime;
        transform.position = KeepAboveGround(pos);
    }

    private void FollowPlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > followDistance)
        {
            Vector3 targetPos = KeepAboveGround(player.position + Vector3.up * 2f);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            LookAtSmooth(targetPos);
        }
        else
        {
            OrbitTarget(player.position, 1.5f, 2f);
        }
    }

    private void MoveTowardsStructureGuided()
    {
        Vector3 dirFromPlayer = (targetStructure.position - player.position).normalized;
        float distPlayerToStruct = Vector3.Distance(player.position, targetStructure.position);

        Vector3 desiredPos = (distPlayerToStruct > activationRange)
            ? player.position + dirFromPlayer * activationRange + Vector3.up * 1.8f
            : targetStructure.position + Vector3.up * 1.5f;

        desiredPos = KeepAboveGround(desiredPos);
        transform.position = Vector3.MoveTowards(transform.position, desiredPos, moveSpeed * Time.deltaTime);
        LookAtSmooth(targetStructure.position);
    }

    private void OrbitTarget(Vector3 center, float radius, float speed)
    {
        orbitAngle += speed * Time.deltaTime;
        float bobbing = Mathf.Sin(Time.time * 4f) * 0.25f;
        Vector3 offset = new Vector3(Mathf.Cos(orbitAngle) * radius, 1.6f + bobbing, Mathf.Sin(orbitAngle) * radius);
        Vector3 desiredPos = KeepAboveGround(center + offset);

        transform.position = Vector3.MoveTowards(transform.position, desiredPos, moveSpeed * Time.deltaTime);
        LookAtSmooth(desiredPos);
    }

    private void EvadeEnemy(Transform enemy)
    {
        Vector3 awayDir = (transform.position - enemy.position).normalized;
        Vector3 evadePos = KeepAboveGround(transform.position + awayDir * 3f + Vector3.up * 0.5f);
        transform.position = Vector3.MoveTowards(transform.position, evadePos, moveSpeed * 1.3f * Time.deltaTime);
    }

    // Evita que el hada baje por debajo del terreno en cuestas o colinas
    private Vector3 KeepAboveGround(Vector3 desiredPos)
    {
        Vector3 rayOrigin = new Vector3(desiredPos.x, desiredPos.y + 30f, desiredPos.z);
        RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, 60f, ~0, QueryTriggerInteraction.Ignore);

        float highestGroundY = float.NegativeInfinity;
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].transform.IsChildOf(transform) || (player != null && hits[i].transform.IsChildOf(player)))
                continue;

            if (hits[i].point.y > highestGroundY)
            {
                highestGroundY = hits[i].point.y;
            }
        }

        if (highestGroundY > float.NegativeInfinity)
        {
            float minAllowedY = highestGroundY + minGroundClearance;
            if (desiredPos.y < minAllowedY)
            {
                desiredPos.y = minAllowedY;
            }
        }

        return desiredPos;
    }

    private Transform FindNearestStructure()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, maxStructureDetectionDistance, structureLayer);
        Transform closest = null;
        float minDist = Mathf.Infinity;

        foreach (Collider col in hits)
        {
            float d = Vector3.Distance(transform.position, col.transform.position);
            if (d < minDist)
            {
                minDist = d;
                closest = col.transform;
            }
        }
        return closest;
    }

    private Transform GetNearbyEnemy()
    {
        if (enemyLayer.value == 0) return null;
        Collider[] hits = Physics.OverlapSphere(transform.position, enemyDetectionRange, enemyLayer);
        return hits.Length > 0 ? hits[0].transform : null;
    }

    private void LookAtSmooth(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 8f * Time.deltaTime);
        }
    }

    private void AnimateWings()
    {
        float flap = Mathf.Sin(Time.time * 18f) * 35f;
        if (leftWing != null) leftWing.localRotation = Quaternion.Euler(0f, flap, 0f);
        if (rightWing != null) rightWing.localRotation = Quaternion.Euler(0f, -flap, 0f);
    }
}