using UnityEngine;

public class EnemyHeadBoss2 : MonoBehaviour
{
    public BossBeetle boss;
    public float bounceForce = 12f;

    void Reset() => boss = GetComponentInParent<BossBeetle>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            boss.TakeDamage(GameManager.Instance.playerDamage); //  daño dinámico
            var rb = other.GetComponent<Rigidbody2D>();
            if (rb)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
                rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
            }
        }
    }
}
