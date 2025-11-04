using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float edgeCheckDistance = 0.5f;
    public bool startFacingRight = true;

    [Header("Ground Check")]
    public float groundCheckRadius = 0.2f;
    public LayerMask groundMask;

    [Header("Map Bounds (optional)")]
    public bool useMapBounds = false;          // Si true, usar minX/maxX o left/right transforms
    public float minX = -10f;
    public float maxX = 10f;
    public Transform leftBound;                // alternativa: asigna objetos en escena
    public Transform rightBound;

    [Header("Behavior")]
    public bool clampToBounds = true;          // si true, fuerza la posición dentro de bounds y gira
    public float outOfBoundsTolerance = 0.1f;  // tolerancia para considerar fuera

    [Header("Debug")]
    public bool showDebugGizmos = false;

    private Vector3 moveDirection;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        moveDirection = startFacingRight ? Vector3.right : Vector3.left;

        // Si left/right bound asignados, sincroniza min/max
        if (leftBound != null) minX = leftBound.position.x;
        if (rightBound != null) maxX = rightBound.position.x;

        // Si no se pasa groundMask en el inspector, usar Default
        if (groundMask == 0) groundMask = LayerMask.GetMask("Default");
    }

    void Update()
    {
        // Si usamos bounds como controlador principal, ignorar detección por borde
        if (useMapBounds)
        {
            PatrolWithBounds();
        }
        else
        {
            PatrolWithEdgeCheck();
        }

        if (showDebugGizmos) DrawDebug();
    }

    void PatrolWithEdgeCheck()
    {
        // Detectar borde adelante (raycast hacia abajo desde la punta del enemigo)
        Vector3 rayStart = transform.position + (moveDirection * edgeCheckDistance);
        rayStart.y += 0.1f;

        bool isGroundAhead = Physics.CheckSphere(rayStart, groundCheckRadius, groundMask);

        // Si no hay suelo delante, o choca con pared cercano, invertir
        bool wallAhead = Physics.Raycast(transform.position, moveDirection, edgeCheckDistance, groundMask);

        if (!isGroundAhead || wallAhead)
        {
            Flip();
        }

        Move();
        // también comprueba bounds para evitar salirse si se usan accidentalmente
        EnforceBoundsIfNeeded();
    }

    void PatrolWithBounds()
    {
        // Movimiento normal
        Move();

        // Si cruzó los límites, actúa según clampToBounds
        float x = transform.position.x;
        if (x < minX - outOfBoundsTolerance)
        {
            if (clampToBounds) transform.position = new Vector3(minX, transform.position.y, transform.position.z);
            if (moveDirection.x < 0) Flip();
        }
        else if (x > maxX + outOfBoundsTolerance)
        {
            if (clampToBounds) transform.position = new Vector3(maxX, transform.position.y, transform.position.z);
            if (moveDirection.x > 0) Flip();
        }
    }

    void EnforceBoundsIfNeeded()
    {
        if (!useMapBounds) return;
        float x = transform.position.x;
        if (x < minX)
        {
            transform.position = new Vector3(minX, transform.position.y, transform.position.z);
            if (moveDirection.x < 0) Flip();
        }
        else if (x > maxX)
        {
            transform.position = new Vector3(maxX, transform.position.y, transform.position.z);
            if (moveDirection.x > 0) Flip();
        }
    }

    void Move()
    {
        if (rb != null)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.x = moveDirection.x * moveSpeed;
            rb.linearVelocity = velocity;
        }
        else
        {
            transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
        }
    }

    void Flip()
    {
        moveDirection *= -1f;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (moveDirection.x > 0 ? 1f : -1f);
        transform.localScale = s;
    }

    void DrawDebug()
    {
        // Punto de comprobación de suelo (visual)
        Vector3 rayStart = transform.position + (moveDirection * edgeCheckDistance);
        rayStart.y += 0.1f;
        Debug.DrawLine(rayStart, rayStart + Vector3.down * 1f, Color.yellow);
        Debug.DrawLine(transform.position, transform.position + moveDirection * edgeCheckDistance, Color.cyan);

        // bounds
        if (useMapBounds)
        {
            Debug.DrawLine(new Vector3(minX, transform.position.y + 0.5f, transform.position.z),
                           new Vector3(maxX, transform.position.y + 0.5f, transform.position.z), Color.magenta);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos) return;
        Gizmos.color = Color.red;
        Vector3 rayStart = transform.position + (moveDirection * edgeCheckDistance);
        rayStart.y += 0.1f;
        Gizmos.DrawWireSphere(rayStart, groundCheckRadius);

        if (useMapBounds)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(new Vector3(minX, transform.position.y + 0.5f, transform.position.z),
                            new Vector3(maxX, transform.position.y + 0.5f, transform.position.z));
        }
    }
}