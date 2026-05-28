using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyAggroZone : MonoBehaviour
{
    public ChomperEnemy enemyAI; // referencia al script del enemigo

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemyAI.isActive = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemyAI.isActive = false;
        }
    }
}
