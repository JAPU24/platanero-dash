using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement; // Necesario para controlar luces 2D

public class BossMedusa : MonoBehaviour
{

    [Header("Stats")]
    public int maxHealth = 5;
    public float moveSpeed = 2f;
    public float darkDuration = 3f;
    public float lookFreezeTime = 2f;
    public float attackRange = 2.5f;
    public float attackCooldown = 3f;

    [Header("Referencias")]
    public Light2D globalLight; // Asignar la luz principal del nivel
    public Transform player;
    public Animator anim;

    private bool isDead = false;
    private int currentHealth;
    private bool canMove = true;
    private bool inDark = false;
    private bool isAttacking = false;
    private bool canAttack = true;

    void Start()
    {
        currentHealth = maxHealth;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        StartCoroutine(DarkCycle());
    }

    void Update()
    {
        if (isDead || !player) return;

        // Movimiento básico si puede moverse
        if (canMove)
        {
            float dir = Mathf.Sign(player.position.x - transform.position.x);
            transform.position += Vector3.right * dir * moveSpeed * Time.deltaTime;
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * dir, transform.localScale.y, transform.localScale.z);
            anim.SetBool("Walk", true);
        }
        else
        {
            anim.SetBool("Walk", false);
        }

        // Si el jugador la mira (parálisis)
        Vector2 lookDir = (player.position - transform.position).normalized;
        float dot = Vector2.Dot(player.right, lookDir);

        if (dot > 0.8f && !inDark) // si el jugador mira casi directamente a la Medusa
        {
            StartCoroutine(ParalyzePlayer());
        }

        // Ataque automático si está cerca
        if (!isAttacking && canAttack && Vector2.Distance(transform.position, player.position) < attackRange && !inDark)
        {
            StartCoroutine(AttackSequence());
        }
    }

    IEnumerator DarkCycle()
    {
        while (currentHealth > 0)
        {
            yield return new WaitForSeconds(Random.Range(6f, 10f));

            // Parpadeo antes del apagón (efecto visual)
            if (globalLight != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    globalLight.intensity = 0.3f;
                    yield return new WaitForSeconds(0.1f);
                    globalLight.intensity = 1f;
                    yield return new WaitForSeconds(0.1f);
                }
            }

            // Apagar luz
            inDark = true;
            if (globalLight != null) globalLight.intensity = 0.1f;

            yield return new WaitForSeconds(darkDuration);

            // Encender luz
            if (globalLight != null) globalLight.intensity = 1f;
            inDark = false;
        }
    }

    IEnumerator ParalyzePlayer()
    {
        canMove = false;

        Rigidbody2D rbPlayer = player.GetComponent<Rigidbody2D>();
        PlayerController playerController = player.GetComponent<PlayerController>();

        if (playerController != null)
            playerController.enabled = false;

        if (rbPlayer != null)
        {
            rbPlayer.linearVelocity = Vector2.zero;
            rbPlayer.constraints = RigidbodyConstraints2D.FreezeAll; // congela por completo
        }

        yield return new WaitForSeconds(lookFreezeTime);

        if (playerController != null)
            playerController.enabled = true;

        if (rbPlayer != null)
            rbPlayer.constraints = RigidbodyConstraints2D.FreezeRotation; // libera eje X/Y
        canMove = true;
    }


    IEnumerator AttackSequence()
    {
        isAttacking = true;
        canMove = false;
        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(0.8f); // Duración del golpe

        // Si el jugador sigue cerca, recibe daño
        if (Vector2.Distance(transform.position, player.position) < attackRange)
        {
            GameManager.Instance.LoseLife();
        }

        canMove = true;
        isAttacking = false;

        // Esperar un tiempo antes del próximo ataque
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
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
        if (anim) anim.SetTrigger("Die");
        yield return new WaitForSeconds(1.5f);
        GameManager.Instance.SaveBossCheckpoint(3);
        FinalBossController finalBossController = Object.FindFirstObjectByType<FinalBossController>();
        if (finalBossController != null)
        {
            finalBossController.NotifyBossDefeated();
        }
        if (SceneManager.GetActiveScene().name == "Level10")
        {
            Destroy(gameObject, 1f); // desaparece 1 segundo después de morir
        }

        isDead = true;
        canMove = false;
        StopAllCoroutines();
        GetComponent<Collider2D>().enabled = false;

        GameObject boundary = GameObject.Find("RightBoundary");
        if (boundary != null)
        {
            boundary.SetActive(false);
            Debug.Log("Límite desactivado — acceso al Goal habilitado.");
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto 'RightBoundary' en la escena.");
        }

    }
   

}
