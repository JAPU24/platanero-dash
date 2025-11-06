using UnityEngine;

public class EnemyFly : MonoBehaviour
{
    public float speed = 2f;               // velocidad del movimiento
    public float distance = 3f;            // distancia que recorre antes de girar
    public bool vertical = false;          // si es true, se mueve arriba/abajo
    private Vector3 startPos;
    private bool movingPositive = true;
    private SpriteRenderer sr;

    void Start()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Mueve el murciélago en un eje
        if (vertical)
        {
            transform.Translate(Vector2.up * (movingPositive ? 1 : -1) * speed * Time.deltaTime);
            if (Mathf.Abs(transform.position.y - startPos.y) >= distance)
                FlipDirection();
        }
        else
        {
            transform.Translate(Vector2.right * (movingPositive ? 1 : -1) * speed * Time.deltaTime);
            if (Mathf.Abs(transform.position.x - startPos.x) >= distance)
                FlipDirection();
        }
    }

    void FlipDirection()
    {
        movingPositive = !movingPositive;
        if (sr) sr.flipX = !sr.flipX;
    }

    public void Die()
    {
        // Lógica cuando el jugador salta encima
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
        }
    }
}
