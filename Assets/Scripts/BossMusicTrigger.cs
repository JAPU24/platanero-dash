using UnityEngine;

public class BossMusicTrigger : MonoBehaviour
{
    [Header("Clips de música")]
    public AudioClip normalMusic;
    public AudioClip bossMusic;

    [Header("Control interno")]
    public AudioSource musicSource; // si no lo arrastras, lo crea automático

    private void Start()
    {
        // Si no hay AudioSource asignado, se crea uno en el objeto principal
        if (musicSource == null)
        {
            musicSource = FindAnyObjectByType<AudioSource>();
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }
        }

        // Si hay música normal, que arranque al principio del nivel
        if (normalMusic != null && !musicSource.isPlaying)
        {
            musicSource.clip = normalMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (musicSource != null && bossMusic != null)
            {
                // Detener música actual y cambiar a la del boss
                musicSource.Stop();
                musicSource.clip = bossMusic;
                musicSource.loop = true;
                musicSource.Play();
            }

            // Destruir el trigger para no repetir el cambio
            Destroy(gameObject);
        }
    }
}
