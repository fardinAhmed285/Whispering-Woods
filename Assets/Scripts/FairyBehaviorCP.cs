using System.Collections;
using UnityEngine;

public class FairyBehavior : MonoBehaviour
{
    // Enumerador para los estados de la FSM del hada
    private enum FairyState
    {
        WaitingForPlayer,   // Estado inicial: quieta esperando que el jugador se acerque
        FollowingPlayer,    // Acompañando al jugador o haciendo hover cerca de él
        MovingToStructure,  // Volando hacia una estructura detectada
        OrbitingStructure,  // Girando alrededor de la estructura
        EvadingEnemy        // Esquivando enemigos en secuencias (izquierda, derecha, atrás)
    }

    [Header("Estado Actual (Solo Lectura)")]
    [SerializeField] private FairyState currentState = FairyState.WaitingForPlayer;

    [Header("Referencias")]
    public Transform player; // Se asigna en Inspector o se busca por Tag "Player"

    [Header("Capas de Detección (LayerMasks)")]
    public LayerMask structureLayer; // Capa "Estructura"
    public LayerMask enemyLayer;     // Capa "Enemy"

    [Header("Configuración de Movimiento y Rangos")]
    public float activationRange = 8f;          // Distancia para que el hada despierte y empiece a seguir al jugador
    public float followDistance = 4f;           // Radio de órbita/seguimiento alrededor del jugador
    public float moveSpeed = 6f;                // Velocidad de vuelo
    public float hoverSpeed = 2f;               // Velocidad del revoloteo suave
    public float hoverRadius = 1.5f;            // Radio de órbita cuando no hay objetivo

    [Header("Configuración de Evasión")]
    public float enemyDetectionRadius = 5f;     // Radio para detectar enemigos
    public float maxStructureDetectionDistance = 25f; // Distancia máxima para detectar estructuras

    // Variables internas de control
    private float timeOffset;
    private bool isEvasionActive = false;
    private Coroutine evasionCoroutine;

    // Variables para la secuencia de evasión (Izquierda -> Derecha -> Atrás)
    private int evasionStep = 0; 
    private float evasionTimer = 0f;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        timeOffset = Random.Range(0f, 10f);
        currentState = FairyState.WaitingForPlayer;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 currentPos = transform.position;
        Vector3 playerPos = player.position;
        float distanceToPlayer = Vector3.Distance(currentPos, playerPos);

