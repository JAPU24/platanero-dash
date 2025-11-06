using UnityEngine;

public class CollectableCoin : MonoBehaviour
{
    private Animator anim;
    private bool collected = false;
    private AudioSource audioSource;

    void Start()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collected && collision.CompareTag("Player"))
        {
            collected = true;

            // Reproduce sonido si existe
            if (TryGetComponent<AudioSource>(out audioSource))
                audioSource.Play();

            // Activa animación si existe
            if (TryGetComponent<Animator>(out anim))
                anim.SetTrigger("Collect");

            GameManager.Instance.AddCoin(1);

            GetComponent<Collider2D>().enabled = false;
            Destroy(gameObject, 0.3f);
        }

    }
}
