using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    private bool movingRight = true;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Movimiento horizontal
        rb.linearVelocity = new Vector2((movingRight ? 1 : -1) * speed, rb.linearVelocity.y);

        // Detección de pared al frente
        Vector2 direction = movingRight ? Vector2.right : Vector2.left;
        RaycastHit2D wallInfo = Physics2D.Raycast(groundCheck.position, direction, 0.5f, groundLayer);
        Debug.DrawRay(groundCheck.position, direction * 0.5f, Color.red);

        // Si toca una pared, gira
        if (wallInfo.collider)
        {
            Flip();
        }
    }




    void Flip()
    {
        movingRight = !movingRight;

        // Invertir la direcci�n visual (solo el sprite, no el movimiento)
        sr.flipX = !sr.flipX;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            // Reinicia la escena si toca al jugador
            GameManager.Instance.LoseLife();
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name

            );
        }
    }
}
