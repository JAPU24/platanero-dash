using UnityEngine;

public class BiomeSoundTrigger : MonoBehaviour
{
    [Header("Audios a controlar")]
    public AudioSource currentBiome;   // el que se apaga
    public AudioSource nextBiome;      // el que se enciende

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (currentBiome != null && currentBiome.isPlaying)
            currentBiome.Stop();

        if (nextBiome != null && !nextBiome.isPlaying)
            nextBiome.Play();

        // desactiva el trigger para que no repita
        gameObject.SetActive(false);
    }
}
