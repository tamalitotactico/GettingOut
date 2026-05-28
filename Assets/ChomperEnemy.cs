using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ChomperEnemy : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 3f;
    public bool isActive = false;

    [Header("Restricción de movimiento")]
    public Transform centerPoint; // Centro de referencia
    public float maxDistance = 5f; // Distancia máxima desde el centro

    private Rigidbody2D rb;
    private Transform player;
    public Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (PlayerController.Instance != null)
            player = PlayerController.Instance.transform;
    }

    private void Update()
    {
        if (isActive && player != null)
        {
            // Activar animación de ataque
            animator.SetBool("Attacking", true);

            // Dirección hacia el jugador
            Vector2 direction = (player.position - transform.position).normalized;
            Vector2 targetPosition = rb.position + direction * speed * Time.deltaTime;

            // Restringir movimiento dentro del círculo
            if (centerPoint != null)
            {
                float distanceFromCenter = Vector2.Distance(centerPoint.position, targetPosition);

                if (distanceFromCenter > maxDistance)
                {
                    Vector2 fromCenter = (targetPosition - (Vector2)centerPoint.position).normalized;
                    targetPosition = (Vector2)centerPoint.position + fromCenter * maxDistance;
                }
            }

            rb.MovePosition(targetPosition);
        }
        else
        {
            // Desactivar animación de ataque
            animator.SetBool("Attacking", false);

            // Retornar al centro
            if (centerPoint != null)
            {
                Vector2 directionToCenter = (centerPoint.position - transform.position).normalized;
                Vector2 targetPosition = rb.position + directionToCenter * speed * Time.deltaTime;

                // Si ya está cerca del centro, lo fijamos
                if (Vector2.Distance(rb.position, centerPoint.position) > 0.05f)
                {
                    rb.MovePosition(targetPosition);
                }
            }
        }
    }
}
