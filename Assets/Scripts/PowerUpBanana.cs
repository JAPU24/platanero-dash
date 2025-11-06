using UnityEngine;

public class PowerUpBanana : MonoBehaviour
{
    public int bonusDamage = 1;
    public AudioClip pickSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.playerDamage += bonusDamage;
            if (pickSound) AudioSource.PlayClipAtPoint(pickSound, transform.position);
            Destroy(gameObject);
        }
    }
}
