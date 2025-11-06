using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BossBeetle : MonoBehaviour
{
    public int maxHealth = 6;
    public float moveSpeed = 2.5f;
    public float attackRange = 3f;
    public float attackForce = 10f;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private Transform player;
    private bool facingRight = true;
    private bool attacking = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (currentHealth <= 0 || attacking) return;
        if (!player) return;

        // Mirar al jugador
        bool shouldFaceRight = player.position.x > transform.position.x;
        if (shouldFaceRight != facingRight)
        {
            facingRight = shouldFaceRight;
            sr.flipX = !facingRight;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);

        if (distance <= attackRange)
        {
            StartCoroutine(Attack());
        }
        else
        {
            // Camina
            rb.linearVelocity = new Vector2((facingRight ? 1 : -1) * moveSpeed, rb.linearVelocity.y);
            anim.SetTrigger("Walk");
        }
    }

    IEnumerator Attack()
    {
        attacking = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(0.3f);

        // Embestida rápida hacia Juan
        float dir = facingRight ? 1f : -1f;
        rb.AddForce(new Vector2(dir * attackForce, 3f), ForceMode2D.Impulse);

        yield return new WaitForSeconds(1f);
        attacking = false;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
            StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic; // Usar bodyType en vez de isKinematic
        GetComponent<Collider2D>().enabled = false;

        anim.SetTrigger("Die");
        yield return new WaitForSeconds(1.5f);
        GameManager.Instance.SaveBossCheckpoint(2);
        FinalBossController finalBossController = Object.FindFirstObjectByType<FinalBossController>();
        if (finalBossController != null)
        {
            finalBossController.NotifyBossDefeated();
        }
        if (SceneManager.GetActiveScene().name == "Level10")
        {
            Destroy(gameObject, 1f); // desaparece 1 segundo después de morir
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
        }
    }
}
