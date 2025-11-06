using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    [SerializeField] private Enemy parentEnemy; // Referencia al enemigo principal

    private void Awake()
    {
        // Si no se asignó manualmente, busca al padre
        if (parentEnemy == null)
            parentEnemy = GetComponentInParent<Enemy>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si el jugador toca el collider
        if (other.CompareTag("Player"))
        {
            // Rebote del jugador
            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
            if (playerRb != null)
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 10f); // Rebote vertical

            // Mata al enemigo
            parentEnemy.Die();
        }
    }
}
