using UnityEngine;

public class PowerUpVida : MonoBehaviour
{
    public int extraLives = 3;       // cuántas vidas regala
    public AudioClip pickSound;      // sonido opcional

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.lives += extraLives;

            // Evita que supere un máximo si quieres (opcional)
            if (GameManager.Instance.lives > 6)
                GameManager.Instance.lives = 6;

            if (pickSound)
                AudioSource.PlayClipAtPoint(pickSound, transform.position);

            Destroy(gameObject);
        }
    }
}
