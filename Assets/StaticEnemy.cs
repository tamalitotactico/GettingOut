using UnityEngine;

public class StaticEnemy : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 3f;   // Velocidad de movimiento
    public float maxDistance = 5f; // Distancia máxima desde su centro

    [Header("Optimización")]
    public float activationDistance = 15f; // Distancia para aparecer
    public float deactivationDistance = 20f; // Distancia para desaparecer

    private Vector3 startPosition; // Posición inicial (centro)
    private Transform player;

    private bool isActive = true;

    void Start()
    {
        startPosition = transform.position;

        if (PlayerController.Instance != null)
            player = PlayerController.Instance.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(player.position, transform.position);

        // Apagar si está demasiado lejos
        if (isActive && distanceToPlayer > deactivationDistance)
        {
            SetActiveState(false);
            return;
        }

        // Encender si vuelve a acercarse
        if (!isActive && distanceToPlayer < activationDistance)
        {
            SetActiveState(true);
        }

        // Si no está activo, no se mueve
        if (!isActive) return;

        // Movimiento
        Vector3 targetPosition = player.position;
        Vector3 directionToPlayer = (targetPosition - transform.position).normalized;

        Vector3 nextPosition = transform.position + directionToPlayer * moveSpeed * Time.deltaTime;

        if (Vector3.Distance(startPosition, nextPosition) > maxDistance)
        {
            Vector3 directionFromCenter = (targetPosition - startPosition).normalized;
            nextPosition = startPosition + directionFromCenter * maxDistance;
        }

        transform.position = Vector3.Lerp(transform.position, nextPosition, Time.deltaTime * moveSpeed);
    }

    private void SetActiveState(bool state)
    {
        isActive = state;

        // En vez de desactivar el GameObject entero (que rompería Update), 
        // desactivamos solo renderizado y colisiones
        var renderers = GetComponentsInChildren<Renderer>();
        foreach (var r in renderers) r.enabled = state;

        var colliders = GetComponentsInChildren<Collider2D>();
        foreach (var c in colliders) c.enabled = state;
    }
}
