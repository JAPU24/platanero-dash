using UnityEngine;

public class FallingRock : MonoBehaviour
{
    public float fallDelay = 0.3f; // tiempo antes de caer tras activarse
    private Rigidbody2D rb;
    private bool hasFallen = false;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    public void Drop()
    {
        if (!hasFallen)
        {
            hasFallen = true;
            StartCoroutine(StartFalling());
        }
    }

    System.Collections.IEnumerator StartFalling()
    {
        yield return new WaitForSeconds(fallDelay);

        // Activa animación (si existe)
        if (anim != null)
            anim.SetTrigger("Fall");

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 3f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
        }

        if (collision.collider.CompareTag("Ground"))
        {
            Destroy(gameObject, 0.5f); // desaparece medio segundo después
        }
    }
}
