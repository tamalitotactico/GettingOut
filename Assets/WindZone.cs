using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WindZone : MonoBehaviour
{
    [Header("Configuración del viento")]
    public Vector2 windDirection = Vector2.right; // Dirección del viento
    public float windForce = 5f; // Intensidad del viento

    private void Reset()
    {
        // Aseguramos que el collider sea un trigger
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Requiere que tu Player tenga el tag "Player"
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.AddForce(windDirection.normalized * windForce);
            }
        }
    }
}
