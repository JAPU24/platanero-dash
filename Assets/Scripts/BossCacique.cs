using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossCacique : MonoBehaviour
{
    [Header("Stats")]
    public float waitTime = 1.5f;
    public float chargeForce = 12f;
    public int maxHealth = 5;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private Transform player;
    private bool facingRight = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>(); // Aquí se asigna el Animator
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentHealth = maxHealth;

        StartCoroutine(BossRoutine());
    }

    IEnumerator BossRoutine()
    {
        while (currentHealth > 0)
        {
            // Idle / Espera
            if (anim) anim.SetTrigger("Idle");
            yield return new WaitForSeconds(waitTime);

            // Girar hacia el jugador
            if (player != null)
            {
                bool shouldFaceRight = player.position.x > transform.position.x;
                if (shouldFaceRight != facingRight)
                {
                    facingRight = shouldFaceRight;
                    sr.flipX = !facingRight;
                }
            }

            // Ataque / Embestida
            if (anim) anim.SetTrigger("Attack");
            yield return new WaitForSeconds(0.3f);

            float dir = facingRight ? 1f : -1f;
            rb.linearVelocity = new Vector2(dir * chargeForce, rb.linearVelocity.y);

            yield return new WaitForSeconds(0.7f);
            rb.linearVelocity = Vector2.zero;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            // Daño al jugador
            GameManager.Instance.LoseLife();

            // Empujón visual
            Rigidbody2D playerRb = collision.collider.GetComponent<Rigidbody2D>();
            if (playerRb)
            {
                Vector2 push = (collision.transform.position - transform.position).normalized;
                playerRb.AddForce(push * 10f, ForceMode2D.Impulse);
            }
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            StartCoroutine(DieRoutine());
        }
    }

    IEnumerator DieRoutine()
    {
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic; // ← Reemplaza isKinematic obsoleto
        GetComponent<Collider2D>().enabled = false;

        if (anim) anim.SetTrigger("Die");
        yield return new WaitForSeconds(1.5f);
        GameManager.Instance.SaveBossCheckpoint(1);

        // Corrección CS0618 y UNT0008: Usar FindFirstObjectByType y evitar null propagation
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
}
