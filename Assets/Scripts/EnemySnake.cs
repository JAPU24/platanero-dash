using UnityEngine;

public class EnemySnake : MonoBehaviour
{
    public float speed = 2f;       // velocidad del movimiento
    public float distance = 3f;    // distancia que recorre antes de girar
    private Vector3 startPos;
    private bool movingRight = true;
    private SpriteRenderer sr;
    private Rigidbody2D rb;

    void Start()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Movimiento horizontal
        rb.linearVelocity = new Vector2((movingRight ? 1 : -1) * speed, rb.linearVelocity.y);

        // Cambia de dirección al alcanzar la distancia máxima
        if (movingRight && transform.position.x >= startPos.x + distance)
        {
            FlipDirection();
        }
        else if (!movingRight && transform.position.x <= startPos.x - distance)
        {
            FlipDirection();
        }
    }

    void FlipDirection()
    {
        movingRight = !movingRight;
        sr.flipX = !sr.flipX;

        // Reinicia el punto de referencia para que el patrullaje sea estable
        startPos = transform.position;
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
        }
    }
}
