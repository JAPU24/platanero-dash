using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform feet;
    public float groundRadius = 0.1f;
    public LayerMask groundMask;

    // Referencias internas
    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;

    bool isGrounded;
    float move;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // --- Movimiento horizontal ---
        move = Input.GetAxisRaw("Horizontal");

        // Voltear sprite
        if (move != 0)
            sr.flipX = move < 0;

        // --- Saltar ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // --- Parámetros del Animator ---
        anim.SetFloat("Speed", Mathf.Abs(move));       // Para Idle ↔ Run
        anim.SetBool("IsJumping", !isGrounded);        // Para Jump
    }

    void FixedUpdate()
    {
        // --- Mover ---
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        // --- Revisar si está en el suelo ---
        isGrounded = Physics2D.OverlapCircle(feet.position, groundRadius, groundMask);
    }

    // Solo para visualizar el círculo de GroundCheck
    void OnDrawGizmosSelected()
    {
        if (feet == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(feet.position, groundRadius);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si toca un enemigo
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Verificamos si Juan cayó sobre el enemigo (contacto desde arriba)
            if (collision.contacts[0].normal.y > 0.5f)
            {
                // Rebota un poco al matar al enemigo
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce / 1.5f);

                // Llama la función Die() del enemigo (si existe)
                Enemy enemy = collision.gameObject.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.Die();
                }
            }
            else
            {
                // Si lo toca de lado o por debajo, pierde una vida
                GameManager.Instance.LoseLife();
            }
        }
    }



}