        // --- MÁQUINA DE ESTADOS (FSM) ---
        switch (currentState)
        {
            case FairyState.WaitingForPlayer:
                // Se queda completamente quieta hasta que el jugador entra en el rango de activación
                if (distanceToPlayer <= activationRange)
                {
                    currentState = FairyState.FollowingPlayer;
                }
                break;

            case FairyState.FollowingPlayer:
                // Si el jugador se aleja demasiado del rango permitido, el hada se detiene y espera
                if (distanceToPlayer > activationRange)
                {
                    currentState = FairyState.WaitingForPlayer;
                    break;
                }

                // Prioridad de Evasión si el ítem está activo y hay enemigos cerca
                if (isEvasionActive && IsAnyEnemyNearby())
                {
                    currentState = FairyState.EvadingEnemy;
                    break;
                }

                // Si detecta una estructura cercana, cambia su meta hacia allá
                Transform nearestStructure = GetNearestStructure();
                if (nearestStructure != null)
                {
                    currentState = FairyState.MovingToStructure;
                    break;
                }

                // Revoloteo habitual alrededor del jugador
                PerformHover(playerPos, currentPos);
                break;

            case FairyState.MovingToStructure:
                if (distanceToPlayer > activationRange)
                {
                    currentState = FairyState.WaitingForPlayer;
                    break;
                }

                if (isEvasionActive && IsAnyEnemyNearby())
                {
                    currentState = FairyState.EvadingEnemy;
                    break;
                }

                Transform targetStruct = GetNearestStructure();
                if (targetStruct == null)
                {
                    currentState = FairyState.FollowingPlayer;
                    break;
                }

                // Si llega muy cerca de la estructura, pasa a orbitarla
                float distToStruct = Vector3.Distance(currentPos, targetStruct.position);
                if (distToStruct <= 3f)
                {
                    currentState = FairyState.OrbitingStructure;
                    break;
                }

                // Moverse hacia la estructura limitando la distancia máxima al jugador
                MoveTowardsTarget(targetStruct.position, playerPos);
                break;

            case FairyState.OrbitingStructure:
                if (distanceToPlayer > activationRange)
                {
                    currentState = FairyState.WaitingForPlayer;
                    break;
                }

                if (isEvasionActive && IsAnyEnemyNearby())
                {
                    currentState = FairyState.EvadingEnemy;
                    break;
                }

                Transform activeStruct = GetNearestStructure();
                if (activeStruct == null)
                {
                    currentState = FairyState.FollowingPlayer;
                    break;
                }

                // Girar / orbitar alrededor de la estructura
                PerformOrbit(activeStruct.position);
                break;

            case FairyState.EvadingEnemy:
                // Si ya no hay enemigos o se desactiva el ítem, regresa a seguir/orbitar
                if (!isEvasionActive || !IsAnyEnemyNearby())
                {
                    currentState = FairyState.FollowingPlayer;
                    evasionStep = 0;
                    break;
                }

                // Ejecutar la lógica de evasión táctica por pasos (Izquierda -> Derecha -> Atrás)
                ExecuteTacticalEvasion(playerPos);
                break;
        }
    }

    // --- MÉTODOS DE APOYO Y COMPORTAMIENTOS ---

    private bool IsAnyEnemyNearby()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, enemyDetectionRadius, enemyLayer);
        return enemies.Length > 0;
    }

    private void PerformHover(Vector3 playerPos, Vector3 currentPos)
    {
        float time = Time.time * hoverSpeed + timeOffset;
        float xOffset = Mathf.Cos(time) * hoverRadius;
        float zOffset = Mathf.Sin(time) * hoverRadius;
        float yOffset = Mathf.Sin(time * 2f) * 0.3f;

        Vector3 hoverTarget = playerPos + new Vector3(xOffset, 2f + yOffset, zOffset);
        transform.position = Vector3.Lerp(currentPos, hoverTarget, Time.deltaTime * 3f);
    }

    private void PerformOrbit(Vector3 structurePos)
    {
        float time = Time.time * hoverSpeed * 1.5f;
        float orbitRadius = 3f;
        float x = structurePos.x + Mathf.Cos(time) * orbitRadius;
        float z = structurePos.z + Mathf.Sin(time) * orbitRadius;
        float y = structurePos.y + 1.5f;

        Vector3 targetPos = new Vector3(x, y, z);
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // Rotar hacia el centro de la estructura
        Vector3 lookDir = (structurePos - transform.position).normalized;
        if (lookDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }

    private void MoveTowardsTarget(Vector3 targetPos, Vector3 playerPos)
    {
        Vector3 currentPos = transform.position;
        Vector3 moveDir = (targetPos - currentPos).normalized;
        Vector3 futurePosition = currentPos + (moveDir * moveSpeed * Time.deltaTime);

        // Respetar el rango máximo del jugador
        if (Vector3.Distance(playerPos, futurePosition) > activationRange)
        {
            Vector3 directionFromPlayer = (futurePosition - playerPos).normalized;
            futurePosition = playerPos + (directionFromPlayer * activationRange);
        }

        transform.position = futurePosition;

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }

    private void ExecuteTacticalEvasion(Vector3 playerPos)
    {
        // Encontramos el enemigo más cercano para tomarlo como referencia de dirección
        Collider[] enemies = Physics.OverlapSphere(transform.position, enemyDetectionRadius, enemyLayer);
        if (enemies.Length == 0) return;

        Transform nearestEnemy = enemies[0].transform;
        Vector3 toEnemy = (nearestEnemy.position - transform.position).normalized;
        Vector3 leftDir = -Vector3.Cross(toEnemy, Vector3.up);
        Vector3 rightDir = Vector3.Cross(toEnemy, Vector3.up);
        Vector3 backDir = -toEnemy;

        evasionTimer += Time.deltaTime;

        // Cambiar de paso cada 1.5 segundos si el enemigo sigue en rango
        if (evasionTimer > 1.5f)
        {
            evasionTimer = 0f;
            evasionStep = (evasionStep + 1) % 3; // Cicla entre 0 (Izquierda), 1 (Derecha), 2 (Atrás)
        }

        Vector3 evasionDirection = Vector3.zero;
        if (evasionStep == 0) evasionDirection = leftDir;
        else if (evasionStep == 1) evasionDirection = rightDir;
        else evasionDirection = backDir;

        Vector3 futurePosition = transform.position + (evasionDirection * moveSpeed * Time.deltaTime);

        // Controlar que no rompa el límite del jugador
        if (Vector3.Distance(playerPos, futurePosition) <= activationRange)
        {
            transform.position = futurePosition;
        }

        if (evasionDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(evasionDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }

    private Transform GetNearestStructure()
    {
        Collider[] structures = Physics.OverlapSphere(transform.position, maxStructureDetectionDistance, structureLayer);
        Transform closest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider col in structures)
        {
            float dist = Vector3.Distance(transform.position, col.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = col.transform;
            }
        }
        return closest;
    }

    // Método para activar la Evasión temporal mediante el ítem
    public void ActivarEvasionTemporal(float duration)
    {
        if (evasionCoroutine != null)
        {
            StopCoroutine(evasionCoroutine);
        }
        evasionCoroutine = StartCoroutine(EvasionRoutine(duration));
    }

    private IEnumerator EvasionRoutine(float duration)
    {
        isEvasionActive = true;
        yield return new WaitForSeconds(duration);
        isEvasionActive = false;
        evasionStep = 0;
    }
}